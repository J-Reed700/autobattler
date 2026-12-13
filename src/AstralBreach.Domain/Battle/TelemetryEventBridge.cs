using AstralBreach.Domain.Battle.Telemetry;
using AstralBreach.Domain.Battle.Units;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Read-only event listener forwarding boss phase breaks from the event bus into <see cref="BattleTelemetryLedger"/>
/// without coupling Telemetry to Battle.Units.
/// </summary>
internal sealed class TelemetryEventBridge(
    BattleRoster roster,
    BattleTelemetryLedger telemetry) : IDomainEventListener
{
    public TriggerPriority Priority => TriggerPriority.Global;

    public bool IsActive => true;

    public void OnEvent(IDomainEvent domainEvent)
    {
        if (domainEvent is BossPhaseShiftedEvent phase)
        {
            telemetry.RecordBossPhaseBreak(roster.Get(phase.BossId), phase.PhaseNumber);
        }
    }
}
