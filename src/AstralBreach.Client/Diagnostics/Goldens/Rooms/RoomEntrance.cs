using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Rooms;

/// <summary>
/// A golden's way into one room: a seeded run walked through the Application API GameApp uses to the first room of
/// the kind, and kept as the save it made on entering. Each entry continues that save, as the title screen's Continue
/// does, so a golden can take one of the room's single-use choices, then come back to take another.
/// </summary>
internal sealed class RoomEntrance : IRoomEntrance
{
    private const ulong Seed = 7;
    private const ulong BossWalkSeed = 15;
    private const int MaxNodes = 24;
    private static readonly CommanderDefId Commander = new("vaelis");

    private readonly IContentCatalog _catalog;
    private readonly MetaProgression _meta;
    private readonly SavedRun _inRoom;

    private RoomEntrance(IContentCatalog catalog, MetaProgression meta, SavedRun inRoom)
    {
        _catalog = catalog;
        _meta = meta;
        _inRoom = inRoom;
    }

    /// <summary>Walks a new seeded run to the first <paramref name="room"/> on its route.</summary>
    /// <exception cref="InvalidOperationException">The walk failed or found no such room.</exception>
    public static RoomEntrance Walk(IContentCatalog catalog, MapNodeType room)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        // Completing a battle and continuing a run both need the player's progression. An unsaved one owns no cosmetic,
        // and the golden can't touch the player's profile through it.
        MetaProgression meta = MetaProgression.Unsaved(catalog);
        GoldenRunStore slot = GoldenRunStore.Empty();
        ulong walkSeed = room == MapNodeType.Boss ? BossWalkSeed : Seed;
        RunSession run = RunSession.StartNewRun(
            new NewRunRequest(Commander, BattleModeKind.TacticalClash, walkSeed, BreachDepth: 0), catalog, new BattleFactory(catalog), slot.Store);
        for (int nodes = 0; nodes < MaxNodes; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, room);
            bool arrives = run.GetSnapshot().Map.GetNode(next).NodeType == room;
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            if (arrives)
            {
                return new RoomEntrance(catalog, meta, slot.Latest);
            }

            if (room == MapNodeType.Boss)
            {
                PassTowardBoss(run, meta);
            }
            else
            {
                RoomPassage.Through(run, meta);
            }
        }

        throw new InvalidOperationException($"The golden run met no {room} in {MaxNodes} nodes.");
    }

    // Walking all the way to the act boss drafts battle spoils and equips found gear so the run enters the boss armed.
    private static void PassTowardBoss(RunSession run, MetaProgression meta)
    {
        if (run.GetSnapshot().Phase == RunPhase.InBattle)
        {
            RoomBattle.Fight(run, meta);
            RoomPassage.ClaimAllSpoils(run);
            RoomPassage.EquipStashGear(run);
        }
        else
        {
            RoomPassage.Through(run, meta);
        }
    }

    /// <summary>
    /// The player's progression the walk collected its fights' cosmetics into, which every entry continues the run with.
    /// A golden dresses the commander through it, as GameApp does through the player's profile.
    /// </summary>
    public MetaProgression Meta => _meta;

    /// <summary>
    /// The way into the room this entrance's battle leads to: the battle, entered from its save, won as
    /// <see cref="RoomBattle.Fight"/> wins it, and the run kept as it saved on leaving the battle. After an act's boss,
    /// that is the act's transition.
    /// </summary>
    /// <exception cref="InvalidOperationException">The save didn't resume, or the battle wasn't won.</exception>
    public RoomEntrance AfterWinning()
    {
        GoldenRunStore slot = GoldenRunStore.Holding(_inRoom);
        RoomBattle.Fight(Resume(slot), _meta);
        return new RoomEntrance(_catalog, _meta, slot.Latest);
    }

    /// <summary>A session continuing the run from its save on entering the room, as the walk left it.</summary>
    /// <exception cref="InvalidOperationException">The save didn't resume.</exception>
    public RunSession Enter() => Resume(GoldenRunStore.Holding(_inRoom));

    private RunSession Resume(GoldenRunStore slot)
    {
        SaveLoadResult<RunSession> resumed = SavedRunResumer.Resume(_catalog, new BattleFactory(_catalog), slot.Store, _meta);
        return resumed.IsLoaded
            ? resumed.Value
            : throw new InvalidOperationException($"The run saved in the room didn't resume: {resumed.Status}, {resumed.Diagnostic}.");
    }
}
