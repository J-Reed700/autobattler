using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// One rule of the effect executor per test, each set up so that the rule, and nothing else, decides the outcome:
/// which unit is chosen on a tie, what a step reads at its start, the order of hits and how amounts round.
/// </summary>
public sealed class EffectRuleTests
{
    private const int Caster = 1;
    private const int Ally = 2;
    private const int LowEnemy = 3;
    private const int HighEnemy = 4;

    private readonly MiniCombatContext _battle = new();

    [Fact]
    public void ATargetKilledPartWayGetsNoneOfTheActionsAfter()
    {
        Unit enemy = _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));

        Run(On(new PrimaryTargetSelector(), Damage(new FlatAmount(500)), new ApplyStatusAction(StatusType.Blight, 3)), enemy);

        Assert.False(enemy.IsAlive);
        Assert.Empty(_battle.StatusesApplied);
    }

    [Fact]
    public void SpendAllEmbersSpendsThemBeforeTheFirstTargetIsHit()
    {
        Unit enemy = _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        _battle.AddEmbers(3);
        var starsWhenHit = new List<int>();
        _battle.OnDamage = _ => starsWhenHit.Add(_battle.Embers);

        Run(new TargetedStep(new PrimaryTargetSelector(), [Damage(new FlatAmount(5))], [new SpendAllEmbersRider()]), enemy);

        Assert.Equal([0], starsWhenHit);
    }

    [Fact]
    public void ConduitBonusesUseTheConduitTheStepStartedWith()
    {
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(5, 2));
        _battle.AddConduit(2);
        _battle.OnDamage = _ => _battle.AddConduit(5);

        Run(On(new AllSelector(TargetSide.Enemies), Damage(new PlusPerConduitAmount(new FlatAmount(10), BonusPerConduit: 1))));

        Assert.Equal([12, 12], _battle.Hits.Select(hit => hit.Amount));
    }

    [Fact]
    public void MostStacksGoesToTheLowerIdOnATie()
    {
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(5, 2)).AddStatusStacks(StatusType.PlasmaBurn, 2);
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2)).AddStatusStacks(StatusType.PlasmaBurn, 2);

        Run(On(new TargetOrMostStacksSelector(TargetSide.Enemies, StatusType.PlasmaBurn), Damage(new FlatAmount(5))));

        Assert.Equal([new UnitId(LowEnemy)], _battle.Hits.Select(hit => hit.Target));
    }

    [Fact]
    public void LowestHealthGoesToTheLowerIdOnATie()
    {
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(5, 2));
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));

        Run(On(new LowestHealthSelector(TargetSide.Enemies), Damage(new FlatAmount(5))));

        Assert.Equal([new UnitId(LowEnemy)], _battle.Hits.Select(hit => hit.Target));
    }

    [Fact]
    public void AStatusOnACleaveHitIsCreditedToTheDasher()
    {
        Unit dasher = _battle.AddUnit(Ally, Faction.Player, HexCoord.FromOffset(1, 2));
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(2, 2));
        var cleave = new DashAndCleaveAction(1, 1, DamageType.Flux, new FlatAmount(5), 1, CollisionStatus: null);

        Run(new TargetedStep(new PrimaryTargetSelector(), [cleave], [new StatusOnHitRider(StatusType.Overload, 1)]), dasher);

        Assert.Equal(new UnitId(Ally), Assert.Single(_battle.StatusesApplied).Source);
        Assert.Equal(dasher.Id, Assert.Single(_battle.DashCalls).UnitId);
        Assert.Equal((dasher.Id, new UnitId(LowEnemy)), Assert.Single(_battle.KnockbackCalls));
    }

    [Fact]
    public void AHexLineLooksAtEachHexOnlyWhenTheStepReachesIt()
    {
        HexCoord from = HexCoord.FromOffset(0, 2);
        HexCoord to = HexCoord.FromOffset(5, 2);
        HexCoord first = from.GetLineTo(to)[1];
        _battle.AddUnit(LowEnemy, Faction.Enemy, first);
        Unit latecomer = _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(5, 5));
        _battle.OnDamage = hit =>
        {
            if (hit.Id == new UnitId(LowEnemy))
            {
                Assert.True(_battle.TryBlinkUnit(latecomer.Id, to));
            }
        };

        Run(On(new HexLineSelector(TargetSide.Enemies, Reach: null), Damage(new FlatAmount(5))), targetHex: to, casterAt: from);

        Assert.Equal([new UnitId(LowEnemy), new UnitId(HighEnemy)], _battle.Hits.Select(hit => hit.Target));
    }

    [Fact]
    public void AHexLineWithAReachStopsThatManyHexesFromTheSource()
    {
        HexCoord from = HexCoord.FromOffset(0, 2);
        HexCoord to = HexCoord.FromOffset(5, 2);
        IReadOnlyList<HexCoord> line = from.GetLineTo(to);
        _battle.AddUnit(LowEnemy, Faction.Enemy, line[2]);
        _battle.AddUnit(HighEnemy, Faction.Enemy, line[3]);

        Run(On(new HexLineSelector(TargetSide.Enemies, Reach: 2), Damage(new FlatAmount(5))), targetHex: to, casterAt: from);

        Assert.Equal([new UnitId(LowEnemy)], _battle.Hits.Select(hit => hit.Target));
    }

    [Fact]
    public void WithinRadiusHitsInIdOrder()
    {
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(2, 2));
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));

        Run(TestSteps.DamageEnemiesAroundSource(5, radius: 1));

        Assert.Equal([new UnitId(LowEnemy), new UnitId(HighEnemy)], _battle.Hits.Select(hit => hit.Target));
    }

    [Fact]
    public void NearestFirstBreaksADistanceTieByLowerId()
    {
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(2, 2));
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        var center = new HexPoint([HexAnchor.SourceHex], null);

        Run(On(new NearestFirstSelector(TargetSide.Enemies, center), Damage(new FlatAmount(5))));

        Assert.Equal([new UnitId(LowEnemy), new UnitId(HighEnemy)], _battle.Hits.Select(hit => hit.Target));
    }

    [Fact]
    public void FluxScalingRoundsToTheNearest()
    {
        Unit enemy = _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));

        Run(On(new PrimaryTargetSelector(), Damage(new FluxScaledAmount(0, FluxRatio: 0.27))), enemy);

        Assert.Equal([3], _battle.Hits.Select(hit => hit.Amount));
    }

    [Fact]
    public void ApexScalingRoundsToTheNearest()
    {
        Unit enemy = _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        Unit caster = CasterAt(HexCoord.FromOffset(3, 2));
        caster.Promote();
        caster.Promote();

        Run(On(new PrimaryTargetSelector(), Damage(new FluxScaledAmount(10, FluxRatio: 0.0))), enemy, caster: caster);

        Assert.Equal(1.35, caster.ApexAbilityMultiplier);
        Assert.Equal([14], _battle.Hits.Select(hit => hit.Amount));
    }

    [Fact]
    public void ExecuteTakesATargetExactlyAtTheThreshold()
    {
        Unit enemy = _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        enemy.ApplyDamage(enemy.Stats.MaxHp / 2, DamageType.True);

        Run(On(new PrimaryTargetSelector(), new ExecuteAction(HealthThreshold: 0.5)), enemy);

        Assert.False(enemy.IsAlive);
    }

    [Fact]
    public void ASplashTooSmallToHalveStillDealsOne()
    {
        Unit detonated = _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        detonated.AddStatusStacks(StatusType.Blight, 1);
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(5, 2));

        Run(On(new PrimaryTargetSelector(), new DetonateBlightAction(DamagePerStack: 1, DamageType.Flux, SplashRadius: 1)), detonated);

        Assert.Equal([(new UnitId(LowEnemy), 1), (new UnitId(HighEnemy), 1)], _battle.Hits.Select(hit => (hit.Target, hit.Amount)));
    }

    [Fact]
    public void ASacrificeBurstHitsTheEnemyWithTheLeastHealth()
    {
        Unit sacrificed = _battle.AddUnit(Ally, Faction.Player, HexCoord.FromOffset(2, 2));
        _battle.AddUnit(LowEnemy, Faction.Enemy, HexCoord.FromOffset(4, 2));
        _battle.AddUnit(HighEnemy, Faction.Enemy, HexCoord.FromOffset(5, 2)).ApplyDamage(30, DamageType.True);

        Run(On(new PrimaryTargetSelector(), new SacrificeAction(0, DamageType.Flux, new FlatAmount(5))), sacrificed);

        Assert.Equal(new UnitId(HighEnemy), _battle.Hits[^1].Target);
    }

    private static TargetedStep On(TargetSelector targets, params UnitAction[] actions) => new(targets, actions, []);

    private static DamageAction Damage(Amount amount) => new(DamageType.Flux, amount);

    private Unit CasterAt(HexCoord at) => _battle.AddUnit(Caster, Faction.Player, at);

    // Runs the step for a player caster: the one given, else a new one at casterAt, by default mid-board.
    private void Run(EffectStep step, Unit? primary = null, HexCoord? targetHex = null, HexCoord? casterAt = null, Unit? caster = null)
    {
        Unit source = caster ?? CasterAt(casterAt ?? HexCoord.FromOffset(3, 2));
        new EffectExecutor().Execute([step], new EffectContext(_battle, source, Faction.Player, primary, targetHex, null, 0));
    }
}
