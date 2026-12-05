using System.Collections.Frozen;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Battle.Juice.Handlers;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.Battle.Juice;

/// <summary>
/// Plans the juice of a batch of battle events: each event is noted by the juice for its exact type, then the batch
/// becomes one plan. Events with no juice add nothing.
/// </summary>
internal sealed class EventJuices
{
    private readonly FrozenDictionary<Type, IEventJuice> _juices = All().ToFrozenDictionary(juice => juice.EventType);

    /// <summary>The juice of every event type the screen answers.</summary>
    public static IEnumerable<IEventJuice> All() =>
    [
        new PulseStartedJuice(),
        new AttackExecutedJuice(),
        new DamageDealtJuice(),
        new UnitDiedJuice(),
        new UnitDeployedJuice(),
        new StatusAppliedJuice(),
        new UnitPromotedJuice(),
        new PolarityShiftedJuice(),
        new CommanderDamagedJuice(),
        new AbilityCastJuice(),
        new ShieldGainedJuice(),
        new BossPhaseShiftedJuice()
    ];

    /// <summary>
    /// Plans what <paramref name="events"/> play, reading units from <paramref name="battle"/> as the events left it.
    /// The events carry the pulse's kill streak on from <paramref name="streak"/>, and the plan calls the tier they
    /// reach and holds the streak they leave.
    /// </summary>
    public JuicePlan Plan(IReadOnlyList<IDomainEvent> events, BattleSnapshot battle, IContentCatalog catalog, KillStreak streak)
    {
        var batch = new JuiceBatch(battle, catalog, streak);
        foreach (IDomainEvent ev in events)
        {
            if (_juices.TryGetValue(ev.GetType(), out IEventJuice? juice))
            {
                juice.Note(ev, batch);
            }
        }

        return JuicePlanner.PlanFor(batch);
    }
}
