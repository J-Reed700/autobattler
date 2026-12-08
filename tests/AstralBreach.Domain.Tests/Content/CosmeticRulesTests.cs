using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Run;
using AstralBreach.TestSupport;

namespace AstralBreach.Domain.Tests.Content;

public sealed class CosmeticRulesTests
{
    [Theory]
    [InlineData(TrophyTier.EliteAndBoss, CosmeticDropSource.Elite, true)]
    [InlineData(TrophyTier.EliteAndBoss, CosmeticDropSource.ApexElite, true)]
    [InlineData(TrophyTier.EliteAndBoss, CosmeticDropSource.ActBoss, true)]
    [InlineData(TrophyTier.ApexOrBoss, CosmeticDropSource.Elite, false)]
    [InlineData(TrophyTier.ApexOrBoss, CosmeticDropSource.ApexElite, true)]
    [InlineData(TrophyTier.ApexOrBoss, CosmeticDropSource.ActBoss, true)]
    [InlineData(TrophyTier.ActBoss, CosmeticDropSource.Elite, false)]
    [InlineData(TrophyTier.ActBoss, CosmeticDropSource.ApexElite, false)]
    [InlineData(TrophyTier.ActBoss, CosmeticDropSource.ActBoss, true)]
    public void BattleDropEligibilityMatchesDropSource(TrophyTier tier, CosmeticDropSource source, bool expected)
    {
        var rule = new BattleTrophyUnlock(tier);

        Assert.Equal(expected, rule.IsEligibleForDrop(source));
        Assert.False(rule.IsEarnedByRun(victory: true, BreachDepthModifiers.MaxBreachDepth, RunGrade.SPlus));
    }

    [Fact]
    public void UnknownTiersAndDropSourcesAreRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => TrophyTiers.DropSources((TrophyTier)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BattleTrophyUnlock((TrophyTier)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BattleTrophyUnlock(TrophyTier.EliteAndBoss).IsEligibleForDrop((CosmeticDropSource)99));
        Assert.Throws<ArgumentOutOfRangeException>(() => new BreachDepthVictoryUnlock(3).IsEligibleForDrop((CosmeticDropSource)99));
    }

    [Theory]
    [InlineData(CosmeticDropSource.Elite)]
    [InlineData(CosmeticDropSource.ApexElite)]
    [InlineData(CosmeticDropSource.ActBoss)]
    public void MasteryUnlocksNeverDrop(CosmeticDropSource source)
    {
        Assert.False(new BreachDepthVictoryUnlock(3).IsEligibleForDrop(source));
        Assert.False(new RunGradeUnlock(RunGrade.S).IsEligibleForDrop(source));
    }

    [Theory]
    [InlineData(true, 3, true)]
    [InlineData(true, 4, true)]
    [InlineData(true, 2, false)]
    [InlineData(false, 3, false)]
    [InlineData(false, 5, false)]
    public void BreachDepthVictoryRequiresVictoryAtOrAboveRequiredDepth(bool victory, int depth, bool expected)
    {
        CosmeticUnlockRule rule = new BreachDepthVictoryUnlock(3);

        Assert.Equal(expected, rule.IsEarnedByRun(victory, depth, RunGrade.SPlus));
    }

    [Theory]
    [InlineData(true, RunGrade.S, true)]
    [InlineData(true, RunGrade.SPlus, true)]
    [InlineData(false, RunGrade.S, true)]
    [InlineData(true, RunGrade.A, false)]
    [InlineData(true, RunGrade.D, false)]
    public void RunGradeAchievedRequiresGradeAtOrAboveRequiredBand(bool victory, RunGrade grade, bool expected)
    {
        CosmeticUnlockRule rule = new RunGradeUnlock(RunGrade.S);

        Assert.Equal(expected, rule.IsEarnedByRun(victory, BreachDepthModifiers.MinBreachDepth, grade));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void ABreachDepthUnlockNeedsAPlayedDepth(int depth) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new BreachDepthVictoryUnlock(depth));

    [Fact]
    public void ARunGradeUnlockNeedsADefinedGrade() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new RunGradeUnlock((RunGrade)99));

    [Fact]
    public void EarningIsRefusedForAnUnplayedDepthOrUndefinedGrade()
    {
        var rule = new RunGradeUnlock(RunGrade.S);

        Assert.Throws<ArgumentOutOfRangeException>(() => rule.IsEarnedByRun(true, BreachDepthModifiers.MaxBreachDepth + 1, RunGrade.S));
        Assert.Throws<ArgumentOutOfRangeException>(() => rule.IsEarnedByRun(true, BreachDepthModifiers.MinBreachDepth, (RunGrade)99));
    }

    [Fact]
    public void SetRulesRequireTheResonanceThresholdOfMatchingPiecesAndTrackCompleteness()
    {
        TestContent catalog = BuildSetCatalog();
        var twoSame = new Dictionary<CosmeticSlot, CosmeticDefId>
        {
            [CosmeticSlot.Crown] = new("cos_a_crown"),
            [CosmeticSlot.Aura] = new("cos_a_aura"),
            [CosmeticSlot.Frame] = new("cos_b_frame"),
            [CosmeticSlot.Mantle] = new("cos_b_mantle"),
        };
        var threeSame = new Dictionary<CosmeticSlot, CosmeticDefId>
        {
            [CosmeticSlot.Crown] = new("cos_a_crown"),
            [CosmeticSlot.Aura] = new("cos_a_aura"),
            [CosmeticSlot.Frame] = new("cos_a_frame"),
            [CosmeticSlot.Mantle] = new("cos_b_mantle"),
        };
        var fourSame = new Dictionary<CosmeticSlot, CosmeticDefId>
        {
            [CosmeticSlot.Crown] = new("cos_a_crown"),
            [CosmeticSlot.Aura] = new("cos_a_aura"),
            [CosmeticSlot.Frame] = new("cos_a_frame"),
            [CosmeticSlot.Mantle] = new("cos_a_mantle"),
        };

        Assert.Null(CosmeticSetRules.Evaluate(twoSame, catalog));

        ActiveCosmeticSet? resonant = CosmeticSetRules.Evaluate(threeSame, catalog);
        Assert.NotNull(resonant);
        Assert.Equal(CosmeticSetId.CitadelCommand, resonant.SetId);
        Assert.Equal(3, resonant.EquippedCount);
        Assert.Equal(CosmeticSetRules.PiecesPerSet, resonant.TotalPieces);
        Assert.False(resonant.IsComplete);

        ActiveCosmeticSet? complete = CosmeticSetRules.Evaluate(fourSame, catalog);
        Assert.NotNull(complete);
        Assert.True(complete.IsComplete);
    }

    [Fact]
    public void SetRulesRejectUnknownCosmeticsAndSlotMismatches()
    {
        TestContent catalog = BuildSetCatalog();

        Assert.Throws<UnknownContentException>(() => CosmeticSetRules.Evaluate(
            new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Crown] = new("cos_missing") },
            catalog));

        Assert.Throws<InvalidOperationException>(() => CosmeticSetRules.Evaluate(
            new Dictionary<CosmeticSlot, CosmeticDefId> { [CosmeticSlot.Aura] = new("cos_a_crown") },
            catalog));
    }

    private static TestContent BuildSetCatalog()
    {
        HeroCosmeticDefinition[] cosmetics =
        [
            TestCosmetics.InStyle("cos_a_crown", CosmeticStyle.LaurelArc).InSet(CosmeticSetId.CitadelCommand),
            TestCosmetics.InStyle("cos_a_aura", CosmeticStyle.HexShards).InSet(CosmeticSetId.CitadelCommand),
            TestCosmetics.InStyle("cos_a_frame", CosmeticStyle.BrassBevel).InSet(CosmeticSetId.CitadelCommand),
            TestCosmetics.InStyle("cos_a_mantle", CosmeticStyle.WingPinions).InSet(CosmeticSetId.CitadelCommand),
            TestCosmetics.InStyle("cos_b_frame", CosmeticStyle.HazardRim).InSet(CosmeticSetId.MachVanguard),
            TestCosmetics.InStyle("cos_b_mantle", CosmeticStyle.JetFins).InSet(CosmeticSetId.MachVanguard),
        ];
        return new TestContent(EdgeCaseRun.Commander) { Cosmetics = cosmetics.ToDictionary(static c => c.Id) };
    }
}
