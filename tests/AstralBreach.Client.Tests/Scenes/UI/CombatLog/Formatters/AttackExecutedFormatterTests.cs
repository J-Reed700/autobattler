using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class AttackExecutedFormatterTests
{
    private readonly AttackExecutedFormatter _formatter = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void AnAttackThatIsNotCriticalShowsNothing() =>
        Assert.Same(LoggedEvent.Nothing, _formatter.Format(Attack(LogUnits.Railgunner, LogUnits.Hound, isCritical: false), _names));

    [Fact]
    public void ACritShowsItsDamageInBrightBrass() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(20)} [b][color=#E6BE78]CRIT[/color][/b] [color=#ECEFF4]Astral Railgunner[/color] [color=#636E80]→[/color] [color=#ECEFF4]Rift Hound[/color] [color=#E6BE78](14)[/color]",
                isCommanderFocus: false,
                CombatLogCategory.Damage),
            _formatter.Format(Attack(LogUnits.Railgunner, LogUnits.Hound, isCritical: true), _names));

    [Fact]
    public void ACritOnTheCommanderIsOneTheCommanderFilterKeeps() =>
        Assert.True(_formatter.Format(Attack(LogUnits.Hound, LogUnits.Commander, isCritical: true), _names).Entry!.IsCommanderFocus);

    private static AttackExecutedEvent Attack(UnitSighting attacker, UnitSighting target, bool isCritical) =>
        new(20, attacker.Id, target.Id, Damage: 14, isCritical);
}
