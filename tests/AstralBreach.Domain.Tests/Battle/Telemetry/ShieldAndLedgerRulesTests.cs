using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Telemetry;

public sealed class ShieldAndLedgerRulesTests
{
    [Fact]
    public void ShieldGrantLedgerConsumesInStrictFifoOrderAndThrowsOnMissingOrShortfall()
    {
        var ledger = new ShieldGrantLedger();
        var target = new UnitId(10);
        var grantorA = new UnitId(1);
        var grantorB = new UnitId(2);
        var credits = new List<(UnitId Grantor, int Amount)>();

        Assert.Throws<InvalidOperationException>(() => ledger.ConsumeAbsorbed(target, 5, (_, _) => { }));

        ledger.RecordGrant(target, grantorA, 20);
        ledger.RecordGrant(target, grantor: null, 15);
        ledger.RecordGrant(target, grantorB, 30);

        int firstCredited = ledger.ConsumeAbsorbed(target, 25, (g, a) => credits.Add((g, a)));
        int secondCredited = ledger.ConsumeAbsorbed(target, 20, (g, a) => credits.Add((g, a)));

        Assert.Equal(20, firstCredited);
        Assert.Equal(10, secondCredited);
        Assert.Equal([(grantorA, 20), (grantorB, 10)], credits);
        Assert.Throws<InvalidOperationException>(() => ledger.ConsumeAbsorbed(target, 25, (_, _) => { }));
    }

    [Fact]
    public void ShieldStripAndDeathClearTrackedShieldGrants()
    {
        UnitDefinition strikerDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_sh_striker"), "Striker").WithArmor(0).Build();
        UnitDefinition allyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_sh_ally"), "Ally").WithMaxHp(100).WithArmor(0).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_sh_enemy"), "Enemy").WithMaxHp(200).WithArmor(0).Build();
        var loadout = new DeployedCardLoadout(0, PromotionTiers.Base, null, []);

        var battle = new BattleBuilder()
            .WithUnit(strikerDef).WithUnit(allyDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit grantorA = battle.TryDeployUnitFromCard(strikerDef.Id, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1), loadout)!;
        Unit grantorB = battle.TryDeployUnitFromCard(strikerDef.Id, Faction.Player, HexCoord.FromOffset(0, 1), new CardInstanceId(2), loadout)!;
        Unit ally = battle.TryDeployUnitFromCard(allyDef.Id, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(3), loadout)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        battle.GrantShield(grantorA.Id, ally.Id, 30);
        battle.StripAllShield(ally.Id);
        battle.GrantShield(grantorB.Id, ally.Id, 30);
        battle.DealDamage(enemy.Id, ally.Id, 30, DamageType.Flux, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        Assert.Equal(0, summary.Units.Single(u => u.Identity.Id == grantorA.Id).Causal.ShieldMitigationEnabled);
        Assert.Equal(30, summary.Units.Single(u => u.Identity.Id == grantorB.Id).Causal.ShieldMitigationEnabled);

        // Death inside BattleTelemetryLedger.RecordKill clears the unit's shield pool so further absorption throws.
        var ledger = new BattleTelemetryLedger(new BattleTimeline(), new ThreatTable(), _ => null, _ => []);
        Unit deadAlly = MakeUnit(10, "DeadAlly", Faction.Player);
        Unit deadGrantor = MakeUnit(11, "Grantor", Faction.Player);
        Unit killer = MakeUnit(12, "Killer", Faction.Enemy);
        ledger.RegisterUnit(deadAlly);
        ledger.RegisterUnit(deadGrantor);
        ledger.RegisterUnit(killer);
        ledger.RecordShieldGrant(deadGrantor, deadAlly, new SupportResolution(50, 0, 0));
        ledger.RecordDamage(killer, deadAlly, new DamageResult(10, 10, 0, 10, WasCritical: false, BrokeShield: false, KilledTarget: true), new DamageBreakdown(0, 0, 0), DamageOrigin.Attack, 0);
        Assert.Throws<InvalidOperationException>(() =>
            ledger.RecordDamage(killer, deadAlly, new DamageResult(10, 10, ShieldAbsorbed: 10, HpDamage: 0, WasCritical: false, BrokeShield: false, KilledTarget: false), new DamageBreakdown(0, 0, 0), DamageOrigin.Attack, 0));
    }

    [Fact]
    public void TurningPointTiesPreserveTheEarlierEvent()
    {
        var ledger = new BattleTelemetryLedger(new BattleTimeline(), new ThreatTable(), _ => null, _ => []);
        Unit first = MakeUnit(1, "First", Faction.Player);
        Unit second = MakeUnit(2, "Second", Faction.Player);
        Unit enemy = MakeUnit(3, "Foe", Faction.Enemy);
        ledger.RegisterUnit(first);
        ledger.RegisterUnit(second);
        ledger.RegisterUnit(enemy);

        ledger.RecordStatusApplied(first, enemy, StatusType.Stasis, triggeredFreeze: true);
        ledger.RecordStatusApplied(second, enemy, StatusType.Stasis, triggeredFreeze: true);

        TurningPointRecord? tp = ledger.BuildSummary().TurningPoint;
        Assert.Equal("First", tp?.ActorName);
    }

    [Fact]
    public void UnregisteredDuplicateUnitsAndMissingStatusAppliersThrowLoudly()
    {
        var ledger = new BattleTelemetryLedger(new BattleTimeline(), new ThreatTable(), _ => null, _ => []);
        Unit registered = MakeUnit(1, "Registered", Faction.Player);
        Unit ghost = MakeUnit(99, "Ghost", Faction.Enemy);
        ledger.RegisterUnit(registered);

        Assert.Throws<InvalidOperationException>(() => ledger.RegisterUnit(registered));
        Assert.Throws<InvalidOperationException>(() =>
            ledger.RecordDamage(registered, ghost, new DamageResult(10, 10, 0, 10, false, false, false), new DamageBreakdown(0, 0, 0), DamageOrigin.Attack, 0));
        Assert.Throws<InvalidOperationException>(() => ledger.RecordHeal(ghost, registered, new SupportResolution(5, 0, 0)));
        Assert.Throws<InvalidOperationException>(() => ledger.RecordShieldStripped(ghost));
        Assert.Throws<InvalidOperationException>(() => ledger.RecordBossPhaseBreak(ghost, 2));

        // Status stacks added without RecordStatusApplied must throw on applier lookup rather than silently returning null.
        registered.AddStatusStacks(StatusType.Blight, 2);
        Assert.Throws<InvalidOperationException>(() => ledger.RecordHeal(registered, registered, new SupportResolution(0, 0, BlightDenied: 5)));
    }

    [Fact]
    public void AwardTieBreakFavorsLowerUnitIdAndImpactScoreRespondsToEveryTerm()
    {
        UnitDefinition twinDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_twin"), "Twin").WithArmor(0).Build();
        UnitDefinition enemyDef = new UnitDefinitionBuilder().Named(new UnitDefId("unit_tel_dummy"), "Dummy").WithMaxHp(500).WithArmor(0).Build();

        BattleAggregate battle = new BattleBuilder()
            .WithUnit(twinDef).WithUnit(enemyDef)
            .WithSpawns(new EnemySpawnSpec(enemyDef.Id, Col: 4, Row: 2, StartingTier: PromotionTiers.Base))
            .Build();
        Unit first = battle.TryDeployUnitFromCard(twinDef.Id, Faction.Player, HexCoord.FromOffset(2, 1), new CardInstanceId(1), new DeployedCardLoadout(0, PromotionTiers.Base, null, []))!;
        Unit second = battle.TryDeployUnitFromCard(twinDef.Id, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(2), new DeployedCardLoadout(0, PromotionTiers.Base, null, []))!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy).Single();

        battle.DealDamage(second.Id, enemy.Id, 50, DamageType.True, DamageOrigin.Attack);
        battle.DealDamage(first.Id, enemy.Id, 50, DamageType.True, DamageOrigin.Attack);

        BattleTelemetrySummary summary = battle.BuildTelemetrySummary();
        Assert.Equal(UnitAwardKind.Mvp, summary.Units.Single(u => u.Identity.Id == first.Id).Award);
        Assert.Equal(first.Id, summary.Units[0].Identity.Id);

        var zeroDamage = new UnitDamageTotals(0, 0, 0, 0, 0, 0, 0);
        var zeroCausal = new UnitCausalTotals(0, 0, 0, 0, 0);
        var zeroDefense = new UnitDefenseTotals(0, 0, 0, 0, 0);
        Assert.Equal(0, BattleAwards.ImpactScoreOf(zeroDamage, zeroCausal, zeroDefense));
        Assert.True(BattleAwards.ImpactScoreOf(zeroDamage with { EffectiveDamage = 10 }, zeroCausal, zeroDefense) > 0);
        Assert.True(BattleAwards.ImpactScoreOf(zeroDamage, zeroCausal with { OverloadDamageEnabled = 10 }, zeroDefense) > 0);
        Assert.True(BattleAwards.ImpactScoreOf(zeroDamage, zeroCausal, zeroDefense with { EffectiveHealingDone = 10 }) > 0);
        Assert.True(BattleAwards.ImpactScoreOf(zeroDamage, zeroCausal, zeroDefense with { ArmorMitigated = 10 }) > 0);
        Assert.True(BattleAwards.ImpactScoreOf(zeroDamage, zeroCausal, zeroDefense with { ShieldAbsorbed = 10 }) > 0);
    }

    private static Unit MakeUnit(int id, string name, Faction faction)
    {
        UnitDefinition def = new UnitDefinitionBuilder().Named(new UnitDefId($"u_{id}"), name).Build();
        return new Unit(new UnitId(id), def, faction, sourceCardId: null, startingHp: 100);
    }
}
