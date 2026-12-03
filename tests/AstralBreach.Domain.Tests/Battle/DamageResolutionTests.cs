using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// What a hit does when it carries no damage or lands on a unit already fallen, and how hard a critical hit lands.
/// </summary>
public sealed class DamageResolutionTests
{
    private static readonly UnitDefId AllyId = new("unit_net_ally");
    private static readonly ItemDefinition ThornedPlate = new(new ItemDefId("item_net_thorns"), "Net Thorns", "", Passives: new ItemPassives(ThornsDamage: 5));

    [Fact]
    public void AHitForNothingDrawsNoThorns()
    {
        BattleAggregate battle = new BattleBuilder().WithCommanderItem(ThornedPlate).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 0, DamageType.Kinetic, DamageOrigin.Attack);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, enemy.CurrentHp);
    }

    [Fact]
    public void AHitOnAFallenUnitDrawsNoThorns()
    {
        BattleAggregate battle = new BattleBuilder().WithCommanderItem(ThornedPlate).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, battle.PlayerCommanderId, 10_000, DamageType.True, DamageOrigin.Attack);

        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 10, DamageType.Kinetic, DamageOrigin.Attack);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, enemy.CurrentHp);
    }

    /// <summary>A hit is critical only when the roll falls below the chance, so a roll equal to it is a plain hit.</summary>
    [Theory]
    [InlineData(0.25, false)]
    [InlineData(0.24, true)]
    public void AHitIsCriticalOnlyWhenTheRollFallsBelowTheChance(double roll, bool isCritical)
    {
        UnitDefinition enemy = new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy").Build();
        UnitDefinition quarterCritter = enemy with { BaseStats = enemy.BaseStats with { Offense = enemy.BaseStats.Offense with { CritChance = 0.25 } } };
        BattleAggregate battle = new BattleBuilder().WithUnit(quarterCritter).WithRng(new FixedRoll(roll)).Build();
        Unit attacker = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        DamageResult hit = battle.DealDamage(attacker.Id, battle.PlayerCommanderId, 20, DamageType.True, DamageOrigin.Attack);

        Assert.Equal(isCritical, hit.WasCritical);
    }

    /// <summary>
    /// A hit draws the target's thorns before it executes, so the execute's leech heals what the thorns took: the
    /// thorns take 5, then the 40-point execute leeches 20 and the attacker ends whole. Executing first would leech at
    /// full health and leave the thorns' 5 unhealed.
    /// </summary>
    [Fact]
    public void AHitDrawsThornsBeforeItExecutes()
    {
        AugmentDefId thorns = new("aug_net_thorns");
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .Build();
        UnitDefinition leecher = commander with { BaseStats = commander.BaseStats with { Leech = 0.5 } };
        var executioner = new ItemDefinition(new ItemDefId("item_net_execute"), "Net Execute", "", Passives: new ItemPassives(ExecuteThresholdPercent: 0.35));
        var thornGraft = new TriggerDefinition(thorns, "Net Thorns", "", null, new TriggerAttachment(Thorns: 5));
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(leecher)
            .WithCommanderItem(executioner)
            .WithAugment(thorns, thornGraft)
            .Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        Assert.True(battle.TryAttachAugment(enemy.Id, thorns));

        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 70, DamageType.True, DamageOrigin.Attack);

        Assert.False(enemy.IsAlive);
        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, battle.PlayerCommander.CurrentHp);
    }

    /// <summary>Rolls <paramref name="roll"/> every time and leaves every order as it is.</summary>
    private sealed class FixedRoll(double roll) : IRandomNumberGenerator
    {
        public ulong State => 0UL;

        public int NextInt(int maxExclusive) => 0;

        public int NextInt(int minInclusive, int maxExclusive) => minInclusive;

        public double NextDouble() => roll;

        public void Shuffle<T>(IList<T> items)
        {
        }
    }
}
