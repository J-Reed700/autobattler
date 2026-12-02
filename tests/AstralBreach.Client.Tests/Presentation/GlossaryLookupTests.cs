using System.Globalization;
using AstralBreach.Client.Presentation.Glossary;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class GlossaryLookupTests
{
    /// <summary>The Elite and Boss entries state what the deepest Breach Depth does to those fights, in its rule's figures.</summary>
    [Theory]
    [InlineData("elite")]
    [InlineData("boss")]
    public void StatesWhatTheDeepestBreachDepthDoesToEliteAndBossFights(string id)
    {
        BreachDepthModifiers deepest = BreachDepthModifiers.ForDepth(BreachDepthModifiers.MaxBreachDepth);
        string body = GlossaryLookup.Get(id).Body;

        Assert.Contains($"Breach Depth {deepest.Depth}", body, StringComparison.Ordinal);
        Assert.Contains($"+{Percent(deepest.Enemies.EliteBossHpBonusMultiplier - 1)}% HP", body, StringComparison.Ordinal);
        Assert.Contains($"{Percent(1 - deepest.Enemies.EliteBossCooldownMultiplier)}% shorter attack cooldowns", body, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("plasma_burn", "plasma_burn")]
    [InlineData("  Plasma Burn ", "plasma_burn")]
    [InlineData("PLASMABURN", "plasma_burn")]
    [InlineData("Frozen", "freeze")]
    public void FindsAnEntryByIdTitleOrAliasInAnyCase(string name, string id) => Assert.Equal(id, GlossaryLookup.Get(name).Id);

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void ABlankNameThrows(string name) => Assert.Throws<ArgumentException>(() => GlossaryLookup.Get(name));

    [Fact]
    public void AnUnknownNameThrows() => Assert.Throws<KeyNotFoundException>(() => GlossaryLookup.Get("no_such_entry"));

    [Fact]
    public void EveryRelatedIdNamesAnEntry()
    {
        foreach (GlossaryEntry entry in GlossaryCatalog.Entries)
        {
            Assert.All(entry.RelatedIds, id => Assert.Equal(id, GlossaryLookup.Get(id).Id));
        }
    }

    [Fact]
    public void EveryAliasNamesAnEntry()
    {
        foreach ((string alias, string id) in GlossaryLookup.Aliases)
        {
            Assert.Equal(id, GlossaryLookup.Get(id).Id);
            Assert.NotNull(GlossaryLookup.Get(alias));
        }
    }

    private static string Percent(double share) =>
        Math.Round(share * 100).ToString(CultureInfo.InvariantCulture);
}
