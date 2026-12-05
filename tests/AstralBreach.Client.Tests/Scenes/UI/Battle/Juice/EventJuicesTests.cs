using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice;

public sealed class EventJuicesTests
{
    private static readonly HexCoord Hex = new(1, 4);

    private readonly Juices _juices = new();
    private readonly BattleSnapshot _battle = TestBattle.With();

    [Fact]
    public void EachEventTypeTheScreenAnswersHasOneJuice()
    {
        Type[] answered =
        [
            typeof(PulseStartedEvent), typeof(AttackExecutedEvent), typeof(DamageDealtEvent), typeof(UnitDiedEvent),
            typeof(UnitDeployedEvent), typeof(StatusAppliedEvent), typeof(UnitPromotedEvent), typeof(PolarityShiftedEvent),
            typeof(CommanderDamagedEvent), typeof(AbilityCastEvent), typeof(ShieldGainedEvent), typeof(BossPhaseShiftedEvent)
        ];

        Assert.Equal(answered.Select(type => type.Name).Order(), EventJuices.All().Select(juice => juice.EventType.Name).Order());
    }

    [Fact]
    public void EventsWithNoJuiceAddNothing()
    {
        JuicePlan plan = _juices.Plan(_battle, new HealAppliedEvent(1, null, new UnitId(1), 5), new PulseEndedEvent(2, 1));

        Assert.Null(plan.Callout);
        Assert.Null(plan.Bark);
        Assert.Null(plan.CameraPunch);
        Assert.Empty(plan.Sounds);
    }

    [Fact]
    public void ThreeEnemyKillsInABatchCallAStreak()
    {
        JuicePlan plan = _juices.Plan(_battle, EnemyDied(1), EnemyDied(2), EnemyDied(3));

        Assert.Equal(new MomentCue("3× KILL STREAK!", BattleTone.KineticCrimson), plan.Callout);
        Assert.Equal(0.40f, plan.CameraPunch);
        Assert.Equal<SfxCueId>([SfxCueId.UnitDeath], plan.Sounds);
        Assert.Equal(new KillStreak(Kills: 3, CalledTier: 3), plan.Streak);
    }

    [Fact]
    public void ABatchCarriesOnTheStreakItWasGiven()
    {
        JuicePlan plan = _juices.Plan(_battle, new KillStreak(Kills: 2, CalledTier: 0), EnemyDied(3));

        Assert.Equal("3× KILL STREAK!", plan.Callout?.Headline);
        Assert.Equal(new KillStreak(Kills: 3, CalledTier: 3), plan.Streak);
    }

    [Fact]
    public void ABatchShortOfATierLeavesItsKillsForTheNextBatch()
    {
        JuicePlan plan = _juices.Plan(_battle, EnemyDied(1), EnemyDied(2));

        Assert.Null(plan.Callout);
        Assert.Equal(new KillStreak(Kills: 2, CalledTier: 0), plan.Streak);
    }

    [Fact]
    public void ANewPulseStartsTheStreakAgainFromItsOwnKills()
    {
        JuicePlan plan = _juices.Plan(_battle, new KillStreak(Kills: 2, CalledTier: 0), EnemyDied(3), new PulseStartedEvent(40, 2), EnemyDied(4));

        Assert.Null(plan.Callout);
        Assert.Equal(new KillStreak(Kills: 1, CalledTier: 0), plan.Streak);
    }

    [Fact]
    public void AnAllysDeathSoundsButCountsNoKill()
    {
        JuicePlan plan = _juices.Plan(_battle, Died(1, Faction.Player), Died(2, Faction.Player), Died(3, Faction.Player));

        Assert.Null(plan.CameraPunch);
        Assert.Equal<SfxCueId>([SfxCueId.UnitDeath], plan.Sounds);
        Assert.Equal(KillStreak.None, plan.Streak);
    }

    private static UnitDiedEvent EnemyDied(int unit) => Died(unit, Faction.Enemy);

    private static UnitDiedEvent Died(int unit, Faction faction) => new(10, new UnitId(unit), KillerId: null, faction, Hex);
}
