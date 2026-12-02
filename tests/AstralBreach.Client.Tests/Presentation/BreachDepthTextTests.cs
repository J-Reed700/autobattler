using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Run;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class BreachDepthTextTests
{
    [Fact]
    public void TheBadgeNamesTheDepth() => Assert.Equal("DEPTH 3", BreachDepthText.Badge(3));

    [Fact]
    public void TheBadgeWithTitleAndTheCompactFormShoutTheTitle()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(3);

        Assert.Equal("DEPTH 3 — VOLATILE ECONOMY", BreachDepthText.BadgeWithTitle(depth));
        Assert.Equal("D3 VOLATILE ECONOMY", BreachDepthText.Compact(depth));
    }

    [Fact]
    public void TheStandardBreachStatesTheCampaignRulesUnchanged() =>
        Assert.Equal("Standard campaign rules across Acts 1–3.", BreachDepthText.Rules(BreachDepthModifiers.ForDepth(0)));

    // The Client may not read the run's act count, so the sentence restates it; this keeps the two together.
    [Fact]
    public void TheStandardSentenceNamesTheActsARunHas() =>
        Assert.Contains($"Acts {RunActs.First}–{RunActs.Total}", BreachDepthText.Rules(BreachDepthModifiers.ForDepth(0)), StringComparison.Ordinal);

    [Theory]
    [InlineData(0, "Standard Breach")]
    [InlineData(1, "Reinforced Vanguard")]
    [InlineData(2, "Hardened Ordnance")]
    [InlineData(3, "Volatile Economy")]
    [InlineData(4, "Accelerated Waves")]
    [InlineData(5, "Astral Singularity")]
    public void EachDepthIsNamedByTheRuleItAddedLast(int depth, string title) =>
        Assert.Equal(title, BreachDepthText.Title(BreachDepthModifiers.ForDepth(depth)));

    [Fact]
    public void TheDepthIsSpelledOutWithItsName() =>
        Assert.Equal("Breach Depth 3 (Volatile Economy)", BreachDepthText.Named(BreachDepthModifiers.ForDepth(3)));

    [Fact]
    public void EachDeeperDepthAddsItsRuleWordedFromItsFigures()
    {
        Assert.Equal("Enemies gain +12% Max HP.", BreachDepthText.Rules(BreachDepthModifiers.ForDepth(1)));
        Assert.Equal(
            "Enemies gain +12% Max HP. Enemies gain +12% Attack & Flux. Void Market prices +15%; start with -15 Salvage. "
            + "Reinforcement waves (Pulse 3+) arrive 1 Pulse sooner. "
            + "Elites & Bosses gain +15% HP & 15% shorter attack cooldowns; Commander -10 Max HP.",
            BreachDepthText.Rules(BreachDepthModifiers.ForDepth(5)));
    }

    [Fact]
    public void AFigureThatIsNotAWholePercentageIsRefused()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(1) with
        {
            Enemies = BreachDepthModifiers.ForDepth(1).Enemies with { HpMultiplier = 1.125 }
        };

        Assert.Throws<ArgumentOutOfRangeException>(() => BreachDepthText.Rules(depth));
    }

    [Fact]
    public void ARuleThatIsNoneOfThemIsRefused()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(1) with { ActiveRules = [(BreachDepthRuleKind)99] };

        Assert.Throws<ArgumentOutOfRangeException>(() => BreachDepthText.Rules(depth));
    }

    [Fact]
    public void TheLinesAroundTheRulesNameTheirScreen()
    {
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(1);

        Assert.Equal("Reinforced Vanguard: Enemies gain +12% Max HP.", BreachDepthText.Tooltip(depth));
        Assert.Equal("Breach Depth 1: Enemies gain +12% Max HP.", BreachDepthText.SetupRules(depth));
        Assert.Equal("Active Depth Modifiers: Enemies gain +12% Max HP.", BreachDepthText.ActiveModifiers(depth));
    }
}
