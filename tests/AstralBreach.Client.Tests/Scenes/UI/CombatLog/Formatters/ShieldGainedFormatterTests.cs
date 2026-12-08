using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class ShieldGainedFormatterTests
{
    private readonly ShieldGainedFormatter _formatter = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void AShieldBetweenUnitsShowsSourceTargetAndAmountInHealCategory() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(30)} [b][color=#7CB5D1]SHD[/color][/b] [color=#ECEFF4]Astral Railgunner[/color] [color=#636E80]→[/color] [color=#ECEFF4]Commander Vaelis[/color]: [b][color=#7CB5D1]+18 SHD[/color][/b]",
                isCommanderFocus: true,
                CombatLogCategory.Heal),
            _formatter.Format(new ShieldGainedEvent(30, LogUnits.Railgunner.Id, LogUnits.Commander.Id, 18), _names));

    [Fact]
    public void ASelfShieldOrSourcelessShieldNamesTheTargetOnce()
    {
        string expected = $"{CombatLogMarkup.TimeTag(30)} [b][color=#7CB5D1]SHD[/color][/b] [color=#ECEFF4]Astral Railgunner[/color]: [b][color=#7CB5D1]+10 SHD[/color][/b]";

        Assert.Equal(expected, _formatter.Format(new ShieldGainedEvent(30, LogUnits.Railgunner.Id, LogUnits.Railgunner.Id, 10), _names).Entry!.BbLine);
        Assert.Equal(expected, _formatter.Format(new ShieldGainedEvent(30, null, LogUnits.Railgunner.Id, 10), _names).Entry!.BbLine);
    }

    [Fact]
    public void AZeroShieldShowsNothing() =>
        Assert.Same(LoggedEvent.Nothing, _formatter.Format(new ShieldGainedEvent(30, LogUnits.Railgunner.Id, LogUnits.Commander.Id, 0), _names));
}
