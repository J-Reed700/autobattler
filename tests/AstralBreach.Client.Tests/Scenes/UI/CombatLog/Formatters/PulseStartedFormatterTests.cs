using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class PulseStartedFormatterTests
{
    [Fact]
    public void DividesThePulsesWithABrassRuleTheCommanderFilterKeeps() =>
        Assert.Equal(
            LoggedEvent.Line($"{CombatLogMarkup.TimeTag(40)} [b][color=#D2A65A]── PULSE 3 ──[/color][/b]", isCommanderFocus: true, CombatLogCategory.System),
            new PulseStartedFormatter().Format(new PulseStartedEvent(40, PulseNumber: 3), LogUnits.Roster()));
}
