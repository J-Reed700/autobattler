using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Promotions;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class TierAscensionTests
{
    private readonly ExpansionFixture _fixture = new();

    [Fact]
    public void PromoteToTier2UnlocksTheBulwarkVeteranBonus()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit bulwark = DeployBulwark(battle);

        Assert.Equal(1, bulwark.Tier);
        Assert.Equal(0, bulwark.ThornsDamage);
        Assert.Empty(bulwark.AttachedAugments);

        bool promoted = battle.TryPromoteUnit(bulwark.Id);
        Assert.True(promoted);

        // Veteran Bulwark bonus: +6 Thorns, Tier == 2, veteran bonus unlocked.
        Assert.Equal(2, bulwark.Tier);
        Assert.Equal(6, bulwark.ThornsDamage);
        Assert.Equal(VeteranBonusKind.Thorns, bulwark.UnlockedTierBonuses.Veteran?.Kind);
    }

    [Fact]
    public void PromoteToTier2AttachesASilentTier2PassiveThatFiresOnPulseStart()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit bulwark = DeployBulwark(battle);

        battle.TryPromoteUnit(bulwark.Id);
        battle.EventBus.Flush();

        // Silent tier2_bulwark_bastion passive attached without emitting AugmentAttachedEvent.
        Assert.Contains(bulwark.AttachedAugments, a => a.Id == Tier2BulwarkId);
        Assert.DoesNotContain(
            _fixture.Events.Events.OfType<AugmentAttachedEvent>(),
            e => e.TargetUnitId == bulwark.Id && e.AugmentId == Tier2BulwarkId);
        Assert.Contains(
            _fixture.Events.Events.OfType<UnitPromotedEvent>(),
            e => e.UnitId == bulwark.Id && e.NewTier == 2);

        // Passive trigger actually fires on PulseStarted -> grants 15 Shield.
        Assert.Equal(0, bulwark.Shield);
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        Assert.Equal(15, bulwark.Shield);
    }

    [Fact]
    public void APromotionIsDeliveredWithTheEventsOfItsCommandAndNotBefore()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit bulwark = DeployBulwark(battle);

        battle.TryPromoteUnit(bulwark.Id);
        Assert.Empty(_fixture.Events.Events.OfType<UnitPromotedEvent>());

        battle.EventBus.Flush();
        Assert.Single(_fixture.Events.Events.OfType<UnitPromotedEvent>(), e => e.UnitId == bulwark.Id);
    }

    [Fact]
    public void PromoteToTier2GivesAVanguardTwelvePercentLeech()
    {
        Unit vanguard = Promoted(201, MovementArchetype.Vanguard);

        Assert.Equal(0.12, vanguard.Stats.Leech, precision: 6);
    }

    [Fact]
    public void PromoteToTier2GivesASkirmisherOneMoreRange()
    {
        Unit skirmisher = Promoted(202, MovementArchetype.Skirmisher, DefaultStats with { Range = 3 });

        Assert.Equal(4, skirmisher.Stats.Range);
    }

    [Fact]
    public void PromoteToTier2GivesAPhaseStalkerAnExecuteThreshold()
    {
        Unit stalker = Promoted(203, MovementArchetype.PhaseStalker);

        Assert.Equal(0.15, stalker.ExecuteThresholdPercent, precision: 6);
    }

    [Fact]
    public void PromoteToTier2RaisesASwarmsHaste()
    {
        Unit swarm = Promoted(204, MovementArchetype.Swarm, DefaultStats with { Offense = DefaultStats.Offense with { Haste = 1.0 } });

        Assert.Equal(1.25, swarm.Stats.Offense.Haste, precision: 3); // 1.0 * 1.10 + 0.15 = 1.25
    }

    [Fact]
    public void PromoteToTier2RaisesAnAnchorsMaxHp()
    {
        Unit anchor = Promoted(205, MovementArchetype.Anchor, DefaultStats with { MaxHp = 100 });

        Assert.Equal(170, anchor.Stats.MaxHp); // 100 * 1.45 + 25 = 170
    }

    [Fact]
    public void PromoteToTier2HealsAnAnchorByItsWholeMaxHpGain()
    {
        Unit anchor = Promoted(206, MovementArchetype.Anchor, DefaultStats with { MaxHp = 100 });

        Assert.Equal(170, anchor.CurrentHp); // 100 + 45 (flat promotion) + 25 (Veteran Anchor)
    }

    [Fact]
    public void PromoteToTier3SetsApexAbilityMultiplierAndScalesActiveAbilityDamage()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit caster = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(60), DeployedCardLoadouts.Plain)!;
        Unit enemy = battle.GetUnit(battle.Grid.GetOccupant(HexCoord.FromOffset(6, 3))!.Value)!;

        Assert.Equal(1.0, caster.ApexAbilityMultiplier, precision: 6);

        Assert.True(battle.TryPromoteUnit(caster.Id)); // Tier 2
        Assert.Equal(2, caster.Tier);
        Assert.Equal(1.0, caster.ApexAbilityMultiplier, precision: 6);

        Assert.True(battle.TryPromoteUnit(caster.Id)); // Tier 3
        Assert.Equal(3, caster.Tier);
        Assert.Equal(1.35, caster.ApexAbilityMultiplier, precision: 6);
        Assert.Contains(caster.AttachedAugments, a => a.Id == Tier3ApexSurgeId);

        // Execute an active ability effect (Amount 20, FluxScaling 0.0) -> scaled by 1.35 => 27 Flux damage.
        var executor = new EffectExecutor();
        var step = TestSteps.DamageTarget(20);
        var ctx = new EffectContext(
            Battle: battle,
            SourceUnit: caster,
            SourceFaction: Faction.Player,
            PrimaryTarget: enemy,
            TargetHex: HexCoord.FromOffset(6, 3),
            SourceHex: null,
            XValue: 0);

        int hpBefore = enemy.CurrentHp;
        executor.Execute([step], ctx);

        Assert.Equal(hpBefore - 27, enemy.CurrentHp);
    }

    [Fact]
    public void AttachingArmamentImmediatelyRaisesUnitStatsThornsAndShield()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit target = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(70), DeployedCardLoadouts.Plain)!;

        int baseAtk = target.Stats.Offense.Attack;
        int baseArmor = target.Stats.Armor;
        int baseMaxHp = target.Stats.MaxHp;
        int baseCurrentHp = target.CurrentHp;
        int baseThorns = target.ThornsDamage;
        int baseShield = target.Shield;

        bool attached = battle.TryAttachAugment(target.Id, ArmamentGildedPlateId);
        battle.EventBus.Flush();

        Assert.True(attached);
        Assert.Equal(baseAtk + 6, target.Stats.Offense.Attack);
        Assert.Equal(baseArmor + 4, target.Stats.Armor);
        Assert.Equal(baseMaxHp + 35, target.Stats.MaxHp);
        Assert.Equal(baseCurrentHp + 35, target.CurrentHp);
        Assert.Equal(baseThorns + 5, target.ThornsDamage);
        Assert.Equal(baseShield + 20, target.Shield);
        Assert.Contains(
            _fixture.Events.Events.OfType<AugmentAttachedEvent>(),
            e => e.TargetUnitId == target.Id && e.AugmentId == ArmamentGildedPlateId);
    }

    private static Unit DeployBulwark(BattleAggregate battle) =>
        battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(50), DeployedCardLoadouts.Plain)!;

    private static Unit Promoted(int id, MovementArchetype archetype, UnitStats? stats = null)
    {
        var unit = new Unit(new UnitId(id), ArchetypeDef(archetype, stats), Faction.Player);
        unit.Promote();
        return unit;
    }
}
