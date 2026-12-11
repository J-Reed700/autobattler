using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>Verifies that shipped Act 1 maps split opening-floor skirmishes from later-floor skirmishes without hardcoding encounter IDs.</summary>
public sealed class ActOneEarlySkirmishTests
{
    [Fact]
    public void ShippedActOneOpeningFloorsDrawFromAStrictSubsetOfActOneSkirmishes()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        IReadOnlyList<EncounterDefinition> encounters = ContentOrder.ById(catalog.Encounters.Values, static e => e.Id.Value);
        IReadOnlyList<AnomalyEventDefinition> events = ContentOrder.ById(catalog.AnomalyEvents.Values, static e => e.Id.Value);
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        var earlySeen = new HashSet<EncounterDefId>();
        var lateSeen = new HashSet<EncounterDefId>();

        for (ulong seed = 1; seed <= 50; seed++)
        {
            ActMap map = generator.Generate(RunActs.First, seed, encounters, events, catalog.Units);
            foreach (MapNode node in map.Nodes.Where(static n => n.NodeType == MapNodeType.Skirmish))
            {
                if (node.Placement.Floor <= FloorRoleConstraintRule.EarlySkirmishLastFloor)
                {
                    earlySeen.Add(node.EncounterId!.Value);
                }
                else
                {
                    lateSeen.Add(node.EncounterId!.Value);
                }
            }
        }

        int totalActOneSkirmishes = encounters.Count(static e => e.ActNumber == RunActs.First && e.Tier == EncounterTier.Skirmish);
        Assert.NotEmpty(earlySeen);
        Assert.True(earlySeen.Count < totalActOneSkirmishes, "Opening floors must draw from a strict subset of Act 1 skirmishes.");
        Assert.True(lateSeen.Except(earlySeen).Any(), "Later Act 1 floors must roll skirmishes kept off the opening floors.");
    }
}
