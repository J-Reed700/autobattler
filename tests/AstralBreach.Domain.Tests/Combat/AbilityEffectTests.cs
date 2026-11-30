using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

public sealed class AbilityEffectTests
{
    [Fact]
    public void SelfCenteredAbilitiesCenterOnCasterEvenWhenTargetHexIsDistantEnemy()
    {
        var ctx = new MiniCombatContext();
        HexCoord casterPos = HexCoord.FromOffset(1, 2);
        HexCoord adjAllyPos = HexCoord.FromOffset(0, 2);
        HexCoord farEnemyPos = HexCoord.FromOffset(5, 2);
        HexCoord allyNearEnemyPos = HexCoord.FromOffset(4, 2);

        Unit caster = ctx.AddUnit(1, Faction.Player, casterPos);
        Unit adjAlly = ctx.AddUnit(2, Faction.Player, adjAllyPos);
        Unit farEnemy = ctx.AddUnit(3, Faction.Enemy, farEnemyPos);
        Unit allyNearEnemy = ctx.AddUnit(4, Faction.Player, allyNearEnemyPos);

        var executor = new EffectExecutor();
        var execCtx = new EffectContext(
            Battle: ctx,
            SourceUnit: caster,
            SourceFaction: Faction.Player,
            PrimaryTarget: farEnemy,
            TargetHex: farEnemyPos,
            SourceHex: null,
            XValue: 0);

        executor.Execute(
            [
                TestSteps.ManaToAdjacentAllies(35),
                TestSteps.ShieldAlliesAroundSource(12, radius: 1)
            ],
            execCtx);

        Assert.Equal(35.0, adjAlly.Mana, precision: 6);
        Assert.Equal(12, adjAlly.Shield);
        Assert.Equal(12, caster.Shield);

        // Ally standing next to the distant enemy must NOT receive self-centered caster buffs.
        Assert.Equal(0.0, allyNearEnemy.Mana, precision: 6);
        Assert.Equal(0, allyNearEnemy.Shield);
    }

    [Fact]
    public void GroundTargetedShieldClusterCentersOnChosenTargetHex()
    {
        var ctx = new MiniCombatContext();
        HexCoord commanderPos = HexCoord.FromOffset(0, 2);
        HexCoord distantClusterCenter = HexCoord.FromOffset(4, 2);
        HexCoord allyInClusterPos = HexCoord.FromOffset(4, 1);

        Unit commander = ctx.AddUnit(1, Faction.Player, commanderPos);
        Unit allyInCluster = ctx.AddUnit(2, Faction.Player, allyInClusterPos);

        var executor = new EffectExecutor();
        var execCtx = new EffectContext(
            Battle: ctx,
            SourceUnit: commander,
            SourceFaction: Faction.Player,
            PrimaryTarget: null,
            TargetHex: distantClusterCenter,
            SourceHex: null,
            XValue: 0);

        executor.Execute([TestSteps.ShieldAlliesAroundTargetHex(18, radius: 1)], execCtx);

        Assert.Equal(18, allyInCluster.Shield);
        Assert.Equal(0, commander.Shield);
    }

    [Fact]
    public void ArmyBuffPromoteShieldStripCleanseAndKillRefundPrimitivesWorkDeterministically()
    {
        var ctx = new MiniCombatContext();
        Unit ally1 = ctx.AddUnit(1, Faction.Player, HexCoord.FromOffset(0, 2));
        Unit ally2 = ctx.AddUnit(2, Faction.Player, HexCoord.FromOffset(1, 2));
        Unit enemy1 = ctx.AddUnit(3, Faction.Enemy, HexCoord.FromOffset(4, 2));
        Unit enemy2 = ctx.AddUnit(4, Faction.Enemy, HexCoord.FromOffset(5, 2));

        enemy1.AddShield(40);
        enemy2.AddShield(25);
        ally1.Statuses.AddStacks(StatusType.Blight, 4);
        ally1.Statuses.AddStacks(StatusType.Stasis, 10);
        Assert.True(ally1.Statuses.IsFrozen);
        ally1.ApplyDamage(30, DamageType.True);

        var executor = new EffectExecutor();

        // 1. Army-wide Attack & Haste buff
        executor.Execute(
            [
                TestSteps.AttackToAllAllies(5),
                TestSteps.BuffAllAllies(new StatModifier { Haste = 0.2 })
            ],
            new EffectContext(ctx, ally1, Faction.Player, null, null, null, 0));

        Assert.Equal(15, ally1.Stats.Attack);
        Assert.Equal(15, ally2.Stats.Attack);
        Assert.Equal(1.2, ally1.Stats.Haste, precision: 3);

        // 2. Field Promotion + Fill Mana
        executor.Execute(
            [
                TestSteps.PromoteTargetAlly(shield: 20),
                TestSteps.FillTargetAllyMana(flux: 10)
            ],
            new EffectContext(ctx, ally1, Faction.Player, ally2, null, null, 0));

        Assert.Equal(2, ally2.Tier);
        Assert.Equal(20, ally2.Shield);
        Assert.Equal(ally2.Stats.MaxMana, ally2.Mana, precision: 6);
        Assert.True(ally2.Stats.Flux >= 20);

        // 3. Cleanse & Fortify Allies
        executor.Execute(
            [TestSteps.CleanseAndFortifyAllies(heal: 20, shield: 14)],
            new EffectContext(ctx, ally1, Faction.Player, null, null, null, 0));

        Assert.Equal(0, ally1.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(0, ally1.Statuses.GetStacks(StatusType.Stasis));
        Assert.False(ally1.Statuses.IsFrozen);
        Assert.Equal(14, ally1.Shield);
        Assert.Equal(90, ally1.CurrentHp);

        // 4. Strip Shield + AoE Damage
        executor.Execute(
            [TestSteps.StripShieldsAndDamageAllEnemies(20, StatusType.Overload, 2)],
            new EffectContext(ctx, ally1, Faction.Player, null, null, null, 0));

        Assert.Equal(0, enemy1.Shield);
        Assert.Equal(0, enemy2.Shield);
        Assert.Equal(80, enemy1.CurrentHp);
        Assert.Equal(80, enemy2.CurrentHp);
        Assert.Equal(2, enemy1.Statuses.GetStacks(StatusType.Overload));

        // 5. Surgical Kill Refund + Draw
        executor.Execute(
            [TestSteps.DamageTargetRefundingKill(120)],
            new EffectContext(ctx, ally1, Faction.Player, enemy1, null, null, 0));

        Assert.False(enemy1.IsAlive);
        Assert.Equal(1.0, ctx.EnergyAdded, precision: 6);
        Assert.Equal(1, ctx.CardsDrawn);
    }

    [Fact]
    public void ExecutingAKindOfStepWithNoRuleThrowsNamingTheKind()
    {
        var ctx = new MiniCombatContext();
        Unit caster = ctx.AddUnit(1, Faction.Player, HexCoord.FromOffset(1, 2));
        var executor = new EffectExecutor();

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => executor.Execute(
            [new UnsupportedStep()],
            new EffectContext(ctx, caster, Faction.Player, null, null, null, 0)));

        Assert.Contains(nameof(UnsupportedStep), error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheExecutorSupportsEveryKindOfEffectPart()
    {
        Type[] kinds = typeof(EffectPart).Assembly.GetTypes()
            .Where(type => !type.IsAbstract && type.IsAssignableTo(typeof(EffectPart)))
            .ToArray();

        Assert.NotEmpty(kinds);
        Assert.Equal(kinds.ToHashSet(), new EffectExecutor().SupportedKinds.ToHashSet());
    }

    // A kind of step no effect executor has a rule for.
    private sealed record UnsupportedStep : EffectStep;
}
