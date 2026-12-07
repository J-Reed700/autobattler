using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CosmeticTextTests
{
    [Fact]
    public void EverySetHasANameAndUnknownSetThrows()
    {
        foreach (CosmeticSetId setId in Enum.GetValues<CosmeticSetId>())
        {
            Assert.False(string.IsNullOrWhiteSpace(CosmeticText.SetName(setId)));
            Assert.Equal(CosmeticText.SetName(setId).ToUpperInvariant(), CosmeticText.SetNameCaps(setId));
        }

        Assert.Throws<ArgumentOutOfRangeException>(() => CosmeticText.SetName((CosmeticSetId)99));
    }

    [Fact]
    public void UnlockRulesFormatEveryKindCleanly()
    {
        Assert.Equal("Elite & Boss Trophy", CosmeticText.UnlockRule(CosmeticUnlockRule.EliteAndBoss));
        Assert.Equal("Apex Elite & Boss Trophy", CosmeticText.UnlockRule(CosmeticUnlockRule.ApexOrBoss));
        Assert.Equal("Act Boss Trophy", CosmeticText.UnlockRule(CosmeticUnlockRule.ActBoss));
        Assert.Equal("Clear Breach Depth 3+", CosmeticText.UnlockRule(CosmeticUnlockRule.ForBreachDepthVictory(3)));
        Assert.Equal("Achieve Grade S+ Run", CosmeticText.UnlockRule(CosmeticUnlockRule.ForRunGrade(RunGrade.SPlus)));
    }

    [Fact]
    public void SetResonanceLabelsDistinguishResonanceAndCompleteSets()
    {
        var resonant = new ActiveCosmeticSetSnapshot(CosmeticSetId.CrucibleForge, 3, 4, HasResonance: true, IsComplete: false);
        var complete = new ActiveCosmeticSetSnapshot(CosmeticSetId.AbyssalPrism, 4, 4, HasResonance: true, IsComplete: true);

        Assert.Equal("CRUCIBLE FORGE · 3/4 SET RESONANCE", CosmeticText.SetResonanceLabel(resonant));
        Assert.Equal("ABYSSAL PRISM · 4/4 COMPLETE SET", CosmeticText.SetResonanceLabel(complete));
        Assert.Equal("3/4 SET RESONANCE", CosmeticText.SetStatusShort(resonant));
        Assert.Equal("4/4 COMPLETE SET", CosmeticText.SetStatusShort(complete));
        Assert.Contains("3+", CosmeticText.SetStatusShort(null), StringComparison.Ordinal);
    }
}
