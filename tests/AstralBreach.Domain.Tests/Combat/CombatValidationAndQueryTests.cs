using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class CombatValidationAndQueryTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(101)]
    public void UnitRejectsStartingHpOutsideOneToMaxHp(int startingHp)
    {
        UnitDefinition def = new UnitDefinitionBuilder().WithMaxHp(100).Build();

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Unit(new UnitId(1), def, Faction.Player, startingHp: startingHp));
    }

    [Theory]
    [InlineData(0.99)]
    [InlineData(0.0)]
    [InlineData(-1.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void SetEscalationMultiplierRejectsInvalidValues(double multiplier)
    {
        var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().Build(), Faction.Enemy);

        Assert.Throws<ArgumentOutOfRangeException>(() => unit.SetEscalationMultiplier(multiplier));
    }

    [Fact]
    public void ApplyCardUpgradeStatsRejectsNegativeAndAllowsZero()
    {
        var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(100).Build(), Faction.Player);

        unit.ApplyCardUpgradeStats(0);
        Assert.Equal(100, unit.Stats.MaxHp);
        Assert.Throws<ArgumentOutOfRangeException>(() => unit.ApplyCardUpgradeStats(-1));
    }

    [Fact]
    public void UnitQueriesReportManaUsageEffectiveHpPhaseNumbersAndAbilityImminence()
    {
        var ability = new AbilityDefinition(new AbilityDefId("ab_q"), "Q", "d", []);
        var caster = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(100).WithMaxMana(100).WithAbility(ability).Build(), Faction.Player);
        caster.AddShield(25);
        var noMana = new Unit(new UnitId(2), new UnitDefinitionBuilder().WithMaxMana(0).Build(), Faction.Player);

        Assert.True(caster.UsesMana);
        Assert.False(noMana.UsesMana);
        Assert.Equal(125, caster.EffectiveHp);
        Assert.Equal(1, caster.CurrentPhaseNumber);
        Assert.Equal(1, caster.TotalPhases);

        caster.AddMana(69);
        Assert.False(caster.IsAbilityImminent);
        caster.AddMana(1);
        Assert.True(caster.IsAbilityImminent);
        Assert.False(noMana.IsAbilityImminent);
    }

    [Fact]
    public void EffectContextRejectsNegativeXValue()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new EffectContext(new MiniCombatContext(), null, Faction.Player, null, null, null, XValue: -1));
    }

    [Fact]
    public void OrderAmountPreviewAppliesApexMultiplierAndRejectsNegativeStars()
    {
        int scaled = OrderAmountPreview.FluxScaledPlusPerEmber(
            baseAmount: 10,
            sourceEffectiveFlux: 20,
            fluxRatio: 0.5,
            apexMultiplier: 1.5,
            embersAfterCost: 2,
            bonusPerEmber: 4);

        Assert.Equal(38, scaled);
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            OrderAmountPreview.FluxScaledPlusPerEmber(10, 20, 0.5, 1.0, embersAfterCost: -1, bonusPerEmber: 4));
    }
}
