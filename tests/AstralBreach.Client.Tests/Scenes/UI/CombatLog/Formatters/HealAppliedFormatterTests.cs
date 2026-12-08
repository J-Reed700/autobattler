using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class HealAppliedFormatterTests
{
    private readonly HealAppliedFormatter _formatter = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void AHealBetweenUnitsShowsHealerTargetAndAmountInHealCategory() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(30)} [b][color=#5BAF86]HEAL[/color][/b] [color=#ECEFF4]Astral Railgunner[/color] [color=#636E80]→[/color] [color=#ECEFF4]Commander Vaelis[/color]: [b][color=#5BAF86]+24 HP[/color][/b]",
                isCommanderFocus: true,
                CombatLogCategory.Heal),
            _formatter.Format(new HealAppliedEvent(30, LogUnits.Railgunner.Id, LogUnits.Commander.Id, 24), _names));

    [Fact]
    public void ASelfHealOrSourcelessHealNamesTheTargetOnce()
    {
        string expected = $"{CombatLogMarkup.TimeTag(30)} [b][color=#5BAF86]HEAL[/color][/b] [color=#ECEFF4]Astral Railgunner[/color]: [b][color=#5BAF86]+12 HP[/color][/b]";

        Assert.Equal(expected, _formatter.Format(new HealAppliedEvent(30, LogUnits.Railgunner.Id, LogUnits.Railgunner.Id, 12), _names).Entry!.BbLine);
        Assert.Equal(expected, _formatter.Format(new HealAppliedEvent(30, null, LogUnits.Railgunner.Id, 12), _names).Entry!.BbLine);
    }

    [Fact]
    public void AZeroHealShowsNothing() =>
        Assert.Same(LoggedEvent.Nothing, _formatter.Format(new HealAppliedEvent(30, LogUnits.Railgunner.Id, LogUnits.Commander.Id, 0), _names));
}
