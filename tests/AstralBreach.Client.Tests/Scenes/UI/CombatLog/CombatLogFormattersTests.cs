using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog;

public sealed class CombatLogFormattersTests
{
    private readonly CombatLogFormatters _formatters = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void EachEventTheLogWritesHasExactlyOneFormatter()
    {
        // In no set order, but an event with a second formatter still shows twice.
        string[] written = [.. CombatLogFormatters.All().Select(formatter => formatter.EventType.Name).Order(StringComparer.Ordinal)];

        Assert.Equal<string>(
            [
                nameof(AbilityCastEvent), nameof(AttackExecutedEvent), nameof(BossPhaseShiftedEvent), nameof(CommanderDamagedEvent),
                nameof(DamageDealtEvent), nameof(HealAppliedEvent), nameof(PulseStartedEvent), nameof(ShieldGainedEvent),
                nameof(StatusAppliedEvent), nameof(UnitDeployedEvent), nameof(UnitDiedEvent), nameof(UnitPromotedEvent)
            ],
            written);
    }

    [Fact]
    public void WritesAnEventByTheFormatterForItsType()
    {
        var pulse = new PulseStartedEvent(40, PulseNumber: 3);

        Assert.Equal(new PulseStartedFormatter().Format(pulse, _names), _formatters.Format(pulse, _names));
    }

    [Fact]
    public void ShowsNothingForAnEventWithNoFormatter() =>
        Assert.Same(LoggedEvent.Nothing, _formatters.Format(new ManaChangedEvent(40, null, LogUnits.Railgunner.Id, 10, 20), _names));

    [Fact]
    public void ALineIsAnEntryAndNothingElse() =>
        Assert.Equal(
            new LoggedEvent(new CombatLogEntry("line", IsCommanderFocus: true, CombatLogCategory.System), null, null, null),
            LoggedEvent.Line("line", isCommanderFocus: true, CombatLogCategory.System));

    [Fact]
    public void AnEventNamingAUnitTheLogNeverSawIsRefused()
    {
        var unseen = new StatusAppliedEvent(40, null, new UnitId(9), StatusType.Stasis, StacksAdded: 1, TriggeredFreeze: true);

        Assert.Throws<KeyNotFoundException>(() => _formatters.Format(unseen, _names));
    }
}
