using AstralBreach.Domain.Battle.Pulses;
using AstralBreach.Domain.Battle.Spawning;
using AstralBreach.Domain.Battle.Timeline;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Combat;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Execution;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Threat;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle.Phases;

/// <summary>
/// Advances bosses across HP-threshold phases: wipes aggro when ordered, surges pending reinforcement waves into play
/// mid-pulse with opening stagger, broadcasts squad focus threat, runs transition bursts, and applies active orders
/// to later scheduled waves.
/// </summary>
internal sealed class BossPhaseController(
    IBattleCombatContext battle,
    BattleRoster roster,
    EnemyWaves waves,
    ThreatTable threat,
    IEffectExecutor effects,
    BattleTimeline timeline)
{
    public void EvaluateAfterDamage(Unit target, Unit? aggressor)
    {
        while (target.IsAlive && target.NextPhase is { } next && next.IsTriggeredAt(target.CurrentHp, target.Stats.MaxHp))
        {
            TriggerPhase(target, aggressor);
        }
    }

    public void ApplyActiveOrderToWave(IReadOnlyList<Unit> arrived)
    {
        if (arrived.Count == 0)
        {
            return;
        }

        Unit? boss = roster.GetAlive(Faction.Enemy)
            .FirstOrDefault(unit => unit.IsBoss && unit.ActivePhase is { Transition.SquadOrder: not BossSquadOrder.None });
        if (boss is null)
        {
            return;
        }

        if (ResolveOrderTarget(boss.ActivePhase!.Transition.SquadOrder, boss, aggressor: null) is { } target)
        {
            threat.SeedSquadThreat(arrived, target.Id, ThreatTuning.BossOrderSeedThreat);
        }
    }

    private void TriggerPhase(Unit boss, Unit? aggressor)
    {
        BossPhaseDefinition upcoming = boss.NextPhase!;
        Unit? orderedTarget = ResolveOrderTarget(upcoming.Transition.SquadOrder, boss, aggressor);
        BossPhaseDefinition phase = boss.AdvancePhase();

        if (phase.Transition.ClearThreat)
        {
            threat.ClearActor(boss.Id);
        }

        IReadOnlyList<Unit> surged = phase.Transition.SurgeNextWave ? waves.SpawnNextWave() : [];
        foreach (Unit unit in surged)
        {
            PulseOpening.StaggerUnit(unit);
        }

        if (orderedTarget is not null)
        {
            threat.SeedSquadThreat(roster.GetAlive(boss.Faction), orderedTarget.Id, ThreatTuning.BossOrderSeedThreat);
        }

        ExecuteTransitionEffects(boss, phase, orderedTarget ?? aggressor);
        battle.EventBus.Publish(new BossPhaseShiftedEvent(
            timeline.CurrentTick,
            boss.Id,
            boss.Definition.Id,
            boss.ActivePhaseIndex + 1,
            phase.Name,
            surged.Count,
            orderedTarget?.Id));
    }

    private void ExecuteTransitionEffects(Unit boss, BossPhaseDefinition phase, Unit? primaryTarget)
    {
        if (phase.TransitionEffects.Count == 0)
        {
            return;
        }

        HexCoord bossPos = roster.PositionOfPlaced(boss);
        var context = new EffectContext(
            Battle: battle,
            SourceUnit: boss,
            SourceFaction: boss.Faction,
            PrimaryTarget: primaryTarget,
            TargetHex: bossPos,
            SourceHex: bossPos,
            XValue: 0);
        effects.Execute(phase.TransitionEffects, context);
    }

    private Unit? ResolveOrderTarget(BossSquadOrder order, Unit boss, Unit? aggressor)
    {
        List<PositionedUnit> foes = PositionedLiving(boss.Faction.Opposing());
        if (foes.Count == 0)
        {
            return null;
        }

        var positionedBoss = new PositionedUnit(boss, roster.PositionOfPlaced(boss));
        return order switch
        {
            BossSquadOrder.None => null,
            BossSquadOrder.FocusAggressor => ResolveAggressor(positionedBoss, foes, aggressor),
            BossSquadOrder.FocusWeakest => ResolveWeakest(positionedBoss, foes),
            BossSquadOrder.FocusCaster => ResolveCaster(foes),
            _ => throw new ArgumentOutOfRangeException(nameof(order), order, "Unhandled boss squad order.")
        };
    }

    private Unit? ResolveAggressor(PositionedUnit boss, IReadOnlyList<PositionedUnit> foes, Unit? aggressor)
    {
        Faction foeFaction = boss.Unit.Faction.Opposing();
        if (aggressor is { IsAlive: true, IsCommander: false } && aggressor.Faction == foeFaction)
        {
            return aggressor;
        }

        List<Unit> nonCommanders = foes.Select(f => f.Unit).Where(u => !u.IsCommander).ToList();
        if (threat.HighestThreatOpponentOf(boss.Unit.Id, nonCommanders) is { } topId)
        {
            return roster.Get(topId);
        }

        if (aggressor is { IsAlive: true } && aggressor.Faction == foeFaction)
        {
            return aggressor;
        }

        return CommanderScreening.Filter(actor: null, foes)
            .OrderBy(f => f.DistanceTo(boss))
            .ThenBy(f => f.Unit.Id)
            .First()
            .Unit;
    }

    private static Unit ResolveWeakest(PositionedUnit boss, IReadOnlyList<PositionedUnit> foes) =>
        CommanderScreening.Filter(actor: null, foes)
            .OrderBy(f => f.Unit.CurrentHp)
            .ThenBy(f => f.DistanceTo(boss))
            .ThenBy(f => f.Unit.Id)
            .First()
            .Unit;

    private static Unit ResolveCaster(IReadOnlyList<PositionedUnit> foes) =>
        CommanderScreening.Filter(actor: null, foes)
            .OrderBy(f => f.Unit.Stats.Mana.Max > 0 ? 0 : 1)
            .ThenByDescending(f => f.Unit.Mana)
            .ThenByDescending(f => f.Unit.Stats.Offense.Flux)
            .ThenByDescending(f => f.Unit.EffectiveAttack)
            .ThenBy(f => f.Unit.Id)
            .First()
            .Unit;

    private List<PositionedUnit> PositionedLiving(Faction faction) =>
        roster.GetAlive(faction)
            .Select(unit => new PositionedUnit(unit, roster.PositionOfPlaced(unit)))
            .ToList();
}
