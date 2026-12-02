using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>
/// The threat the map shows for a battle node is the scaling the battle there applies, which the encounter's tier and
/// boss flag decide, whatever the node's type. Content short of a tier puts another tier's encounter on a node: an act
/// with no skirmishes fills its skirmish nodes with an elite, which the deepest Breach Depth scales harder.
/// </summary>
public sealed class MapThreatPreviewTests
{
    private const ulong Seed = 424242UL;
    private const int FirstAct = 1;

    [Fact]
    public void ASkirmishNodeHoldingAnEliteIsPreviewedWithTheScalingItsBattleApplies()
    {
        SyntheticContentCatalog catalog = FirstActWithoutSkirmishes();
        RunSession run = TestHelpers.StartRun(
            new NewRunRequest(new CommanderDefId("vaelis"), BattleModeKind.TacticalClash, Seed, BreachDepthModifiers.MaxBreachDepth),
            catalog,
            new BattleFactory(catalog),
            new InMemoryRunRepository());
        ActMapSnapshot map = run.GetSnapshot().Map;
        MapNodeSnapshot node = map.Route.ReachableNodeIds.Select(map.GetNode).First(node => node.NodeType == MapNodeType.Skirmish);
        Assert.NotNull(node.EncounterId);
        Assert.NotEqual(EncounterTier.Skirmish, catalog.GetEncounter(node.EncounterId.Value).Tier);

        Assert.Equal(RunOperationError.None, run.SelectMapNode(node.Id).Error);

        Assert.NotNull(run.ActiveBattle);
        EncounterSnapshot battle = run.ActiveBattle.GetSnapshot().Encounter;
        Assert.Equal(
            (battle.EnemyHpBonusPercent, battle.EnemyDamageBonusPercent),
            (BonusPercent(node.Threat.EnemyHpMultiplier), BonusPercent(node.Threat.EnemyDamageMultiplier)));
    }

    /// <summary>The real content with every first-act skirmish made an elite.</summary>
    private static SyntheticContentCatalog FirstActWithoutSkirmishes()
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(TestHelpers.LoadRealCatalog());
        foreach (EncounterDefinition skirmish in catalog.Encounters.Values
                     .Where(static encounter => encounter.ActNumber == FirstAct && encounter.Tier == EncounterTier.Skirmish)
                     .ToList())
        {
            catalog.Put(skirmish with { Tier = EncounterTier.Elite });
        }

        return catalog;
    }

    // As the battle's encounter snapshot rounds its bonus.
    private static int BonusPercent(double multiplier) => (int)Math.Round((multiplier - 1.0) * 100.0);
}
