using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests.MapGeneration;

/// <summary>Verifies that shipped Act 1 maps keep high-threat skirmishes off the opening floors (Floors 0–2).</summary>
public sealed class ActOneEarlySkirmishTests
{
    private const int LastOpeningFloor = FloorRoleConstraintRule.FirstEliteFloor - 1;

    [Fact]
    public void ShippedActOneOpeningFloorsNeverRollTheHardestSkirmishes()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        IReadOnlyList<EncounterDefinition> encounters = ContentOrder.ById(catalog.Encounters.Values, static e => e.Id.Value);
        IReadOnlyList<AnomalyEventDefinition> events = ContentOrder.ById(catalog.AnomalyEvents.Values, static e => e.Id.Value);
        var generator = new ActMapGenerator(ActMapRuleValidator.ForPlayableMaps());
        ImmutableHashSet<EncounterDefId> brutalOpeners =
        [
            new("enc_act1_phantom_cutthroats"),
            new("enc_act1_knights_watch"),
            new("enc_02_ambush"),
            new("enc_08_flank_raiders"),
        ];

        for (ulong seed = 1; seed <= 50; seed++)
        {
            ActMap map = generator.Generate(RunActs.First, seed, encounters, events, catalog.Units);
            foreach (MapNode node in map.Nodes.Where(static n => n.NodeType == MapNodeType.Skirmish && n.Placement.Floor <= LastOpeningFloor))
            {
                Assert.DoesNotContain(node.EncounterId!.Value, brutalOpeners);
            }
        }
    }
}
