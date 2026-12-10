using AstralBreach.Client.Presentation.Glossary;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class GlossarySpanFinderTests
{
    [Fact]
    public void FindsNamesLeftToRight()
    {
        IReadOnlyList<GlossarySpan> spans = GlossarySpanFinder.Find("Freeze then Stasis", excludeId: null);

        Assert.Equal([(0, "freeze"), (12, "stasis")], spans.Select(span => (span.Start, span.Entry.Id)));
    }

    [Fact]
    public void NeverOverlapsTwoNames()
    {
        IReadOnlyList<GlossarySpan> spans = GlossarySpanFinder.Find("Plasma Burn Eclipse Trait", excludeId: null);

        Assert.Equal(spans.OrderBy(span => span.Start), spans);
        Assert.All(spans.Zip(spans.Skip(1)), pair => Assert.True(pair.First.Start + pair.First.Length <= pair.Second.Start));
    }

    [Fact]
    public void SkipsTheExcludedEntry() => Assert.Empty(GlossarySpanFinder.Find("Stasis", excludeId: "STASIS"));

    [Fact]
    public void ForgeTraitMatchesOnlyExplicitForgeTraitNotGenericForgeWords()
    {
        Assert.Equal(["trait_forge"], GlossarySpanFinder.Find("Forge Trait synergy", excludeId: null).Select(span => span.Entry.Id));
        Assert.DoesNotContain(
            GlossarySpanFinder.Find("Astral Foundry drones forge metal", excludeId: null),
            span => span.Entry.Id == "trait_forge");
    }

    [Fact]
    public void ExecuteMatchesFinisherKeywordButNotExecutesAnAttack()
    {
        Assert.Contains(
            GlossarySpanFinder.Find("Executes enemies below 20% HP.", excludeId: null),
            span => span.Entry.Id == "execute");
        Assert.DoesNotContain(
            GlossarySpanFinder.Find("Whenever an ally executes an attack, gain 1 Mana.", excludeId: null),
            span => span.Entry.Id == "execute");
    }

    [Fact]
    public void SplitsPolarityShiftAndHexShiftWithoutMatchingBareShift()
    {
        Assert.Contains(
            GlossarySpanFinder.Find("On Polarity Shift or Shift Polarity.", excludeId: null),
            span => span.Entry.Id == "polarity_shift");
        Assert.Contains(
            GlossarySpanFinder.Find("Whenever an ally Hex-Shifts.", excludeId: null),
            span => span.Entry.Id == "hex_shift");
        Assert.Empty(GlossarySpanFinder.Find("Units shift stances.", excludeId: null));
    }

    [Fact]
    public void ModuleMatchesArmamentSlotButNotCyberneticGearModule()
    {
        Assert.Contains(
            GlossarySpanFinder.Find("Equip Module: +10 Flux.", excludeId: null),
            span => span.Entry.Id == "module");
        Assert.DoesNotContain(
            GlossarySpanFinder.Find("No Cybernetic Gear module was recovered.", excludeId: null),
            span => span.Entry.Id == "module");
    }

    [Theory]
    [InlineData("Temper your construct.", "temper")]
    [InlineData("Exhaust.", "exhaust")]
    [InlineData("Carries a Doctrine.", "doctrine")]
    [InlineData("During Command Phase.", "command_phase")]
    [InlineData("Guards adjacent allies.", "guard")]
    [InlineData("Plating: +20 Max HP.", "plating")]
    [InlineData("Module: +1 Ember.", "module")]
    [InlineData("Gain 2 Embers.", "ember")]
    public void FindsEveryAddedAndRenamedGlossaryTerm(string text, string expectedId) =>
        Assert.Contains(GlossarySpanFinder.Find(text, excludeId: null), span => span.Entry.Id == expectedId);
}
