using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class AbilityCastFormatterTests
{
    private readonly AbilityCastFormatter _formatter = new();

    [Fact]
    public void ThePlayersCastIsTaggedInTheAllyInkUnderTheAbilitysName() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(20)} [b][color=#6FACCF]CAST[/color][/b] [color=#ECEFF4]Astral Railgunner[/color] [color=#636E80]·[/color] [color=#9EAABB]Hypervelocity Lance[/color]",
                isCommanderFocus: false,
                CombatLogCategory.Cast),
            _formatter.Format(new AbilityCastEvent(20, LogUnits.Railgunner.Id, new AbilityDefId("ab_rail_pierce"), LogUnits.Hound.Id), LogUnits.Roster()));

    [Fact]
    public void AnEnemysCastIsTaggedInTheSecondaryInk() =>
        Assert.Equal(
            $"{CombatLogMarkup.TimeTag(20)} [b][color=#9EAABB]CAST[/color][/b] [color=#ECEFF4]Rift Hound[/color] [color=#636E80]·[/color] [color=#9EAABB]Hardlight Bastion[/color]",
            _formatter.Format(new AbilityCastEvent(20, LogUnits.Hound.Id, new AbilityDefId("ab_aegis_bastion"), PrimaryTargetId: null), LogUnits.Roster()).Entry!.BbLine);
}
