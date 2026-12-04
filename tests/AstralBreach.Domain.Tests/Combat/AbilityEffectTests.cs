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
    public void ArmyWideAttackAndHasteBuffRaisesEveryAlly()
    {
        ArmyScenario army = ArmyScenario.Create();

        army.Executor.Execute(
            [
                TestSteps.AttackToAllAllies(5),
                TestSteps.BuffAllAllies(new StatModifier { Haste = 0.2 })
            ],
            army.ContextFor(army.Ally1));

        Assert.Equal(15, army.Ally1.Stats.Offense.Attack);
        Assert.Equal(15, army.Ally2.Stats.Offense.Attack);
        Assert.Equal(1.2, army.Ally1.Stats.Offense.Haste, precision: 3);
    }

    [Fact]
    public void FieldPromotionShieldsAndFillsTheTargetAlliesMana()
    {
        ArmyScenario army = ArmyScenario.Create();

        army.Executor.Execute(
            [
                TestSteps.PromoteTargetAlly(shield: 20),
                TestSteps.FillTargetAllyMana(flux: 10)
            ],
            army.ContextFor(army.Ally1, primaryTarget: army.Ally2));

        Assert.Equal(2, army.Ally2.Tier);
        Assert.Equal(20, army.Ally2.Shield);
        Assert.Equal(army.Ally2.Stats.Mana.Max, army.Ally2.Mana, precision: 6);
        Assert.True(army.Ally2.Stats.Offense.Flux >= 20);
    }

    [Fact]
    public void CleanseAndFortifyAlliesClearsNegativeStatusesAndHealsAndShields()
    {
        ArmyScenario army = ArmyScenario.Create();

        army.Executor.Execute([TestSteps.CleanseAndFortifyAllies(heal: 20, shield: 14)], army.ContextFor(army.Ally1));

        Assert.Equal(0, army.Ally1.Statuses.GetStacks(StatusType.Blight));
        Assert.Equal(0, army.Ally1.Statuses.GetStacks(StatusType.Stasis));
        Assert.False(army.Ally1.Statuses.IsFrozen);
        Assert.Equal(14, army.Ally1.Shield);
        Assert.Equal(90, army.Ally1.CurrentHp);
    }

    [Fact]
    public void StripShieldsAndDamageAllEnemiesRemovesShieldsBeforeDamagingAndAppliesOverload()
    {
        ArmyScenario army = ArmyScenario.Create();

        army.Executor.Execute(
            [TestSteps.StripShieldsAndDamageAllEnemies(20, StatusType.Overload, 2)],
            army.ContextFor(army.Ally1));

        Assert.Equal(0, army.Enemy1.Shield);
        Assert.Equal(0, army.Enemy2.Shield);
        Assert.Equal(80, army.Enemy1.CurrentHp);
        Assert.Equal(80, army.Enemy2.CurrentHp);
        Assert.Equal(2, army.Enemy1.Statuses.GetStacks(StatusType.Overload));
    }

    [Fact]
    public void ADamageStepThatKillsRefundsEnergyAndDrawsACard()
    {
        ArmyScenario army = ArmyScenario.Create();
        army.Executor.Execute(
            [TestSteps.StripShieldsAndDamageAllEnemies(20, StatusType.Overload, 2)],
            army.ContextFor(army.Ally1));

        army.Executor.Execute(
            [TestSteps.DamageTargetRefundingKill(120)],
            army.ContextFor(army.Ally1, primaryTarget: army.Enemy1));

        Assert.False(army.Enemy1.IsAlive);
        Assert.Equal(1.0, army.Context.EnergyAdded, precision: 6);
        Assert.Equal(1, army.Context.CardsDrawn);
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
