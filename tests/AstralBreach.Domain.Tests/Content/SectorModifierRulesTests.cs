using AstralBreach.Domain.Battle.Scaling;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>Every sector modifier's rules live in one table; the policies that apply them read it.</summary>
public sealed class SectorModifierRulesTests
{
    [Fact]
    public void EveryModifierHasARuleNamingIt() =>
        Assert.All(Enum.GetValues<SectorModifier>(), modifier => Assert.Equal(modifier, SectorModifierRules.For(modifier).Modifier));

    [Fact]
    public void OnlyOverclockedIsApex() =>
        Assert.Equal(
            [SectorModifier.Overclocked],
            Enum.GetValues<SectorModifier>().Where(modifier => SectorModifierRules.For(modifier).IsApex));

    [Fact]
    public void AValueOutsideTheModifiersHasNoRule()
    {
        const SectorModifier notAModifier = (SectorModifier)99;

        ArgumentOutOfRangeException thrown = Assert.Throws<ArgumentOutOfRangeException>(() => SectorModifierRules.For(notAModifier));

        Assert.Equal(notAModifier, thrown.ActualValue);
    }

    [Fact]
    public void ASectorWithNoModifierChangesNothing()
    {
        SectorModifierRule none = SectorModifierRules.For(SectorModifier.None);

        Assert.Equal(SectorCombatEffect.Unchanged, none.Combat);
        Assert.Equal(1234, none.Salvage.Apply(1234));
        Assert.Equal(0, none.RewardUpgradeLevel);
    }

    [Theory]
    [InlineData(SectorModifier.BountySignal, 100, 145)]
    [InlineData(SectorModifier.GravityWell, 100, 120)]
    [InlineData(SectorModifier.Overclocked, 100, 150)]
    public void SalvageIsScaledAndAddedToAsTheRuleStates(SectorModifier modifier, int salvage, int expected) =>
        Assert.Equal(expected, SectorModifierRules.For(modifier).Salvage.Apply(salvage));

    [Fact]
    public void AnOverclockedShieldGrowsEachAct()
    {
        EnemyShieldRule shield = SectorModifierRules.For(SectorModifier.Overclocked).Combat.EnemyShield;

        Assert.Equal(shield.Flat + (2 * shield.PerAct), shield.FlatIn(3));
    }

    [Fact]
    public void FluxSurgeUpgradesEveryRewardCardAndBountyGuaranteesAnItem()
    {
        Assert.True(SectorModifierRules.For(SectorModifier.FluxSurge).UpgradesEveryRewardCard);
        Assert.True(SectorModifierRules.For(SectorModifier.FluxSurge).RewardUpgradeLevel > 0);
        Assert.True(SectorModifierRules.For(SectorModifier.BountySignal).GuaranteesItem);
        Assert.False(SectorModifierRules.For(SectorModifier.IonStorm).GuaranteesItem);
    }

    [Fact]
    public void TheScalingPolicyAppliesTheTablesCombatEffect()
    {
        SectorModifier modifier = SectorModifier.GravityWell;
        SectorCombatEffect effect = SectorModifierRules.For(modifier).Combat;

        SectorCombatScaling scaling = SectorScalingPolicy.Compute(actNumber: 1, floorIndex: 0, isEliteOrBoss: false, modifier, breachDepth: 0);

        Assert.Equal(effect.OpeningStasis, scaling.OpeningFrontlineStasis);
        Assert.Equal(effect.HpMultiplier, scaling.EnemyStats.HpMultiplier);
    }

    [Fact]
    public void ThePolicyRefusesAModifierTheTableDoesNotKnow() =>
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            SectorScalingPolicy.Compute(actNumber: 1, floorIndex: 0, isEliteOrBoss: false, (SectorModifier)99, breachDepth: 0));
}
