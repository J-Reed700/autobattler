using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Content;

public sealed class EncounterTierRulesTests
{
    [Theory]
    [InlineData(0, SectorModifier.None, PromotionStage.Base)]
    [InlineData(1, SectorModifier.None, PromotionStage.Base)]
    [InlineData(2, SectorModifier.None, PromotionStage.Veteran)]
    [InlineData(3, SectorModifier.None, PromotionStage.Veteran)]
    [InlineData(4, SectorModifier.None, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.None, PromotionStage.Apex)]
    [InlineData(0, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(1, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(2, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(3, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(4, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(0, SectorModifier.IonStorm, PromotionStage.Base)]
    [InlineData(2, SectorModifier.FluxSurge, PromotionStage.Veteran)]
    [InlineData(4, SectorModifier.GravityWell, PromotionStage.Apex)]
    public void BossVisualStageFollowsBreachDepthAndOverclockEscalation(
        int breachDepth,
        SectorModifier modifier,
        PromotionStage expected)
    {
        Assert.Equal(expected, EncounterTierRules.BossVisualStage(breachDepth, modifier));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(6)]
    public void BossVisualStageRefusesOutOfRangeBreachDepth(int invalidDepth)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.BossVisualStage(invalidDepth, SectorModifier.None));
    }

    [Fact]
    public void BossVisualStageRefusesUndefinedSectorModifier()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.BossVisualStage(0, (SectorModifier)999));
    }

    [Theory]
    [InlineData(1, PromotionStage.Veteran)]
    [InlineData(2, PromotionStage.Veteran)]
    [InlineData(3, PromotionStage.Apex)]
    [InlineData(4, PromotionStage.Apex)]
    [InlineData(5, PromotionStage.Apex)]
    public void OverclockedEliteVisualStageEscalatesFromActThreeOnward(int actNumber, PromotionStage expected)
    {
        Assert.Equal(expected, EncounterTierRules.OverclockedEliteVisualStage(actNumber));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void OverclockedEliteVisualStageRefusesInvalidAct(int invalidAct)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => EncounterTierRules.OverclockedEliteVisualStage(invalidAct));
    }

    [Fact]
    public void BossEncounterEscalatesOnlyBossClassUnitsNotMinionsOrNonBossBearers()
    {
        Assert.Equal(
            PromotionStage.Apex,
            EncounterTierRules.EnemyVisualStageFor(EncounterTier.Boss, actNumber: 2, breachDepth: 2, SectorModifier.Overclocked, UnitClass.Boss, isDoctrineBearer: false));
        Assert.Equal(
            PromotionStage.Base,
            EncounterTierRules.EnemyVisualStageFor(EncounterTier.Boss, actNumber: 2, breachDepth: 2, SectorModifier.Overclocked, UnitClass.Champion, isDoctrineBearer: true));
        Assert.Equal(
            PromotionStage.Base,
            EncounterTierRules.EnemyVisualStageFor(EncounterTier.Boss, actNumber: 5, breachDepth: 5, SectorModifier.Overclocked, UnitClass.Swarm, isDoctrineBearer: false));
    }

    [Theory]
    [InlineData(1, SectorModifier.Overclocked, true, PromotionStage.Veteran)]
    [InlineData(2, SectorModifier.Overclocked, true, PromotionStage.Veteran)]
    [InlineData(3, SectorModifier.Overclocked, true, PromotionStage.Apex)]
    [InlineData(4, SectorModifier.Overclocked, true, PromotionStage.Apex)]
    [InlineData(5, SectorModifier.Overclocked, true, PromotionStage.Apex)]
    [InlineData(3, SectorModifier.Overclocked, false, PromotionStage.Base)]
    [InlineData(3, SectorModifier.None, true, PromotionStage.Base)]
    [InlineData(3, SectorModifier.IonStorm, true, PromotionStage.Base)]
    public void EliteEncounterEscalatesOnlyOverclockedDoctrineBearers(
        int actNumber,
        SectorModifier modifier,
        bool isDoctrineBearer,
        PromotionStage expected)
    {
        Assert.Equal(
            expected,
            EncounterTierRules.EnemyVisualStageFor(EncounterTier.Elite, actNumber, breachDepth: 5, modifier, UnitClass.Champion, isDoctrineBearer));
    }

    [Fact]
    public void SkirmishEnemiesAlwaysDisplayBaseVisualStage()
    {
        Assert.Equal(
            PromotionStage.Base,
            EncounterTierRules.EnemyVisualStageFor(EncounterTier.Skirmish, actNumber: 5, breachDepth: 5, SectorModifier.Overclocked, UnitClass.Champion, isDoctrineBearer: true));
    }

    [Fact]
    public void EnemyVisualStageRefusesUndefinedTierOrUnitClass()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EncounterTierRules.EnemyVisualStageFor((EncounterTier)99, 1, 0, SectorModifier.None, UnitClass.Champion, isDoctrineBearer: false));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EncounterTierRules.EnemyVisualStageFor(EncounterTier.Skirmish, 1, 0, SectorModifier.None, (UnitClass)99, isDoctrineBearer: false));
    }

    [Theory]
    [InlineData(MapNodeType.Boss, 1, 0, SectorModifier.None, PromotionStage.Base)]
    [InlineData(MapNodeType.Boss, 1, 0, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(MapNodeType.Boss, 1, 2, SectorModifier.None, PromotionStage.Veteran)]
    [InlineData(MapNodeType.Boss, 1, 2, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(MapNodeType.Boss, 1, 4, SectorModifier.None, PromotionStage.Apex)]
    [InlineData(MapNodeType.Elite, 2, 0, SectorModifier.Overclocked, PromotionStage.Veteran)]
    [InlineData(MapNodeType.Elite, 3, 0, SectorModifier.Overclocked, PromotionStage.Apex)]
    [InlineData(MapNodeType.Elite, 3, 0, SectorModifier.None, PromotionStage.Base)]
    [InlineData(MapNodeType.Skirmish, 5, 5, SectorModifier.Overclocked, PromotionStage.Base)]
    [InlineData(MapNodeType.ForgeCamp, 5, 5, SectorModifier.None, PromotionStage.Base)]
    [InlineData(MapNodeType.VoidMarket, 5, 5, SectorModifier.None, PromotionStage.Base)]
    [InlineData(MapNodeType.AnomalyShrine, 5, 5, SectorModifier.None, PromotionStage.Base)]
    [InlineData(MapNodeType.TreasureVault, 5, 5, SectorModifier.None, PromotionStage.Base)]
    [InlineData(MapNodeType.ArmoryRelay, 5, 5, SectorModifier.None, PromotionStage.Base)]
    public void FeaturedUnitStageForCoversEveryMapNodeType(
        MapNodeType nodeType,
        int actNumber,
        int breachDepth,
        SectorModifier modifier,
        PromotionStage expected)
    {
        Assert.Equal(expected, EncounterTierRules.FeaturedUnitStageFor(nodeType, actNumber, breachDepth, modifier));
    }

    [Fact]
    public void FeaturedUnitStageForRefusesUndefinedNodeTypeAndInvalidNonCombatContext()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EncounterTierRules.FeaturedUnitStageFor((MapNodeType)99, 1, 0, SectorModifier.None));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EncounterTierRules.FeaturedUnitStageFor(MapNodeType.ForgeCamp, actNumber: 0, breachDepth: 0, SectorModifier.None));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            EncounterTierRules.FeaturedUnitStageFor(MapNodeType.ForgeCamp, actNumber: 1, breachDepth: 9, SectorModifier.None));
    }
}
