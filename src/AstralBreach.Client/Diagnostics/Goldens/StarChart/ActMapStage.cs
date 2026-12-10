using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Scenes.UI;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.StarChart;

/// <summary>
/// GameApp's part in the act map golden. It places the map as GameApp does (see <see cref="ScreenPlacement"/>), starts
/// and continues the golden's seeded runs, syncs the map as GameApp's SyncCurrentPhaseScreen does (hidden, then
/// refreshed and shown while the run is on its map) and answers the map's requests as GameApp does. The rooms between
/// the map's visits are passed through the Application API as the room goldens pass them.
/// </summary>
internal sealed class ActMapStage
{
    // The seed whose walk beats the first two acts' bosses as the room goldens fight, so the golden reaches act 3.
    private const ulong Seed = 109;

    // The golden's walk rests a hurt commander at a forge instead of upgrading a card; no rule of the game owns the
    // line, which is only high enough that an upgrade is not bought with a commander one hit from death.
    private const int MinHealthPercentToUpgrade = 70;

    // From this act on the walk takes the quiet rooms before any fight, because the acts' fights outgrow the walk's
    // deck; the first act's fights are the room goldens' own.
    private const int FirstActWalkAvoidingFights = 2;

    // The walk's floors run from 0 to 11; this many nodes means the route stopped reaching the boss.
    private const int MaxNodesPerAct = 12;

    private static readonly CommanderDefId Commander = new("vaelis");

    private readonly ActMapScreen _screen;
    private readonly IContentCatalog _catalog;
    private readonly MetaProgression _meta;
    private GoldenRunStore _slot = GoldenRunStore.Empty();
    private RunSession? _run;

    /// <param name="scene">The golden scene, which the stand-in for GameApp is added to.</param>
    /// <param name="screen">The act map, added to the stand-in as GameApp adds it.</param>
    /// <param name="catalog">The game's content.</param>
    public ActMapStage(Node scene, ActMapScreen screen, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(scene);
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(catalog);
        _screen = screen;
        _catalog = catalog;

        // Completing a battle and continuing a run both need the player's progression. An unsaved one owns no cosmetic,
        // and the golden can't touch the player's profile through it.
        _meta = MetaProgression.Unsaved(catalog);
        ScreenPlacement.Place(scene, screen);
    }

    /// <summary>The run the map shows.</summary>
    /// <exception cref="InvalidOperationException">The golden hasn't started a run yet.</exception>
    public RunSession Run => _run ?? throw new InvalidOperationException("The golden hasn't started a run yet.");

    /// <summary>The map of the run's act as it now stands.</summary>
    public ActMapSnapshot Map => Run.GetSnapshot().Map;

    /// <summary>GameApp's OnStartNewRun: a new seeded run at <paramref name="breachDepth"/>, its map synced.</summary>
    public void Begin(int breachDepth)
    {
        _slot = GoldenRunStore.Empty();
        _run = RunSession.StartNewRun(
            new NewRunRequest(Commander, BattleModeKind.TacticalClash, Seed, breachDepth), _catalog, new BattleFactory(_catalog), _slot.Store);
        Sync();
    }

    /// <summary>GameApp's sync: hides the map, then refreshes and shows it while the run is on its map.</summary>
    public void Sync()
    {
        _screen.Visible = false;
        RunSnapshot snapshot = Run.GetSnapshot();
        if (snapshot.Phase == RunPhase.MapNavigation)
        {
            _screen.Refresh(snapshot, _catalog);
            _screen.Visible = true;
        }
    }

    /// <summary>Shows a snapshot the golden made, the way the sync shows a real one.</summary>
    public void Show(RunSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        _screen.Visible = false;
        _screen.Refresh(snapshot, _catalog);
        _screen.Visible = true;
    }

    /// <summary>GameApp's answer to a node's selection: the sync, once the run has taken it.</summary>
    public void Select(MapNodeId node)
    {
        if (Run.SelectMapNode(node).Succeeded)
        {
            Sync();
        }
    }

    /// <summary>GameApp's answer to the mode pill: the run switches to the other battle mode, and the map is synced.</summary>
    public void ToggleMode()
    {
        BattleModeKind next = Run.GetSnapshot().Settings.Mode == BattleModeKind.TacticalClash
            ? BattleModeKind.RealtimeBlitz
            : BattleModeKind.TacticalClash;
        Run.SetMode(next);
        Sync();
    }

    /// <summary>GameApp's answer to the menu: the run is saved, and the title, which this golden leaves out, hides the map.</summary>
    public void SaveAndReturnToTitle()
    {
        Run.Save();
        _screen.Visible = false;
    }

    /// <summary>GameApp's OnContinueRun, from the title: the run resumes from its save, and the map is synced.</summary>
    /// <exception cref="InvalidOperationException">The save didn't resume.</exception>
    public void Continue()
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), _slot.Store, _meta);
        _run = resumed.IsLoaded
            ? resumed.Value
            : throw new InvalidOperationException($"The golden run didn't resume: {resumed.Status}, {resumed.Diagnostic}.");
        Sync();
    }

    /// <summary>
    /// Passes the room the run has entered back to the map, which is synced. Battles are won and their spoils taken (see
    /// <see cref="RoomPassage.WinAndArm"/>) so the act-map walk enters later bosses with drafted reinforcements and gear
    /// rather than a bare starter deck. A forge upgrades a card while the commander is healthy and one can be upgraded,
    /// and otherwise rests; an armory takes its first gear; a market buys what it can afford; other rooms pass as the room
    /// goldens pass them.
    /// </summary>
    public void PassRoom()
    {
        RunSnapshot snap = Run.GetSnapshot();
        switch (snap.Phase)
        {
            case RunPhase.InBattle:
                RoomPassage.WinAndArm(Run, _meta);
                break;
            case RunPhase.ForgeCamp:
                PassForge(snap);
                break;
            case RunPhase.ArmoryRelay:
                PassArmory(snap);
                break;
            case RunPhase.VoidMarket:
                BuyShopItems();
                RoomRequire.Succeeded(Run.LeaveShop(), "leaving the market");
                RoomPassage.EquipStashGear(Run);
                break;
            case RunPhase.AnomalyShrine:
            case RunPhase.TreasureVault:
                RoomPassage.Through(Run, _meta);
                break;
            case RunPhase.MapNavigation:
            case RunPhase.BattleReward:
            case RunPhase.Victory:
            case RunPhase.Defeat:
            case RunPhase.ActTransition:
                throw new InvalidOperationException($"The golden run can't pass a room while in {snap.Phase}.");
            default:
                throw new ArgumentOutOfRangeException(nameof(snap), snap.Phase, "Unknown run phase.");
        }

        Sync();
    }

    private void PassForge(RunSnapshot snap)
    {
        if (ForgeUpgradeTarget(snap) is { } upgradable)
        {
            RoomRequire.Succeeded(Run.UseForgeUpgrade(upgradable.RunCardId), "upgrading a card at the forge");
        }
        else
        {
            RoomPassage.Through(Run, _meta);
        }
    }

    private void PassArmory(RunSnapshot snap)
    {
        if (snap.PhaseState.Stops.ActiveArmory is { GearChoices.Count: > 0 } armory)
        {
            RoomRequire.Succeeded(Run.ClaimArmoryGear(armory.GearChoices[0]), "claiming gear at the armory");
            RoomPassage.EquipStashGear(Run);
        }
        else
        {
            RoomPassage.Through(Run, _meta);
        }
    }

    // The card the forge upgrades, the first that can be: none while the commander is hurt, when a rest serves the run
    // better, or when no card can be upgraded any more, which leaves the forge to rest.
    private static RunCardSnapshot? ForgeUpgradeTarget(RunSnapshot snap) =>
        snap.Commander.CurrentHp * 100 < snap.Commander.MaxHp * MinHealthPercentToUpgrade
            ? null
            : snap.Inventory.Deck.FirstOrDefault(static c => c.Forge.Upgrade is not null);

    private void BuyShopItems()
    {
        while (Shop().Relics.FirstOrDefault(static r => !r.IsPurchased && r.Price.IsAffordable) is { } relic)
        {
            RoomRequire.Succeeded(Run.BuyShopRelic(relic.OfferIndex), "buying a relic at the market");
        }

        while (Shop().Items.FirstOrDefault(static i => !i.IsPurchased && i.Price.IsAffordable) is { } item)
        {
            RoomRequire.Succeeded(Run.BuyShopItem(item.OfferIndex), "buying gear at the market");
        }
    }

    private ShopSnapshot Shop() => Run.GetSnapshot().PhaseState.Stops.ActiveShop
        ?? throw new InvalidOperationException("The golden run is in a market that shows no shop.");

    /// <summary>
    /// Takes the run on toward its act's boss until it stands on <paramref name="floor"/>, each node selected and its
    /// room passed as the player would, with the map synced on each return.
    /// </summary>
    /// <exception cref="InvalidOperationException">The route never reached the floor.</exception>
    public void WalkToFloor(int floor)
    {
        for (int nodes = 0; Standing() < floor; nodes++)
        {
            if (nodes == MaxNodesPerAct)
            {
                throw new InvalidOperationException($"The golden run didn't reach floor {floor} in {MaxNodesPerAct} nodes.");
            }

            Select(NextTowardBoss());
            PassRoom();
        }
    }

    /// <summary>
    /// The node the golden run takes next on its way to the act's boss: the room goldens' route in the first acts, and
    /// from the act where the walk avoids fights, a quiet room before a skirmish, a skirmish before an elite and an
    /// elite before the boss.
    /// </summary>
    public MapNodeId NextTowardBoss()
    {
        if (Run.GetSnapshot().Progress.ActNumber < FirstActWalkAvoidingFights)
        {
            return RoomRoute.Next(Map, MapNodeType.Boss);
        }

        return Map.Route.ReachableNodeIds
            .OrderBy(id => PreferenceRank(Map.GetNode(id)))
            .ThenBy(static id => id.Value)
            .First();
    }

    // Lower ranks are taken first.
    private static int PreferenceRank(MapNodeSnapshot node) => node.NodeType switch
    {
        MapNodeType.ForgeCamp
            or MapNodeType.ArmoryRelay
            or MapNodeType.TreasureVault
            or MapNodeType.VoidMarket
            or MapNodeType.AnomalyShrine => 0,
        MapNodeType.Skirmish => 1,
        MapNodeType.Elite => 2,
        MapNodeType.Boss => 3,
        _ => throw new ArgumentOutOfRangeException(nameof(node), node.NodeType, "Unknown map node type.")
    };

    /// <summary>
    /// Fights the boss battle the run has entered, as the room goldens fight, then on the act transition takes its
    /// first relic and moves on, as the transition screen's player would; the map is synced once the next act opens.
    /// </summary>
    /// <exception cref="InvalidOperationException">The battle was lost, or the act didn't move on.</exception>
    public void BeatBossAndMoveOn()
    {
        RoomBattle.Fight(Run, _meta);
        ActTransitionSnapshot transition = Run.GetSnapshot().PhaseState.PendingActTransition
            ?? throw new InvalidOperationException("Beating the boss opened no act transition.");
        RoomRequire.Succeeded(Run.ClaimActTransitionRelic(transition.RelicChoices[0]), "claiming the transition's first relic");
        RoomRequire.Succeeded(Run.ProceedToNextAct(), "moving on to the next act");
        Sync();
    }

    /// <summary>
    /// The deck viewer's armory mounts the stash's first gear module on the commander, and GameApp, as its
    /// HandleArmoryMutation does, refreshes the map that shows under the drawer, without hiding it first.
    /// </summary>
    public void MountStashOnCommander()
    {
        ItemDefId gear = Run.GetSnapshot().Inventory.ItemStash[0];
        RoomRequire.Succeeded(Run.EquipItemOnCommander(gear), $"mounting {gear} on the commander");
        if (_screen.Visible)
        {
            _screen.Refresh(Run.GetSnapshot(), _catalog);
        }
    }

    /// <summary>
    /// The player resizes the game's window to <paramref name="size"/>. Its width kept, the game's stretch only gives
    /// the screens more room, so the window's points stay the viewport's.
    /// </summary>
    public void StretchWindow(Vector2I size) => _screen.GetWindow().Size = size;

    // The floor of the node the run stands on, -1 before its first pick.
    private int Standing() => Map.Route.CurrentNodeId is { } current ? Map.GetNode(current).Placement.Floor : -1;
}
