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

        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 0, DamageType.Kinetic);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, enemy.CurrentHp);
    }

    [Fact]
    public void AHitOnAFallenUnitDrawsNoThorns()
    {
        BattleAggregate battle = new BattleBuilder().WithCommanderItem(ThornedPlate).Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        battle.DealDamage(null, battle.PlayerCommanderId, 10_000, DamageType.True);

        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 10, DamageType.Kinetic);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp, enemy.CurrentHp);
    }

    [Fact]
    public void ACriticalHitNeverLandsSofterThanAPlainOne()
    {
        UnitDefinition enemy = new UnitDefinitionBuilder().Named(BattleBuilder.EnemyId, "Net Enemy").Build();
        UnitDefinition softCritter = enemy with { BaseStats = enemy.BaseStats with { Offense = enemy.BaseStats.Offense with { CritChance = 1.0, CritMultiplier = 0.5 } } };
        BattleAggregate battle = new BattleBuilder().WithUnit(softCritter).Build();
        Unit attacker = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        DamageResult hit = battle.DealDamage(attacker.Id, battle.PlayerCommanderId, 20, DamageType.True, allowCrit: true);

        Assert.True(hit.WasCritical);
        Assert.Equal(20, hit.HpDamage);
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

        DamageResult hit = battle.DealDamage(attacker.Id, battle.PlayerCommanderId, 20, DamageType.True, allowCrit: true);

        Assert.Equal(isCritical, hit.WasCritical);
    }

    /// <summary>
    /// A player's flux ability that crits takes the Flux synergy and rounds before the crit: 10 flux becomes 12, then
    /// lands for 18. The crit first would make it 15, then 17.
    /// </summary>
    [Fact]
    public void AFluxAbilityThatCritsTakesTheFluxSynergyBeforeTheCrit()
    {
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .Build();
        UnitDefinition fluxCritter = commander with
        {
            Profile = commander.Profile with { Traits = [UnitTrait.Flux] },
            BaseStats = commander.BaseStats with { Offense = commander.BaseStats.Offense with { CritChance = 1.0 } }
        };
        UnitDefinition fluxAlly = new UnitDefinitionBuilder().Named(AllyId, "Net Ally").WithTraits(UnitTrait.Flux).Build();
        BattleAggregate battle = new BattleBuilder().WithUnit(fluxCritter).WithUnit(fluxAlly).Build();
        Assert.NotNull(battle.DeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 2), new CardInstanceId(1)));
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));

        DamageResult hit = battle.DealDamage(
            battle.PlayerCommanderId, enemy.Id, 10, DamageType.Flux, isAbilityDamage: true, allowCrit: true);

        Assert.True(hit.WasCritical);
        Assert.Equal(18, hit.FinalAmount);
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
        var thornGraft = new TriggerDefinition(thorns, "Net Thorns", "", new TriggerReaction("", TriggerPriority.Augment, false, false, []), new TriggerAttachment(Thorns: 5));
        BattleAggregate battle = new BattleBuilder()
            .WithUnit(leecher)
            .WithCommanderItem(executioner)
            .WithAugment(thorns, thornGraft)
            .Build();
        Unit enemy = Assert.Single(battle.GetAliveUnits(Faction.Enemy));
        Assert.True(battle.AttachAugment(enemy.Id, thorns));

        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 70, DamageType.True);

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
