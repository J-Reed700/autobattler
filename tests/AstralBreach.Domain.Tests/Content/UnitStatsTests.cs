using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Tests.Content;

/// <summary>
/// A stat change: each bonus moves its own stat and no other, and no bonus changes nothing. A unit keeps at least
/// 1 HP and a range of no less than none; a unit that never attacks gains no haste, and a slowing bonus leaves one
/// that does at 0.1 at the least; and leech stays from 0 to 0.95.
/// </summary>
public sealed class UnitStatsTests
{
    private static readonly UnitStats Base = new(
        MaxHp: 100,
        Offense: new UnitOffense(Attack: 20, Flux: 10, Haste: 1.0, CritChance: 0.25, CritMultiplier: 1.5),
        Armor: 3,
        Mana: new UnitMana(Max: 50, Regen: 5.0),
        Leech: 0.25,
        Range: 2,
        MoveTicks: 10);

    [Theory]
    [InlineData(nameof(StatModifier.MaxHp))]
    [InlineData(nameof(StatModifier.Attack))]
    [InlineData(nameof(StatModifier.Flux))]
    [InlineData(nameof(StatModifier.Armor))]
    [InlineData(nameof(StatModifier.Haste))]
    [InlineData(nameof(StatModifier.CritChance))]
    [InlineData(nameof(StatModifier.Leech))]
    [InlineData(nameof(StatModifier.ManaRegen))]
    [InlineData(nameof(StatModifier.Range))]
    public void EachBonusMovesItsOwnStatAlone(string stat)
    {
        (StatModifier bonus, UnitStats expected) = stat switch
        {
            nameof(StatModifier.MaxHp) => (new StatModifier { MaxHp = 5 }, Base with { MaxHp = 105 }),
            nameof(StatModifier.Attack) => (new StatModifier { Attack = 5 }, Base with { Offense = Base.Offense with { Attack = 25 } }),
            nameof(StatModifier.Flux) => (new StatModifier { Flux = 5 }, Base with { Offense = Base.Offense with { Flux = 15 } }),
            nameof(StatModifier.Armor) => (new StatModifier { Armor = 2 }, Base with { Armor = 5 }),
            nameof(StatModifier.Haste) => (new StatModifier { Haste = 0.25 }, Base with { Offense = Base.Offense with { Haste = 1.25 } }),
            nameof(StatModifier.CritChance) => (new StatModifier { CritChance = 0.25 }, Base with { Offense = Base.Offense with { CritChance = 0.5 } }),
            nameof(StatModifier.Leech) => (new StatModifier { Leech = 0.125 }, Base with { Leech = 0.375 }),
            nameof(StatModifier.ManaRegen) => (new StatModifier { ManaRegen = 2.5 }, Base with { Mana = Base.Mana with { Regen = 7.5 } }),
            nameof(StatModifier.Range) => (new StatModifier { Range = 1 }, Base with { Range = 3 }),
            _ => throw new ArgumentOutOfRangeException(nameof(stat), stat, "No such stat."),
        };

        Assert.Equal(expected, Base.With(bonus));
    }

    /// <summary>No bonus, even for a unit that never attacks and has no cast.</summary>
    [Fact]
    public void NoBonusChangesNothing()
    {
        UnitStats idle = Base with { Offense = Base.Offense with { Haste = 0.0 }, Mana = new UnitMana(Max: 0, Regen: 0.0) };

        Assert.Equal(Base, Base.With(default));
        Assert.Equal(idle, idle.With(default));
    }

    [Fact]
    public void AUnitKeepsAtLeastOneHp() =>
        Assert.Equal(1, Base.With(new StatModifier { MaxHp = -500 }).MaxHp);

    [Fact]
    public void ARangeNeverFallsBelowNone() =>
        Assert.Equal(0, Base.With(new StatModifier { Range = -5 }).Range);

    [Fact]
    public void AUnitThatNeverAttacksGainsNoHaste()
    {
        UnitStats idle = Base with { Offense = Base.Offense with { Haste = 0.0 } };

        Assert.Equal(0.0, idle.With(new StatModifier { Haste = 0.5 }).Offense.Haste);
    }

    [Fact]
    public void ASlowingBonusLeavesAnAttackerAtATenthOfAnAttackASecond() =>
        Assert.Equal(0.1, Base.With(new StatModifier { Haste = -5.0 }).Offense.Haste);

    [Theory]
    [InlineData(2.0, 0.95)]
    [InlineData(-1.0, 0.0)]
    public void LeechStaysFromNoneToItsCap(double bonus, double leech) =>
        Assert.Equal(leech, Base.With(new StatModifier { Leech = bonus }).Leech);

    [Fact]
    public void HasManaPoolReflectsPositiveMaxMana()
    {
        Assert.True(Base.HasManaPool);
        Assert.False((Base with { Mana = new UnitMana(Max: 0, Regen: 0.0) }).HasManaPool);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(2)]
    public void WithCardUpgradeBonusRejectsInvalidUpgradeLevels(int upgradeLevel) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Base.WithCardUpgradeBonus(upgradeLevel));
}
