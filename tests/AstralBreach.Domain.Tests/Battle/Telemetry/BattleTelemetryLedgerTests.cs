using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Telemetry;

public sealed class BattleTelemetryLedgerTests
{
    private static readonly DeployedCardLoadout BaseLoadout = new(UpgradeLevel: 0, PromotionTiers.Base, Enchantment: null, EquippedItems: []);

    [Fact]
    public void SplitsEffectiveOverkillCritDamageCategoriesAndHeadlineFactionTotals()
    {
        UnitDefinition strikerDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_striker"), "Striker").WithAttack(20).WithCrit(1.0, 1.5).Build();
        UnitDefinition armoredEnemy = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_armored"), "Armored").WithMaxHp(80).WithArmor(5).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(strikerDef).WithUnit(armoredEnemy)
            .WithSpawns(new EnemySpawnSpec(armoredEnemy.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit striker = battle.TryDeployUnitFromCard(strikerDef.Id, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(1), BaseLoadout)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        // Hit 1 (crit 1.5x): 20 -> 30 (critBonus +10) vs 5 Armor => 25 Attack.
        battle.DealDamage(striker.Id, enemy.Id, 20, DamageType.Kinetic, DamageOrigin.Attack);
        // Hit 2: OverloadArc -> 15 StatusDamage; Hit 3: Reflected -> 12 AbilityDamage.
        battle.DealDamage(striker.Id, enemy.Id, 15, DamageType.Flux, DamageOrigin.OverloadArc);
        battle.DealDamage(striker.Id, enemy.Id, 12, DamageType.Flux, DamageOrigin.Reflected);
        // Enemy hits striker for 30 True (must NOT leak into PlayerTotals.EffectiveDamage).
        battle.DealDamage(enemy.Id, striker.Id, 30, DamageType.True, DamageOrigin.Attack);
        // Hit 4 (Ability): 63 vs 5 Armor => 58 final vs 28 HP => 28 effective, 30 overkill, kill.
        battle.DealDamage(striker.Id, enemy.Id, 63, DamageType.Kinetic, DamageOrigin.Ability);

        BattleTelemetrySummary first = battle.BuildTelemetrySummary();
        BattleTelemetrySummary second = battle.BuildTelemetrySummary();
        Assert.Empty(first.Pulses);
        Assert.Equal(first.PlayerTotals, second.PlayerTotals);
        Assert.Equal(80, first.PlayerTotals.EffectiveDamage);

        UnitTelemetrySummary strikerRow = first.Units.Single(u => u.Identity.Id == striker.Id);
        Assert.Equal((80, 30, 25, 40, 15, 10, 1), (strikerRow.Damage.EffectiveDamage, strikerRow.Damage.OverkillDamage, strikerRow.Damage.AttackDamage, strikerRow.Damage.AbilityDamage, strikerRow.Damage.StatusDamage, strikerRow.Damage.CritBonusDamage, strikerRow.Damage.Kills));
        Assert.Equal(UnitAwardKind.Mvp, strikerRow.Award);
    }

    [Fact]
    public void CreditsOverloadBlightOverhealOnlyAndNetCloseBulwarkPeel()
    {
        (BattleAggregate battle, Unit enabler, Unit shielder, Unit bulwark, Unit enemy) = BuildCausalArena(enemyCol: 2, enemyRow: 2);

        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Overload, 2);
        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Blight, 2);
        battle.GrantShield(shielder.Id, bulwark.Id, 40);

        // Enemy builds Commander threat within VipThreatRadius (Commander at 1,2; enemy at 2,2) then hits Bulwark for 50.
        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 10, DamageType.Kinetic, DamageOrigin.Attack);
        battle.DealDamage(enemy.Id, bulwark.Id, 50, DamageType.Flux, DamageOrigin.Ability);
        // Commander hits Overloaded enemy for 100 Flux => +20 Overload credited to enabler.
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 100, DamageType.Flux, DamageOrigin.Ability);
        // Enemy heals 40 & shields 40 under Blight (-35% => 14 + 14 = 28 denied credited to enabler).
        battle.HealUnit(enemy.Id, enemy.Id, 40);
        battle.GrantShield(enemy.Id, enemy.Id, 40);
        // Overheal-only heal (0 applied, 25 overheal) on full-HP enabler.
        battle.HealUnit(shielder.Id, enabler.Id, 25);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        UnitTelemetrySummary enablerRow = summary.Units.Single(u => u.Identity.Id == enabler.Id);
        UnitTelemetrySummary shielderRow = summary.Units.Single(u => u.Identity.Id == shielder.Id);
        UnitTelemetrySummary bulwarkRow = summary.Units.Single(u => u.Identity.Id == bulwark.Id);

        Assert.Equal((20, 28), (enablerRow.Causal.OverloadDamageEnabled, enablerRow.Causal.BlightHealingDenied));
        Assert.Equal((40, 40, 0, 25), (shielderRow.Defense.ShieldGranted, shielderRow.Causal.ShieldMitigationEnabled, shielderRow.Defense.EffectiveHealingDone, shielderRow.Defense.OverhealDone));
        // 50 damage through 40 unit-granted shield => 40 credited to shielder, only 10 remaining credited to Bulwark peel.
        Assert.Equal((40, 10, 50), (bulwarkRow.Defense.ShieldAbsorbed, bulwarkRow.Causal.PeelDamageAbsorbed, bulwarkRow.TankedScore));
    }

    [Fact]
    public void BulwarkPeelRequiresCloseAttackerAndHonorsSignificanceFloorExactly()
    {
        (BattleAggregate farBattle, _, _, Unit farBulwark, Unit farEnemy) = BuildCausalArena(enemyCol: 5, enemyRow: 2);
        farBattle.DealDamage(farEnemy.Id, farBattle.PlayerCommanderId, 10, DamageType.Flux, DamageOrigin.Attack);
        farBattle.DealDamage(farEnemy.Id, farBulwark.Id, 40, DamageType.Flux, DamageOrigin.Attack);
        Assert.Equal(0, farBattle.BuildTelemetrySummary().Units.Single(u => u.Identity.Id == farBulwark.Id).Causal.PeelDamageAbsorbed);

        (BattleAggregate closeBattle, _, _, Unit bulwark, Unit closeEnemy) = BuildCausalArena(enemyCol: 2, enemyRow: 2);
        closeBattle.DealDamage(closeEnemy.Id, closeBattle.PlayerCommanderId, 10, DamageType.Flux, DamageOrigin.Attack);
        closeBattle.DealDamage(closeEnemy.Id, bulwark.Id, TelemetryTuning.BulwarkPeelSignificanceFloor - 1, DamageType.Flux, DamageOrigin.Attack);
        Assert.Null(closeBattle.BuildTelemetrySummary().TurningPoint);

        closeBattle.DealDamage(closeEnemy.Id, bulwark.Id, 1, DamageType.Flux, DamageOrigin.Attack);
        TurningPointRecord? tp = closeBattle.BuildTelemetrySummary().TurningPoint;
        Assert.Equal((TurningPointKind.BulwarkPeel, TelemetryTuning.BulwarkPeelSignificanceFloor), (tp?.Kind, tp?.Magnitude));
    }

    [Fact]
    public void CreditsDistinctNullSourceDotStatusesToTheirRespectiveAppliers()
    {
        (BattleAggregate battle, Unit burnApplier, Unit bleedApplier, Unit blightApplier, Unit enemy) = BuildCausalArena(enemyCol: 4, enemyRow: 2);
        battle.ApplyStatus(burnApplier.Id, enemy.Id, StatusType.PlasmaBurn, 4);
        battle.ApplyStatus(bleedApplier.Id, enemy.Id, StatusType.RiftBleed, 3);
        battle.ApplyStatus(blightApplier.Id, enemy.Id, StatusType.Blight, 2);

        battle.DealDamage(null, enemy.Id, 12, DamageType.Flux, DamageOrigin.PlasmaBurn);
        battle.DealDamage(null, enemy.Id, 8, DamageType.True, DamageOrigin.RiftBleed);
        battle.DealDamage(null, enemy.Id, 200, DamageType.Flux, DamageOrigin.BlightBurn);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        UnitTelemetrySummary burnRow = summary.Units.Single(u => u.Identity.Id == burnApplier.Id);
        UnitTelemetrySummary bleedRow = summary.Units.Single(u => u.Identity.Id == bleedApplier.Id);
        UnitTelemetrySummary blightRow = summary.Units.Single(u => u.Identity.Id == blightApplier.Id);

        Assert.Equal((12, 12, 0), (burnRow.Damage.EffectiveDamage, burnRow.Damage.StatusDamage, burnRow.Damage.Kills));
        Assert.Equal((8, 8, 0), (bleedRow.Damage.EffectiveDamage, bleedRow.Damage.StatusDamage, bleedRow.Damage.Kills));
        Assert.Equal((180, 180, 1), (blightRow.Damage.EffectiveDamage, blightRow.Damage.StatusDamage, blightRow.Damage.Kills));
    }

    [Fact]
    public void FriendlyFireGrantsNoDamageKillMitigationOrShieldCreditWhileKeepingShieldLayersInSync()
    {
        (BattleAggregate battle, _, Unit shielder, Unit ally, Unit enemy) = BuildCausalArena(enemyCol: 4, enemyRow: 2);
        battle.GrantShield(shielder.Id, ally.Id, 30);

        // Friendly fire absorbs 20 of the 30 shield — must credit nobody and record 0 ShieldAbsorbed on ally.
        battle.DealDamage(battle.PlayerCommanderId, ally.Id, 20, DamageType.Flux, DamageOrigin.Ability);
        // Hostile hit absorbs the remaining 10 shield — shielder must get ONLY 10 (not 30, proving the 20 layer drained).
        battle.DealDamage(enemy.Id, ally.Id, 15, DamageType.Flux, DamageOrigin.Attack);
        // Friendly fire Sacrifice lethal kill — Commander must get 0 damage and 0 kills.
        battle.DealDamage(battle.PlayerCommanderId, ally.Id, 500, DamageType.True, DamageOrigin.Lethal);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        UnitTelemetrySummary cmdRow = summary.Units.Single(u => u.Identity.Id == battle.PlayerCommanderId);
        UnitTelemetrySummary shielderRow = summary.Units.Single(u => u.Identity.Id == shielder.Id);
        UnitTelemetrySummary allyRow = summary.Units.Single(u => u.Identity.Id == ally.Id);

        Assert.Equal((0, 0), (cmdRow.Damage.EffectiveDamage, cmdRow.Damage.Kills));
        Assert.Equal(10, shielderRow.Causal.ShieldMitigationEnabled);
        Assert.Equal(10, allyRow.Defense.ShieldAbsorbed);
    }

    [Fact]
    public void CleanseStopsDenialAndNullSourceReapplyClearsPreviousApplier()
    {
        (BattleAggregate battle, Unit enabler, _, _, Unit enemy) = BuildCausalArena(enemyCol: 4, enemyRow: 2);
        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Blight, 2);
        battle.CleanseUnitStatuses(enemy.Id);
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 30, DamageType.True, DamageOrigin.Attack);
        battle.HealUnit(enemy.Id, enemy.Id, 20);

        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Overload, 2);
        battle.ApplyStatus(null, enemy.Id, StatusType.Overload, 1);
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 50, DamageType.Flux, DamageOrigin.Ability);

        UnitTelemetrySummary enablerRow = battle.BuildTelemetrySummary().Units.Single(u => u.Identity.Id == enabler.Id);
        Assert.Equal((0, 0), (enablerRow.Causal.BlightHealingDenied, enablerRow.Causal.OverloadDamageEnabled));
    }

    [Fact]
    public void TracksPulseDamageShieldFreezeAndOverloadBurstThresholdExactly()
    {
        (BattleAggregate battle, Unit enabler, Unit shielder, Unit bulwark, Unit enemy) = BuildCausalArena(enemyCol: 4, enemyRow: 2);
        battle.BeginClashPulse(pulseDurationTicks: 100);

        // Shield absorption (+20) and Stasis freeze (+FreezeSwingValue) both feed pulse.PlayerCausalImpact.
        battle.GrantShield(shielder.Id, bulwark.Id, 20);
        battle.DealDamage(enemy.Id, bulwark.Id, 20, DamageType.Flux, DamageOrigin.Attack);
        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Stasis, StatusContainer.StasisFreezeThreshold);

        // Overload bonus = 14 (Floor - 1) must NOT beat FreezeSwing or trigger OverloadBurst; 15 (exact Floor) MUST.
        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Overload, 1);
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 70, DamageType.Flux, DamageOrigin.Ability);
        Assert.Equal(TurningPointKind.FreezeSwing, battle.BuildTelemetrySummary().TurningPoint?.Kind);

        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Overload, 1);
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 75, DamageType.Flux, DamageOrigin.Ability);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        PulseTelemetryBucket pulse = Assert.Single(summary.Pulses);
        int expectedCausal = 20 + TelemetryTuning.FreezeSwingValue + 14 + 15;
        Assert.Equal((1, 84 + 90, 20, expectedCausal), (pulse.PulseNumber, pulse.PlayerEffectiveDamage, pulse.EnemyEffectiveDamage, pulse.PlayerCausalImpact));
        Assert.Equal((TurningPointKind.OverloadBurst, TelemetryTuning.OverloadBurstSignificanceFloor), (summary.TurningPoint?.Kind, summary.TurningPoint?.Magnitude));
    }

    [Fact]
    public void AssignsAllFourAwardsIncludingIronWallPeelAndBossKillPriority()
    {
        UnitDefinition bossDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_boss"), "Overlord").OfClass(UnitClass.Boss).WithMaxHp(20).WithArmor(0).Build();
        UnitDefinition gruntDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_grunt"), "Grunt").WithMaxHp(150).WithArmor(0).Build();
        UnitDefinition bulwarkDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_bw"), "Bulwark").Moving(MovementArchetype.Bulwark).WithMaxHp(200).WithArmor(0).Build();
        UnitDefinition guardDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_guard"), "Guard").WithMaxHp(200).WithArmor(30).Build();
        UnitDefinition enablerDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_en"), "Enabler").Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(bossDef).WithUnit(gruntDef).WithUnit(bulwarkDef).WithUnit(guardDef).WithUnit(enablerDef)
            .WithSpawns(
                new EnemySpawnSpec(gruntDef.Id, Col: 2, Row: 2, StartingTier: PromotionTiers.Base),
                new EnemySpawnSpec(bossDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit bulwark = battle.TryDeployUnitFromCard(bulwarkDef.Id, Faction.Player, HexCoord.FromOffset(2, 1), new CardInstanceId(1), BaseLoadout)!;
        Unit guard = battle.TryDeployUnitFromCard(guardDef.Id, Faction.Player, HexCoord.FromOffset(0, 1), new CardInstanceId(2), BaseLoadout)!;
        Unit enabler = battle.TryDeployUnitFromCard(enablerDef.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(3), BaseLoadout)!;
        Unit grunt = battle.GetAliveUnits(Faction.Enemy).Single(u => u.Definition.Id == gruntDef.Id);
        Unit boss = battle.GetAliveUnits(Faction.Enemy).Single(u => u.Definition.Id == bossDef.Id);

        // Guard mitigates 30 Armor (TankedScore 30); Bulwark mitigates 0 Armor but peels 40 (TankedScore 40 > 30 => IronWall!).
        battle.DealDamage(grunt.Id, guard.Id, 30, DamageType.Kinetic, DamageOrigin.Attack);
        battle.DealDamage(grunt.Id, battle.PlayerCommanderId, 10, DamageType.Flux, DamageOrigin.Attack);
        battle.DealDamage(grunt.Id, bulwark.Id, 40, DamageType.Flux, DamageOrigin.Attack);
        battle.ApplyStatus(enabler.Id, grunt.Id, StatusType.Stasis, StatusContainer.StasisFreezeThreshold);

        // Commander kills grunt for 150 (score 80+150=230), then enabler finishes boss for 20 (score 300+20=320 > 230!).
        battle.DealDamage(battle.PlayerCommanderId, grunt.Id, 150, DamageType.True, DamageOrigin.Ability);
        battle.DealDamage(enabler.Id, boss.Id, 20, DamageType.True, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        Assert.Equal(UnitAwardKind.Mvp, summary.Units.Single(u => u.Identity.Id == battle.PlayerCommanderId).Award);
        Assert.Equal(UnitAwardKind.TopEnabler, summary.Units.Single(u => u.Identity.Id == bulwark.Id).Award);
        Assert.Equal(UnitAwardKind.IronWall, summary.Units.Single(u => u.Identity.Id == guard.Id).Award);
        Assert.Equal(UnitAwardKind.ClutchFinisher, summary.Units.Single(u => u.Identity.Id == enabler.Id).Award);
        Assert.Equal((TurningPointKind.KillingBlow, "Overlord"), (summary.TurningPoint?.Kind, summary.TurningPoint?.TargetName));
    }

    [Fact]
    public void IronWallUsesTankedScoreIncludingPeelOverHigherPureArmorMitigation()
    {
        UnitDefinition guardDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_iw_guard"), "Guard").WithMaxHp(200).WithArmor(35).Build();
        UnitDefinition bulwarkDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_iw_bw"), "Bulwark").Moving(MovementArchetype.Bulwark).WithMaxHp(200).WithArmor(15).Build();
        UnitDefinition enablerDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_iw_en"), "Enabler").Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_iw_foe"), "Foe").WithMaxHp(500).WithArmor(0).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(guardDef).WithUnit(bulwarkDef).WithUnit(enablerDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 2, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit guard = battle.TryDeployUnitFromCard(guardDef.Id, Faction.Player, HexCoord.FromOffset(0, 1), new CardInstanceId(1), BaseLoadout)!;
        Unit bulwark = battle.TryDeployUnitFromCard(bulwarkDef.Id, Faction.Player, HexCoord.FromOffset(2, 1), new CardInstanceId(2), BaseLoadout)!;
        Unit enabler = battle.TryDeployUnitFromCard(enablerDef.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(3), BaseLoadout)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        // Commander takes MVP (300 Flux -> +60 Overload), enabler takes TopEnabler (+60 > bulwark's 25 peel).
        battle.ApplyStatus(enabler.Id, enemy.Id, StatusType.Overload, 2);
        battle.DealDamage(battle.PlayerCommanderId, enemy.Id, 300, DamageType.Flux, DamageOrigin.Ability);
        // Guard mitigates 35 Armor (TankedScore 35); Bulwark mitigates 15 Armor + 25 peel (TankedScore 40 > 35).
        battle.DealDamage(enemy.Id, guard.Id, 35, DamageType.Kinetic, DamageOrigin.Attack);
        battle.DealDamage(enemy.Id, battle.PlayerCommanderId, 10, DamageType.Flux, DamageOrigin.Attack);
        battle.DealDamage(enemy.Id, bulwark.Id, 40, DamageType.Kinetic, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        Assert.Equal(UnitAwardKind.Mvp, summary.Units.Single(u => u.Identity.Id == battle.PlayerCommanderId).Award);
        Assert.Equal(UnitAwardKind.TopEnabler, summary.Units.Single(u => u.Identity.Id == enabler.Id).Award);
        Assert.Equal(UnitAwardKind.IronWall, summary.Units.Single(u => u.Identity.Id == bulwark.Id).Award);
    }

    private static (BattleAggregate Battle, Unit Enabler, Unit Shielder, Unit Bulwark, Unit Enemy) BuildCausalArena(int enemyCol, int enemyRow)
    {
        UnitDefinition enablerDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_enabler"), "Enabler").Build();
        UnitDefinition shielderDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_shielder"), "Shielder").Build();
        UnitDefinition bulwarkDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_bulwark"), "Bulwark").Moving(MovementArchetype.Bulwark).WithMaxHp(200).WithArmor(0).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_enemy"), "Enemy").WithMaxHp(200).WithArmor(0).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(enablerDef).WithUnit(shielderDef).WithUnit(bulwarkDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: enemyCol, Row: enemyRow, StartingTier: PromotionTiers.Base))
            .Build();
        Unit enabler = battle.TryDeployUnitFromCard(enablerDef.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1), BaseLoadout)!;
        Unit shielder = battle.TryDeployUnitFromCard(shielderDef.Id, Faction.Player, HexCoord.FromOffset(0, 1), new CardInstanceId(2), BaseLoadout)!;
        Unit bulwark = battle.TryDeployUnitFromCard(bulwarkDef.Id, Faction.Player, HexCoord.FromOffset(2, 1), new CardInstanceId(3), BaseLoadout)!;
        return (battle, enabler, shielder, bulwark, battle.GetAliveUnits(Faction.Enemy).Single());
    }
}
