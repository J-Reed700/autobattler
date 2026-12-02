using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>What ending a Clash Pulse does.</summary>
public sealed class PulseEndTests
{
    /// <summary>An ending clash is reported with its pulse's number, which triggers on a pulse's end act on.</summary>
    [Fact]
    public void AnEndingClashIsReportedWithItsPulse()
    {
        BattleAggregate battle = new BattleBuilder().Build();
        battle.BeginCommandPhase();
        battle.BeginClashPulse(BattleAggregate.DefaultPulseDurationTicks);
        RecordingEventListener events = RecordingEventListener.AttachTo(battle.EventBus);

        battle.EndClashPulse();

        PulseEndedEvent ended = Assert.Single(events.Events.OfType<PulseEndedEvent>());
        Assert.Equal(1, ended.PulseNumber);
        Assert.Equal(BattlePhase.Command, battle.Phase);
    }
}
