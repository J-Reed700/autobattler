using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class UnitEntityTests
{
    [Fact]
    public void ApplyDamageShieldAbsorbsBeforeHp()
    {
        var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(0).Build(), Faction.Player);
        unit.AddShield(30);

        DamageResult firstHit = unit.ApplyDamage(20, DamageType.Flux);
        Assert.Equal(20, firstHit.ShieldAbsorbed);
        Assert.Equal(0, firstHit.HpDamage);
        Assert.False(firstHit.KilledTarget);
        Assert.Equal(10, unit.Shield);
        Assert.Equal(100, unit.CurrentHp);

        DamageResult overflowHit = unit.ApplyDamage(25, DamageType.Flux);
        Assert.Equal(10, overflowHit.ShieldAbsorbed);
        Assert.Equal(15, overflowHit.HpDamage);
        Assert.False(overflowHit.KilledTarget);
        Assert.Equal(0, unit.Shield);
        Assert.Equal(85, unit.CurrentHp);
    }

    [Fact]
    public void ApplyDamageArmorMitigatesKineticOnlyNotFluxOrTrue()
    {
        Unit kineticTarget = new(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(8).Build(), Faction.Enemy);
        Unit fluxTarget = new(new UnitId(2), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(8).Build(), Faction.Enemy);
        Unit trueTarget = new(new UnitId(3), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(8).Build(), Faction.Enemy);

        DamageResult kineticRes = kineticTarget.ApplyDamage(20, DamageType.Kinetic);
        DamageResult fluxRes = fluxTarget.ApplyDamage(20, DamageType.Flux);
        DamageResult trueRes = trueTarget.ApplyDamage(20, DamageType.True);

        Assert.Equal(12, kineticRes.FinalAmount);
        Assert.Equal(88, kineticTarget.CurrentHp);

        Assert.Equal(20, fluxRes.FinalAmount);
        Assert.Equal(80, fluxTarget.CurrentHp);

        Assert.Equal(20, trueRes.FinalAmount);
        Assert.Equal(80, trueTarget.CurrentHp);

        // Minimum 1 damage invariant when Armor exceeds raw Kinetic damage.
        DamageResult chipRes = kineticTarget.ApplyDamage(3, DamageType.Kinetic);
        Assert.Equal(1, chipRes.FinalAmount);
    }

    [Fact]
    public void ApplyDamageOverloadAmplifiesNonTrueDamageBy20Percent()
    {
        var kineticVictim = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(0).Build(), Faction.Enemy);
        kineticVictim.AddStatusStacks(StatusType.Overload, 2);

        var fluxVictim = new Unit(new UnitId(2), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(0).Build(), Faction.Enemy);
        fluxVictim.AddStatusStacks(StatusType.Overload, 1);

        var trueVictim = new Unit(new UnitId(3), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(0).Build(), Faction.Enemy);
        trueVictim.AddStatusStacks(StatusType.Overload, 3);

        DamageResult kineticRes = kineticVictim.ApplyDamage(25, DamageType.Kinetic);
        DamageResult fluxRes = fluxVictim.ApplyDamage(25, DamageType.Flux);
        DamageResult trueRes = trueVictim.ApplyDamage(25, DamageType.True);

        Assert.Equal(30, kineticRes.FinalAmount);
        Assert.Equal(30, fluxRes.FinalAmount);
        Assert.Equal(25, trueRes.FinalAmount);
    }

    [Fact]
    public void BlightReducesHealingAndShieldingBy35Percent()
    {
        var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(200).WithArmor(0).Build(), Faction.Player, startingHp: 50);
        unit.AddStatusStacks(StatusType.Blight, 1);

        int healed = unit.Heal(100);
        int shielded = unit.AddShield(100);

        Assert.Equal(65, healed);
        Assert.Equal(115, unit.CurrentHp);
        Assert.Equal(65, shielded);
        Assert.Equal(65, unit.Shield);
    }

    [Fact]
    public void StasisSlowsHasteAndManaRegenAndFreezesAtTenStacks()
    {
        var ability = new AbilityDefinition(new AbilityDefId("bolt"), "Bolt", "Test", []);
        var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithHaste(2.0).WithManaRegen(10.0).WithMaxMana(50).WithAbility(ability).Build(), Faction.Player);
        unit.AddMana(50);
        Assert.True(unit.CanCastAbility);

        Assert.False(unit.Statuses.WouldFreeze(StatusType.Stasis, 5));
        unit.AddStatusStacks(StatusType.Stasis, 5);
        Assert.False(unit.Statuses.IsFrozen);
        // 5 stacks * 6% = 30% slow -> 0.70 multiplier
        Assert.Equal(1.4, unit.EffectiveHaste, precision: 6);
        Assert.Equal(7.0, unit.EffectiveManaRegen, precision: 6);

        Assert.True(unit.Statuses.WouldFreeze(StatusType.Stasis, 5));
        unit.AddStatusStacks(StatusType.Stasis, 5);
        Assert.True(unit.Statuses.IsFrozen);
        Assert.Equal(0, unit.Statuses.GetStacks(StatusType.Stasis));
        Assert.Equal(StatusContainer.StasisFreezeDurationTicks, unit.Statuses.FreezeRemainingTicks);
        Assert.Equal(0.0, unit.EffectiveHaste);
        Assert.Equal(0.0, unit.EffectiveManaRegen);
        Assert.False(unit.CanCastAbility);

        for (int i = 0; i < StatusContainer.StasisFreezeDurationTicks; i++)
        {
            unit.TickFreeze();
        }

        Assert.False(unit.Statuses.IsFrozen);
        Assert.Equal(2.0, unit.EffectiveHaste, precision: 6);
        Assert.True(unit.CanCastAbility);
    }

    [Fact]
    public void PromoteIncreasesTierStatsAndCurrentHpProportionally()
    {
        var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxHp(100).WithAttack(20).WithFlux(40).WithHaste(1.0).WithArmor(4).Build(), Faction.Player, startingHp: 60);

        unit.Promote();

        Assert.Equal(2, unit.Tier);
        Assert.Equal(145, unit.Stats.MaxHp);
        Assert.Equal(27, unit.Stats.Offense.Attack);
        Assert.Equal(54, unit.Stats.Offense.Flux);
        Assert.Equal(6, unit.Stats.Armor);
        Assert.Equal(1.1, unit.Stats.Offense.Haste, precision: 3);
        // Gains the +45 MaxHp delta onto CurrentHp (60 + 45 = 105).
        Assert.Equal(105, unit.CurrentHp);

        // Dead units do not promote.
        unit.ApplyDamage(500, DamageType.True);
        Assert.False(unit.IsAlive);
        Assert.Throws<InvalidOperationException>(unit.Promote);
        Assert.Equal(2, unit.Tier);
    }

    [Fact]
    public void ManaClampsAtMaxManaAndGatesCastReadiness()
    {
        var ability = new AbilityDefinition(new AbilityDefId("nova"), "Nova", "Test", []);
        var caster = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithMaxMana(60).WithAbility(ability).Build(), Faction.Player);
        var noManaUnit = new Unit(new UnitId(2), new UnitDefinitionBuilder().WithMaxMana(0).WithAbility(ability).Build(), Faction.Player);

        Assert.False(caster.CanCastAbility);
        double firstGain = caster.AddMana(40);
        Assert.Equal(40.0, firstGain, precision: 6);
        Assert.False(caster.CanCastAbility);

        double clampedGain = caster.AddMana(50);
        Assert.Equal(20.0, clampedGain, precision: 6);
        Assert.Equal(60.0, caster.Mana, precision: 6);
        Assert.True(caster.CanCastAbility);

        caster.ConsumeManaForCast();
        Assert.Equal(0.0, caster.Mana, precision: 6);
        Assert.False(caster.CanCastAbility);

        Assert.Equal(0.0, noManaUnit.AddMana(30), precision: 6);
        Assert.False(noManaUnit.CanCastAbility);
    }

    /// <summary>
    /// However stacks arrive, Stasis is spent on a freeze the moment it reaches the threshold, so no unit ever bears the
    /// threshold, and the slowest a unit is ever slowed is the deepest slow the rule states.
    /// </summary>
    [Fact]
    public void StasisNeverRestsAtTheFreezeThresholdSoTheDeepestSlowIsNeverPassed()
    {
        for (int step = 1; step <= StatusContainer.StasisFreezeThreshold + 2; step++)
        {
            var unit = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithHaste(1000.0).Build(), Faction.Player);
            double slowest = 1.0;
            for (int round = 0; round < 40; round++)
            {
                unit.AddStatusStacks(StatusType.Stasis, step);
                Assert.True(unit.Statuses.GetStacks(StatusType.Stasis) < StatusContainer.StasisFreezeThreshold);
                slowest = Math.Min(slowest, unit.Statuses.StasisSlowFactor);
                unit.TickFreeze();
                while (unit.Statuses.IsFrozen)
                {
                    unit.TickFreeze();
                }
            }

            Assert.True(slowest >= 1.0 - StatusContainer.StasisDeepestSlow - 1e-9);
        }

        var deepest = new Unit(new UnitId(2), new UnitDefinitionBuilder().Build(), Faction.Player);
        deepest.AddStatusStacks(StatusType.Stasis, StatusContainer.StasisFreezeThreshold - 1);
        Assert.Equal(1.0 - StatusContainer.StasisDeepestSlow, deepest.Statuses.StasisSlowFactor, precision: 9);
    }

    [Fact]
    public void ZeroBaseAttackHasZeroEffectiveAttackAndPreviewDamageMatchesApplyDamage()
    {
        var pacifist = new Unit(new UnitId(1), new UnitDefinitionBuilder().WithAttack(0).Build(), Faction.Player);
        Assert.Equal(0, pacifist.EffectiveAttack);

        var target = new Unit(new UnitId(2), new UnitDefinitionBuilder().WithMaxHp(100).WithArmor(5).Build(), Faction.Enemy);
        target.AddStatusStacks(StatusType.Overload, 1);

        int preview = target.PreviewDamage(25, DamageType.Kinetic);
        DamageResult applied = target.ApplyDamage(25, DamageType.Kinetic);

        Assert.Equal(applied.FinalAmount, preview);
        Assert.Equal(24, preview);
    }

    [Fact]
    public void LethalConfirmAccountsForOverloadOnTarget()
    {
        var attacker = new PositionedUnit(
            new Unit(new UnitId(1), new UnitDefinitionBuilder().WithAttack(25).WithRange(1).Build(), Faction.Player),
            HexCoord.FromOffset(0, 0));
        var targetUnit = new Unit(new UnitId(2), new UnitDefinitionBuilder().WithMaxHp(24).WithArmor(5).Build(), Faction.Enemy);
        var target = new PositionedUnit(targetUnit, HexCoord.FromOffset(1, 0));

        Assert.False(LethalConfirm.CanKillWithBasicAttack(attacker, target));
        targetUnit.AddStatusStacks(StatusType.Overload, 1);
        Assert.True(LethalConfirm.CanKillWithBasicAttack(attacker, target));
    }
}
