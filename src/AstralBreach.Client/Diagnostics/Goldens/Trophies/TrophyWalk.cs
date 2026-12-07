using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Rooms;
using AstralBreach.Client.Startup;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Trophies;

/// <summary>
/// A seeded run walked through the Application API GameApp uses until it has beaten three elites, and the player's
/// unsaved progression, which collected the trophies they dropped. On its way the walk claims the armory's first gear
/// module and the vault's item, so the run carries gear in its stash, and from the last elite's reward its first hero
/// card and its relic; it passes every other room as the room goldens pass it. The walk is the same every time, so the
/// deck viewer's and the title's goldens show the same trophies.
/// </summary>
internal sealed class TrophyWalk
{
    private const ulong Seed = 4;
    private const ulong ExtraTrophySeed = 34;
    private const int Elites = 3;

    // The seeded walk beats its third elite at its eighth node; this many means the route changed.
    private const int MaxNodes = 16;
    private const int MaxBossNodes = 24;

    private static readonly CommanderDefId Commander = new("vaelis");

    private TrophyWalk(RunSession run, MetaProgression meta)
    {
        Run = run;
        Meta = meta;
    }

    /// <summary>The walked run, back on the act map after its third elite.</summary>
    public RunSession Run { get; }

    /// <summary>The player's progression, which owns the trophies the elites dropped and nothing else.</summary>
    public MetaProgression Meta { get; }

    /// <exception cref="InvalidOperationException">The walk failed, or met fewer than three elites on its way.</exception>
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

        EnsureThreeDistinctSlotTrophies(catalog, meta);
        return new TrophyWalk(run, meta);
    }

    private static void EnsureThreeDistinctSlotTrophies(IContentCatalog catalog, MetaProgression meta)
    {
        if (DistinctSlotCount(meta, catalog) < Elites)
        {
            _ = TryPlayToBossVictory(catalog, meta, ExtraTrophySeed);
        }

        if (meta.GetSnapshot().Cosmetics.UnlockedIds.Count < Elites || DistinctSlotCount(meta, catalog) < Elites)
        {
            throw new InvalidOperationException("The trophy walk could not collect three trophies across distinct slots.");
        }
    }

    private static int DistinctSlotCount(MetaProgression meta, IContentCatalog catalog) =>
        meta.GetSnapshot().Cosmetics.UnlockedIds.Select(id => catalog.GetCosmetic(id).Slot).Distinct().Count();

    private static bool TryPlayToBossVictory(IContentCatalog catalog, MetaProgression meta, ulong seed)
    {
        RunSession run = RunSession.StartNewRun(
            new NewRunRequest(Commander, BattleModeKind.TacticalClash, seed, BreachDepth: 0),
            catalog,
            new BattleFactory(catalog),
            GoldenRunStore.Empty().Store);
        for (int nodes = 0; nodes < MaxBossNodes; nodes++)
        {
            MapNodeId next = RoomRoute.Next(run.GetSnapshot().Map, MapNodeType.Boss);
            bool isBoss = run.GetSnapshot().Map.GetNode(next).NodeType == MapNodeType.Boss;
            RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
            if (isBoss)
            {
                return RoomBattle.TryFight(run, meta);
            }

            if (!TryPassClaimingCard(run, meta))
            {
                return false;
            }
        }

        throw new InvalidOperationException($"The helper run did not reach an act boss in {MaxBossNodes} nodes.");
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
            RoomRequire.Succeeded(run.ClaimRewardCard(reward.CardChoices[0].CardDefId), "claiming helper reward card");
        }

        RoomRequire.Succeeded(run.FinishReward(), "leaving helper battle reward");
        return true;
    }

    // Takes the next node towards an elite: the armory's first module, the vault's item and the last elite's spoils are
    // claimed, and every other room is passed as the room goldens pass it.
    private static void Pass(RunSession run, MetaProgression meta)
    {
        ActMapSnapshot map = run.GetSnapshot().Map;
        MapNodeId next = RoomRoute.Next(map, MapNodeType.Elite);
        RoomRequire.Succeeded(run.SelectMapNode(next), $"selecting map node {next}");
        RunSnapshot room = run.GetSnapshot();
        if (room.PhaseState.ActiveArmory is { } armory)
        {
            RoomRequire.Succeeded(run.ClaimArmoryGear(armory.GearChoices[0]), "claiming the armory's first gear module");
        }
        else if (room.PhaseState.ActiveVault is not null)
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
