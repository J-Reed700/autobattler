using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Traits;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Telemetry;

public sealed class AmbientAndSelfShieldTelemetryTests
{
    private static readonly DeployedCardLoadout BaseLoadout = new(UpgradeLevel: 0, PromotionTiers.Base, Enchantment: null, EquippedItems: []);

    [Fact]
    public void SelfShieldsAndRelicShieldsEarnZeroCausalCreditAndZeroShieldGranted()
    {
        UnitDefinition allyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_amb_self"), "SelfShielder").WithMaxHp(100).WithArmor(0).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_amb_foe"), "Foe").WithMaxHp(100).WithArmor(0).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithRelic(new RelicPassiveModifiers { Battle = new RelicBattleModifiers(StartingCommanderShield: 40) })
            .WithUnit(allyDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit ally = battle.TryDeployUnitFromCard(allyDef.Id, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(1), BaseLoadout)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        battle.GrantShield(ally.Id, ally.Id, 30);
        battle.DealDamage(enemy.Id, ally.Id, 30, DamageType.Flux, DamageOrigin.Attack);
        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 40, DamageType.Flux, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        UnitTelemetrySummary allyRow = summary.Units.Single(u => u.Identity.Id == ally.Id);
        UnitTelemetrySummary cmdRow = summary.Units.Single(u => u.Identity.Id == battle.PlayerCommanderId);

        Assert.Equal((30, 0, 0), (allyRow.Defense.ShieldAbsorbed, allyRow.Defense.ShieldGranted, allyRow.Causal.ShieldMitigationEnabled));
        Assert.Equal((40, 0, 0), (cmdRow.Defense.ShieldAbsorbed, cmdRow.Defense.ShieldGranted, cmdRow.Causal.ShieldMitigationEnabled));
    }

    [Fact]
    public void PulseOpeningSynergyShieldsCreditNoCommanderAndStillCreditBlightDenial()
    {
        UnitDefinition[] allies = UniqueTraitUnits("unit_amb_aegis", UnitTrait.Aegis, TraitSynergyService.Tier2Threshold);
        UnitDefinition[] enemies = UniqueTraitUnits("unit_amb_eaegis", UnitTrait.Aegis, TraitSynergyService.Tier2Threshold);

        BattleBuilder builder = new BattleBuilder();
        foreach (UnitDefinition def in allies.Concat(enemies))
        {
            builder.WithUnit(def);
        }

        BattleAggregate battle = builder
            .WithSpawns(enemies.Select((def, i) => new EnemySpawnSpec(def.Id, Col: 4, Row: i, StartingTier: PromotionTiers.Base)).ToArray())
            .Build();
        Unit ally1 = DeploySquad(battle, allies);
        Unit enemy1 = battle.GetAliveUnits(Faction.Enemy)[0];

        // Apply Blight to enemy1 before pulse opens so PulseOpening's ambient enemy shield triggers Blight denial.
        battle.ApplyStatus(ally1.Id, enemy1.Id, StatusType.Blight, 2);
        battle.BeginClashPulse(pulseDurationTicks: 100);
        Assert.True(ally1.Shield > 0);

        battle.DealDamage(enemy1.Id, ally1.Id, ally1.Shield, DamageType.Flux, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        UnitTelemetrySummary cmdRow = summary.Units.Single(u => u.Identity.Id == battle.PlayerCommanderId);
        UnitTelemetrySummary allyRow = summary.Units.Single(u => u.Identity.Id == ally1.Id);
        Assert.Equal((0, 0), (cmdRow.Defense.ShieldGranted, cmdRow.Causal.ShieldMitigationEnabled));
        Assert.True(allyRow.Causal.BlightHealingDenied > 0);
    }

    [Fact]
    public void PolarityTideEclipseShieldOnAlliesCreditsNoCommander()
    {
        UnitDefinition[] allies = UniqueTraitUnits("unit_amb_eclipse", UnitTrait.Eclipse, TraitSynergyService.Tier2Threshold);
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_amb_foe2"), "Foe").WithMaxHp(100).WithArmor(0).Build();

        BattleBuilder builder = new BattleBuilder().WithUnit(enemyDef);
        foreach (UnitDefinition def in allies)
        {
            builder.WithUnit(def);
        }

        BattleAggregate battle = builder
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit ally1 = DeploySquad(battle, allies);
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        // Shift Solar -> Umbral to grant Eclipse synergy shield across allies.
        battle.ShiftPolarity(bonusConduit: 0);
        Assert.True(ally1.Shield > 0);
        battle.DealDamage(enemy.Id, ally1.Id, ally1.Shield, DamageType.Flux, DamageOrigin.Attack);

        UnitTelemetrySummary cmdRow = battle.BuildTelemetrySummary().Units.Single(u => u.Identity.Id == battle.PlayerCommanderId);
        Assert.Equal((0, 0), (cmdRow.Defense.ShieldGranted, cmdRow.Causal.ShieldMitigationEnabled));
    }

    [Fact]
    public void ForgeConstructBuildAndReforgeShieldsCreditNoCommander()
    {
        UnitDefinition constructDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_amb_construct"), "Construct").WithTraits(UnitTrait.Forge).WithMaxHp(100).WithArmor(0).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_amb_foe3"), "Foe").WithMaxHp(100).WithArmor(0).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(constructDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        // Initial Forge build shield (ForgeConstructs.cs:68).
        battle.ForgeConstruct(constructDef.Id, attackBonus: 0, hpBonus: 0, shieldBonus: 25);
        Unit construct = battle.GetAliveUnits(Faction.Player).Single(u => u.Definition.Id == constructDef.Id);
        Assert.True(construct.Shield >= 25);
        battle.DealDamage(enemy.Id, construct.Id, construct.Shield, DamageType.Flux, DamageOrigin.Attack);

        // Repeat Forge reforge shield (ForgeConstructs.cs:43).
        battle.ForgeConstruct(constructDef.Id, attackBonus: 0, hpBonus: 0, shieldBonus: 25);
        Assert.True(construct.Shield >= 25);
        battle.DealDamage(enemy.Id, construct.Id, construct.Shield, DamageType.Flux, DamageOrigin.Attack);

        UnitTelemetrySummary cmdRow = battle.BuildTelemetrySummary().Units.Single(u => u.Identity.Id == battle.PlayerCommanderId);
        Assert.Equal((0, 0), (cmdRow.Defense.ShieldGranted, cmdRow.Causal.ShieldMitigationEnabled));
    }

    [Fact]
    public void EnemyStartingShieldIsTrackedAndCreditsNobodyWhenAbsorbed()
    {
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_amb_reinf"), "Reinforced").WithMaxHp(100).WithArmor(0).Build();
        BattleAggregate battle = new BattleBuilder()
            .AtSector(actNumber: 1, floorIndex: 0, breachDepth: 0, SectorModifier.ReinforcedPerimeter)
            .WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();
        int startingShield = enemy.Shield;
        Assert.True(startingShield > 0);

        // Must succeed (proving UnitSettling recorded the starting shield) and credit no unit.
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, startingShield, DamageType.Flux, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        Assert.Equal(startingShield, summary.Units.Single(u => u.Identity.Id == enemy.Id).Defense.ShieldAbsorbed);
        Assert.All(summary.Units, u => Assert.Equal(0, u.Causal.ShieldMitigationEnabled));
    }

    private static UnitDefinition[] UniqueTraitUnits(string prefix, UnitTrait trait, int count) =>
        Enumerable.Range(1, count)
            .Select(i => new UnitDefinitionBuilder().Named(new UnitDefId($"{prefix}_{i}"), $"{prefix}_{i}").WithTraits(trait).WithMaxHp(100).WithArmor(0).Build())
            .ToArray();

    private static Unit DeploySquad(BattleAggregate battle, UnitDefinition[] defs)
    {
        Unit first = battle.TryDeployUnitFromCard(defs[0].Id, Faction.Player, HexCoord.FromOffset(2, 0), new CardInstanceId(1), BaseLoadout)!;
        for (int i = 1; i < defs.Length; i++)
        {
            battle.TryDeployUnitFromCard(defs[i].Id, Faction.Player, HexCoord.FromOffset(2, i), new CardInstanceId(i + 1), BaseLoadout);
        }

        return first;
    }
}
