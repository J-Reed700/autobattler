using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class UnitEntityTests
{
    private static UnitDefinition CreateUnitDef(
        int maxHp = 100,
        int attack = 20,
        int flux = 30,
        double haste = 1.0,
        int armor = 5,
        int maxMana = 100,
        double manaRegen = 10.0,
        AbilityDefinition? ability = null)
    {
        return new UnitDefinition(
            new UnitDefId("test_unit"),
            "Test Unit",
            UnitClass.Champion,
            MovementArchetype.Vanguard,
            TargetingPriority.Nearest,
            new UnitStats(
                MaxHp: maxHp,
                Attack: attack,
                Flux: flux,
                Haste: haste,
                Armor: armor,
                MaxMana: maxMana,
                ManaRegen: manaRegen,
                CritChance: 0.0,
                CritMultiplier: 1.5,
                Leech: 0.0,
                Range: 1,
                MoveTicks: 10),
            Reforming: false,
            ActiveAbility: ability);
    }

    [Fact]
    public void ApplyDamageShieldAbsorbsBeforeHp()
    {
        var unit = new Unit(new UnitId(1), CreateUnitDef(maxHp: 100, armor: 0), Faction.Player);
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
        Unit kineticTarget = new(new UnitId(1), CreateUnitDef(maxHp: 100, armor: 8), Faction.Enemy);
        Unit fluxTarget = new(new UnitId(2), CreateUnitDef(maxHp: 100, armor: 8), Faction.Enemy);
        Unit trueTarget = new(new UnitId(3), CreateUnitDef(maxHp: 100, armor: 8), Faction.Enemy);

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
        var kineticVictim = new Unit(new UnitId(1), CreateUnitDef(maxHp: 100, armor: 0), Faction.Enemy);
        kineticVictim.Statuses.AddStacks(StatusType.Overload, 2);

        var fluxVictim = new Unit(new UnitId(2), CreateUnitDef(maxHp: 100, armor: 0), Faction.Enemy);
        fluxVictim.Statuses.AddStacks(StatusType.Overload, 1);

        var trueVictim = new Unit(new UnitId(3), CreateUnitDef(maxHp: 100, armor: 0), Faction.Enemy);
        trueVictim.Statuses.AddStacks(StatusType.Overload, 3);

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
        var unit = new Unit(new UnitId(1), CreateUnitDef(maxHp: 200, armor: 0), Faction.Player, startingHp: 50);
        unit.Statuses.AddStacks(StatusType.Blight, 1);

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
        var unit = new Unit(new UnitId(1), CreateUnitDef(haste: 2.0, manaRegen: 10.0, maxMana: 50, ability: ability), Faction.Player);
        unit.AddMana(50);
        Assert.True(unit.CanCastAbility);

        bool frozeAtFive = unit.Statuses.AddStacks(StatusType.Stasis, 5);
        Assert.False(frozeAtFive);
        Assert.False(unit.Statuses.IsFrozen);
        // 5 stacks * 6% = 30% slow -> 0.70 multiplier
        Assert.Equal(1.4, unit.EffectiveHaste, precision: 6);
        Assert.Equal(7.0, unit.EffectiveManaRegen, precision: 6);

        bool frozeAtTen = unit.Statuses.AddStacks(StatusType.Stasis, 5);
        Assert.True(frozeAtTen);
        Assert.True(unit.Statuses.IsFrozen);
        Assert.Equal(0, unit.Statuses.GetStacks(StatusType.Stasis));
        Assert.Equal(StatusContainer.StasisFreezeDurationTicks, unit.Statuses.FreezeRemainingTicks);
        Assert.Equal(0.0, unit.EffectiveHaste);
        Assert.Equal(0.0, unit.EffectiveManaRegen);
        Assert.False(unit.CanCastAbility);

        for (int i = 0; i < StatusContainer.StasisFreezeDurationTicks; i++)
        {
            unit.Statuses.TickFreeze();
        }

        Assert.False(unit.Statuses.IsFrozen);
        Assert.Equal(2.0, unit.EffectiveHaste, precision: 6);
        Assert.True(unit.CanCastAbility);
    }

    [Fact]
    public void PromoteIncreasesTierStatsAndCurrentHpProportionally()
    {
        var unit = new Unit(new UnitId(1), CreateUnitDef(maxHp: 100, attack: 20, flux: 40, haste: 1.0, armor: 4), Faction.Player, startingHp: 60);

        unit.Promote();

        Assert.Equal(2, unit.Tier);
        Assert.Equal(145, unit.Stats.MaxHp);
        Assert.Equal(27, unit.Stats.Attack);
        Assert.Equal(54, unit.Stats.Flux);
        Assert.Equal(6, unit.Stats.Armor);
        Assert.Equal(1.1, unit.Stats.Haste, precision: 3);
        // Gains the +45 MaxHp delta onto CurrentHp (60 + 45 = 105).
        Assert.Equal(105, unit.CurrentHp);

        // Dead units do not promote.
        unit.ApplyDamage(500, DamageType.True);
        Assert.False(unit.IsAlive);
        unit.Promote();
        Assert.Equal(2, unit.Tier);
    }

    [Fact]
    public void ManaClampsAtMaxManaAndGatesCastReadiness()
    {
        var ability = new AbilityDefinition(new AbilityDefId("nova"), "Nova", "Test", []);
        var caster = new Unit(new UnitId(1), CreateUnitDef(maxMana: 60, ability: ability), Faction.Player);
        var noManaUnit = new Unit(new UnitId(2), CreateUnitDef(maxMana: 0, ability: ability), Faction.Player);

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
}
