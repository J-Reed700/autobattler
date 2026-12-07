using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class UnitPromotedFormatterTests
{
    [Fact]
    public void PromotesAUnitToItsNewTier() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(80)} [color=#D2A65A]PROMOTE[/color] [color=#ECEFF4]Astral Railgunner[/color] [color=#9EAABB]→ T2[/color]",
                isCommanderFocus: false,
                CombatLogCategory.Cast),
            new UnitPromotedFormatter().Format(new UnitPromotedEvent(80, LogUnits.Railgunner.Id, NewTier: 2, new HexCoord(1, 0)), LogUnits.Roster()));
}
