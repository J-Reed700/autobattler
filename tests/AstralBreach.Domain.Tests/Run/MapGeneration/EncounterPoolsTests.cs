using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.MapGeneration;

namespace AstralBreach.Domain.Tests.Run.MapGeneration;

/// <summary>An act's map is drawn from its own encounters, and content short of a tier is refused, not patched with another tier's.</summary>
public sealed class EncounterPoolsTests
{
    private static readonly ActMapGenerator Generator = new(ActMapRuleValidator.ForPlayableMaps());

    [Fact]
    public void AnActsMapHoldsOnlyItsOwnEncounters()
    {
        ActMap map = Generator.Generate(2, 77UL, GeneratorTestContent.MultiActEncounters, GeneratorTestContent.Events, GeneratorTestContent.EmptyUnits);

        Assert.All(map.Nodes.Select(static node => node.EncounterId).OfType<EncounterDefId>(),
            static id => Assert.StartsWith("a2_", id.Value, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(EncounterTier.Skirmish)]
    [InlineData(EncounterTier.Elite)]
    [InlineData(EncounterTier.Boss)]
    public void AnActWithNoEncounterOfATierIsRefused(EncounterTier missing)
    {
        EncounterDefinition[] without = [.. GeneratorTestContent.MultiActEncounters.Where(encounter => encounter.Tier != missing)];

        var refusal = Assert.Throws<InvalidOperationException>(
            () => Generator.Generate(1, 77UL, without, GeneratorTestContent.Events, GeneratorTestContent.EmptyUnits));

        Assert.Contains(missing.ToString(), refusal.Message, StringComparison.Ordinal);
    }
}
