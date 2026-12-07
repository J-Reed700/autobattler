using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class StatusAppliedFormatterTests
{
    private readonly StatusAppliedFormatter _formatter = new();

    [Fact]
    public void AStatusThatFreezesItsTargetIsAStasisLine() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(30)} [color=#7CB5D1]STASIS[/color] [color=#ECEFF4]Rift Hound[/color] [color=#7CB5D1]frozen[/color]",
                isCommanderFocus: false,
                CombatLogCategory.Damage),
            _formatter.Format(Applied(triggeredFreeze: true), LogUnits.Roster()));

    [Fact]
    public void AStatusThatFreezesNothingShowsNothing() =>
        Assert.Same(LoggedEvent.Nothing, _formatter.Format(Applied(triggeredFreeze: false), LogUnits.Roster()));

    private static StatusAppliedEvent Applied(bool triggeredFreeze) =>
        new(30, LogUnits.Railgunner.Id, LogUnits.Hound.Id, StatusType.Stasis, StacksAdded: 1, triggeredFreeze);
}
