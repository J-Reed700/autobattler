using AstralBreach.Application.Rules;
using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation.Glossary;

/// <summary>The glossary words the rules' own figures, so a rule that changes changes its text with it.</summary>
public sealed class GlossaryFiguresTests
{
    private static string BodyOf(string id) => GlossaryCatalog.Entries.Single(entry => entry.Id == id).Body;

    [Fact]
    public void RiftBleedStatesWhatItDeals() =>
        Assert.Contains($"Deals {RuleFigures.Current.Statuses.RiftBleedDamagePerStack} True Damage per stack", BodyOf("rift_bleed"), StringComparison.Ordinal);

    [Fact]
    public void RiftBleedDealsTwoPerStack() => Assert.Contains("Deals 2 True Damage", BodyOf("rift_bleed"), StringComparison.Ordinal);

    [Fact]
    public void BlightDetonatesForThreePerStack() => Assert.Contains("detonates for 3 Flux damage per stack", BodyOf("blight"), StringComparison.Ordinal);

    [Fact]
    public void TheBlightTraitsSecondTierBurnsForFivePerStack() =>
        Assert.Contains("Burns for 5 Flux/stack every 1.0s", BodyOf("trait_blight"), StringComparison.Ordinal);

    [Fact]
    public void EveryTraitEntryNamesTheThresholdsOfItsTiers()
    {
        RuleFigures figures = RuleFigures.Current;

        Assert.All(
            GlossaryCatalog.Entries.Where(entry => entry.Id.StartsWith("trait_", StringComparison.Ordinal)),
            entry => Assert.Contains($"({figures.Tier1Threshold} / {figures.Tier2Threshold} UNIQUE ALLIES)", entry.Meta, StringComparison.Ordinal));
    }

    [Fact]
    public void TauntStatesItsRadius() =>
        Assert.Contains($"within {RuleFigures.Current.TauntRadius} hexes", BodyOf("taunt"), StringComparison.Ordinal);
}
