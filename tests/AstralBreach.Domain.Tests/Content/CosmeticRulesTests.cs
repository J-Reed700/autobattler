using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Run;

namespace AstralBreach.Domain.Tests.Content;

public sealed class CosmeticRulesTests
{
    [Theory]
    [InlineData(CosmeticUnlockKind.EliteAndBossDrop, false, false, true)]
    [InlineData(CosmeticUnlockKind.EliteAndBossDrop, false, true, true)]
    [InlineData(CosmeticUnlockKind.EliteAndBossDrop, true, false, true)]
    [InlineData(CosmeticUnlockKind.ApexOrBossDrop, false, false, false)]
    [InlineData(CosmeticUnlockKind.ApexOrBossDrop, false, true, true)]
    [InlineData(CosmeticUnlockKind.ApexOrBossDrop, true, false, true)]
    [InlineData(CosmeticUnlockKind.ActBossDrop, false, false, false)]
    [InlineData(CosmeticUnlockKind.ActBossDrop, false, true, false)]
    [InlineData(CosmeticUnlockKind.ActBossDrop, true, false, true)]
    public void BattleDropEligibilityMatchesEncounterSource(
        CosmeticUnlockKind kind,
        bool isBoss,
        bool isApex,
        bool expected)
    {
        var rule = new CosmeticUnlockRule(kind, null, null);

        Assert.True(rule.IsBattleDrop);
        Assert.Equal(expected, rule.IsEligibleForDrop(isBoss, isApex));
        Assert.False(rule.IsEarnedByRun(victory: true, BreachDepthModifiers.MaxBreachDepth, RunGrade.SPlus));
    }

    [Theory]
    [InlineData(true, 3, true)]
    [InlineData(true, 4, true)]
    [InlineData(true, 2, false)]
    [InlineData(false, 3, false)]
    [InlineData(false, 5, false)]
    public void BreachDepthVictoryRequiresVictoryAtOrAboveRequiredDepth(bool victory, int depth, bool expected)
    {
        CosmeticUnlockRule rule = CosmeticUnlockRule.ForBreachDepthVictory(3);

        Assert.False(rule.IsBattleDrop);
        Assert.False(rule.IsEligibleForDrop(isBoss: true, isApex: true));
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
        CosmeticUnlockRule rule = CosmeticUnlockRule.ForRunGrade(RunGrade.S);

        Assert.False(rule.IsBattleDrop);
        Assert.False(rule.IsEligibleForDrop(isBoss: true, isApex: true));
        Assert.Equal(expected, rule.IsEarnedByRun(victory, BreachDepthModifiers.MinBreachDepth, grade));
    }

    [Fact]
    public void UnlockRuleRejectsInvalidParameterCombinations()
    {
        Assert.Throws<ArgumentException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.EliteAndBossDrop, 0, null));
        Assert.Throws<ArgumentException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.ApexOrBossDrop, null, RunGrade.S));
        Assert.Throws<ArgumentException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.ActBossDrop, 1, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.BreachDepthVictory, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.BreachDepthVictory, -1, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.BreachDepthVictory, 6, null));
        Assert.Throws<ArgumentException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.BreachDepthVictory, 0, RunGrade.S));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.RunGradeAchieved, null, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.RunGradeAchieved, null, (RunGrade)99));
        Assert.Throws<ArgumentException>(() => new CosmeticUnlockRule(CosmeticUnlockKind.RunGradeAchieved, 0, RunGrade.S));
        Assert.Throws<ArgumentOutOfRangeException>(() => new CosmeticUnlockRule((CosmeticUnlockKind)99, null, null));
    }

    [Fact]
    public void SetRulesRequireAtLeastThreeMatchingPiecesAndTrackCompleteness()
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
        Assert.True(resonant.HasResonance);
        Assert.False(resonant.IsComplete);

        ActiveCosmeticSet? complete = CosmeticSetRules.Evaluate(fourSame, catalog);
        Assert.NotNull(complete);
        Assert.True(complete.HasResonance);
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
            Cosmetic("cos_a_crown", CosmeticSlot.Crown, CosmeticStyle.LaurelArc, CosmeticSetId.CitadelCommand),
            Cosmetic("cos_a_aura", CosmeticSlot.Aura, CosmeticStyle.HexShards, CosmeticSetId.CitadelCommand),
            Cosmetic("cos_a_frame", CosmeticSlot.Frame, CosmeticStyle.BrassBevel, CosmeticSetId.CitadelCommand),
            Cosmetic("cos_a_mantle", CosmeticSlot.Mantle, CosmeticStyle.WingPinions, CosmeticSetId.CitadelCommand),
            Cosmetic("cos_b_frame", CosmeticSlot.Frame, CosmeticStyle.HazardRim, CosmeticSetId.MachVanguard),
            Cosmetic("cos_b_mantle", CosmeticSlot.Mantle, CosmeticStyle.JetFins, CosmeticSetId.MachVanguard),
        ];
        return new TestContent(EdgeCaseRun.Commander) { Cosmetics = cosmetics.ToDictionary(static c => c.Id) };
    }

    private static HeroCosmeticDefinition Cosmetic(
        string id,
        CosmeticSlot slot,
        CosmeticStyle style,
        CosmeticSetId setId) => new(
            new CosmeticDefId(id),
            id,
            "Test.",
            slot,
            CosmeticRarity.Uncommon,
            new CosmeticLook(style, HexColor.Parse("#FFFFFF"), HexColor.Parse("#000000")),
            new CosmeticAcquisition(setId, CosmeticUnlockRule.EliteAndBoss));
}
