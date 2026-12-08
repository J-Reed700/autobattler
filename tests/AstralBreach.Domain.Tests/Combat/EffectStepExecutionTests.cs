using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;
using static AstralBreach.Domain.Tests.Combat.ExpansionContent;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class EffectStepExecutionTests
{
    private readonly ExpansionFixture _fixture = new();

    [Fact]
    public void DamageTargetPerShieldScalesWithShieldWithoutMixingFlux()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit ally = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(80), DeployedCardLoadouts.Plain)!;
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.GrantShield(ally.Id, ally.Id, 40);

        var executor = new EffectExecutor();
        var step = TestSteps.ShieldBashTarget(10, shieldRatio: 0.75);
        var ctx = new EffectContext(battle, ally, Faction.Player, ally, null, SourceHex: null, XValue: 0);

        int hpBefore = enemy.CurrentHp;
        executor.Execute([step], ctx);

        Assert.Equal(hpBefore - 40, enemy.CurrentHp);
    }

    [Fact]
    public void DamageAllEnemiesPerBlightDoesNotConsumeBlightStacks()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.ApplyStatus(battle.PlayerCommanderId, enemy.Id, StatusType.Blight, 4);

        var executor = new EffectExecutor();
        var step = TestSteps.DamageAllEnemiesPerBlightStack(5, bonusPerStack: 3);
        var ctx = new EffectContext(battle, battle.PlayerCommander, Faction.Player, null, null, SourceHex: null, XValue: 0);

        int hpBefore = enemy.CurrentHp;
        executor.Execute([step], ctx);

        Assert.Equal(hpBefore - 17, enemy.CurrentHp);
        Assert.Equal(4, enemy.Statuses.GetStacks(StatusType.Blight));
    }

    [Fact]
    public void HasteManaAndShieldAllAlliesRaisesEveryAlly()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit ally = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(81), DeployedCardLoadouts.Plain)!;
        double hasteBefore = ally.Stats.Offense.Haste;

        Execute(battle, TestSteps.HasteManaAndShieldAllAllies(haste: 0.2, mana: 25, shield: 10));

        Assert.Equal(Math.Round(hasteBefore + 0.20, 3), ally.Stats.Offense.Haste);
        Assert.Equal(25.0, ally.Mana);
        Assert.Equal(10, ally.Shield);
    }

    [Fact]
    public void ConduitSurgeDamagesByConduitAndFlipsPolarity()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        battle.AddConduit(3);
        BattlePolarity beforePol = battle.Polarity;
        int enemyHpBefore = enemy.CurrentHp;

        Execute(battle, TestSteps.ConduitSurge(10, bonusPerConduit: 2));

        Assert.Equal(enemyHpBefore - 16, enemy.CurrentHp);
        Assert.NotEqual(beforePol, battle.Polarity);
    }

    [Fact]
    public void ShieldAllAlliesPerForgeScalesWithTheForgeCount()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit ally = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(82), DeployedCardLoadouts.Plain)!;
        battle.ForgeConstruct(ForgeColossusDefId, 3, 10, 10);
        battle.ForgeConstruct(ForgeColossusDefId, 3, 10, 10);
        int allyShieldBefore = ally.Shield;

        Execute(battle, TestSteps.ShieldAllAlliesPerForge(4, bonusPerForge: 3));

        Assert.Equal(allyShieldBefore + 7, ally.Shield);
    }

    [Fact]
    public void PullEnemiesToCenterDoesNotMoveThemFartherFromTheCenter()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(82), DeployedCardLoadouts.Plain);
        Unit enemy = battle.GetAliveUnits(Faction.Enemy)[0];
        HexCoord farHex = battle.Grid.GetUnitPosition(enemy.Id)!.Value;
        HexCoord center = HexCoord.FromOffset(2, 2);

        Execute(battle, TestSteps.PullEnemiesToCenter(8, distance: 1), targetHex: center);

        HexCoord afterHex = battle.Grid.GetUnitPosition(enemy.Id)!.Value;
        Assert.True(afterHex.DistanceTo(center) <= farHex.DistanceTo(center));
    }

    [Fact]
    public void BuffAndShieldTargetAllyAppliesTheStatModifier()
    {
        BattleAggregate battle = _fixture.CreateBattle([]);
        Unit ally = battle.TryDeployUnitFromCard(AllyBulwarkDefId, Faction.Player, HexCoord.FromOffset(2, 2), new CardInstanceId(83), DeployedCardLoadouts.Plain)!;
        int atkBefore = ally.Stats.Offense.Attack;
        double leechBefore = ally.Stats.Leech;

        Execute(
            battle,
            TestSteps.BuffAndShieldTargetAlly(new StatModifier { Attack = 5, Flux = 4, Haste = 0.1, Leech = 0.15 }, shield: 8),
            primaryTarget: ally);

        Assert.Equal(atkBefore + 5, ally.Stats.Offense.Attack);
        Assert.Equal(Math.Round(leechBefore + 0.15, 3), Math.Round(ally.Stats.Leech, 3));
    }

    private static void Execute(BattleAggregate battle, EffectStep step, Unit? primaryTarget = null, HexCoord? targetHex = null) =>
        new EffectExecutor().Execute(
            [step],
            new EffectContext(battle, battle.PlayerCommander, Faction.Player, primaryTarget, targetHex, SourceHex: null, XValue: 0));
}
