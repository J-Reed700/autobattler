using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Trophies;

/// <summary>
/// A seeded run walked through the Application API GameApp uses until it has beaten three elites, and the player's
/// unsaved progression, which collects the trophies the run's elites drop. Elites drop trophies only by chance, so
/// the walk tops them up with forays: further runs that each head for their act's boss. On its way the walk claims the
/// armory's first gear module and the vault's item, so the run carries gear in its stash, and from the last elite's
/// reward its first hero card and its relic; it passes every other room as the room goldens pass it. The walk is the
/// same every time, so the deck viewer's and the title's goldens show the same trophies.
/// </summary>
internal sealed class TrophyWalk
{
    private const ulong Seed = 4;
    private const int Elites = 3;

    // How many of the slots the trophies must fill for the wardrobe goldens to show several shelves with trophies on them.
    private const int TrophySlots = 3;
    private const int MaxForays = 8;

    // The seeded walk beats its third elite well within this many nodes; running out of them means the route changed.
    private const int MaxNodes = 16;
    private const int MaxForayNodes = 24;

    private static readonly CommanderDefId Commander = new("vaelis");

    private TrophyWalk(RunSession run, MetaProgression meta)
    {
        Run = run;
        Meta = meta;
    }

    /// <summary>The walked run, back on the act map after its third elite.</summary>
    public RunSession Run { get; }

    /// <summary>The player's progression, which owns the trophies the walk's elites and the forays' fights dropped and nothing else.</summary>
    public MetaProgression Meta { get; }

    /// <exception cref="InvalidOperationException">The walk failed, met fewer than three elites on its way, or its trophies fill fewer than three slots.</exception>
    public static TrophyWalk Take(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        MetaProgression meta = MetaProgression.Unsaved(catalog);
        RunSession run = RunSession.StartNewRun(
            new NewRunRequest(Commander, BattleModeKind.TacticalClash, Seed, BreachDepth: 0), catalog, new BattleFactory(catalog), GoldenRunStore.Empty().Store);
        for (int nodes = 0; run.GetSnapshot().Progress.ElitesDefeated < Elites; nodes++)
        {
            if (nodes == MaxNodes)
            {
                throw new InvalidOperationException($"The trophy walk beat fewer than {Elites} elites in {MaxNodes} nodes.");
            }

            Pass(run, meta);
        }

        CollectForayTrophies(catalog, meta);
        if (!HasEnoughSlots(catalog, meta))
        {
            throw new InvalidOperationException($"The trophy walk and its {MaxForays} forays left trophies in fewer than {TrophySlots} slots.");
        }

        return new TrophyWalk(run, meta);
    }

    // An elite drops a trophy only by chance, so the walk's elites leave too few. Forays, runs on the seeds after the
    // walk's, make up the rest, one after another until the trophies fill enough slots. A foray is played towards its
    // act's boss until its deck is beaten: each victory keeps what it dropped, and a defeat ends the run without undoing
    // it. The walk fails if the forays run out first.
    private static void CollectForayTrophies(IContentCatalog catalog, MetaProgression meta)
    {
        for (ulong foray = 1; foray <= MaxForays && !HasEnoughSlots(catalog, meta); foray++)
        {
            Foray(catalog, meta, Seed + foray);
        }
    }

    private static void Foray(IContentCatalog catalog, MetaProgression meta, ulong seed)
    {
        RunSession run = RunSession.StartNewRun(
            new NewRunRequest(Commander, BattleModeKind.TacticalClash, seed, BreachDepth: 0),
            catalog,
            new BattleFactory(catalog),
            GoldenRunStore.Empty().Store);
        for (int nodes = 0; nodes < MaxForayNodes; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, MapNodeType.Boss);
            bool isBoss = run.GetSnapshot().Map.GetNode(next).NodeType == MapNodeType.Boss;
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            bool survived = isBoss ? RoomBattle.TryFight(run, meta) : TryPassClaimingCard(run, meta);
            if (isBoss || !survived || HasEnoughSlots(catalog, meta))
            {
                return;
            }
        }

        throw new InvalidOperationException($"The foray on seed {seed} neither fell nor reached its act's boss in {MaxForayNodes} nodes.");
    }

    private static bool TryPassClaimingCard(RunSession run, MetaProgression meta)
    {
        if (run.GetSnapshot().Phase != RunPhase.InBattle)
        {
            return RoomPassage.TryThrough(run, meta);
        }

        if (!RoomBattle.TryFight(run, meta))
        {
            return false;
        }

        if (run.GetSnapshot().PhaseState.PendingReward is { CardClaimed: false, CardChoices.Count: > 0 } reward)
        {
            RoomRequire.Succeeded(run.ClaimRewardCard(reward.CardChoices[0].CardDefId), "claiming the foray's reward card");
        }

        RoomRequire.Succeeded(run.FinishReward(), "leaving the foray's battle reward");
        return true;
    }

    private static bool HasEnoughSlots(IContentCatalog catalog, MetaProgression meta) =>
        meta.GetSnapshot().Cosmetics.UnlockedIds.Select(id => catalog.GetCosmetic(id).Slot).Distinct().Count() >= TrophySlots;

    // Takes the next node towards an elite: the armory's first module, the vault's item and the last elite's spoils are
    // claimed, and every other room is passed as the room goldens pass it.
    private static void Pass(RunSession run, MetaProgression meta)
    {
        ActMapSnapshot map = run.GetSnapshot().Map;
        MapNodeId next = RoomRoute.Next(map, MapNodeType.Elite);
        RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
        RunSnapshot room = run.GetSnapshot();
        if (room.PhaseState.Stops.ActiveArmory is { } armory)
        {
            RoomRequire.Succeeded(run.ClaimArmoryGear(armory.GearChoices[0]), "claiming the armory's first gear module");
        }
        else if (room.PhaseState.Stops.ActiveVault is not null)
        {
            RoomRequire.Succeeded(run.ClaimVaultItem(), "claiming the vault's item");
        }
        else if (map.GetNode(next).NodeType == MapNodeType.Elite && room.Progress.ElitesDefeated == Elites - 1)
        {
            TakeLastEliteSpoils(run, meta);
        }
        else
        {
            RoomPassage.Through(run, meta);
        }
    }

    private static void TakeLastEliteSpoils(RunSession run, MetaProgression meta)
    {
        RoomBattle.Fight(run, meta);
        BattleRewardSnapshot reward = run.GetSnapshot().PhaseState.PendingReward
            ?? throw new InvalidOperationException("The last elite left no reward.");
        CardDefId hero = reward.CardChoices.FirstOrDefault(choice => choice.IsHero)?.CardDefId
            ?? throw new InvalidOperationException("The last elite's reward offers no hero card.");
        RoomRequire.Succeeded(run.ClaimRewardCard(hero), "claiming the last elite's hero card");
        RoomRequire.Succeeded(run.ClaimRewardRelic(), "claiming the last elite's relic");
        RoomRequire.Succeeded(run.FinishReward(), "leaving the last elite's reward");
    }
}
