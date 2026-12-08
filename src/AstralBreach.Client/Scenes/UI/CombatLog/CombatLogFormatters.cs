using System.Collections.Frozen;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// Writes each battle event by the formatter for its exact type. Events the log has no formatter for show nothing.
/// </summary>
internal sealed class CombatLogFormatters
{
    private readonly FrozenDictionary<Type, ICombatLogFormatter> _formatters = All().ToFrozenDictionary(formatter => formatter.EventType);

    /// <summary>The formatter of every event type the log writes.</summary>
    public static IEnumerable<ICombatLogFormatter> All() =>
    [
        new PulseStartedFormatter(),
        new UnitDeployedFormatter(),
        new UnitPromotedFormatter(),
        new AttackExecutedFormatter(),
        new AbilityCastFormatter(),
        new HealAppliedFormatter(),
        new ShieldGainedFormatter(),
        new DamageDealtFormatter(),
        new CommanderDamagedFormatter(),
        new UnitDiedFormatter(),
        new StatusAppliedFormatter(),
        new BossPhaseShiftedFormatter()
    ];

    /// <summary>What the log makes of <paramref name="ev"/>, naming its units through <paramref name="names"/>.</summary>
    public LoggedEvent Format(IDomainEvent ev, ICombatLogNames names) =>
        _formatters.TryGetValue(ev.GetType(), out ICombatLogFormatter? formatter) ? formatter.Format(ev, names) : LoggedEvent.Nothing;
}
