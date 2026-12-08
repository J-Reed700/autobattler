using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class CommanderDamagedFormatterTests
{
    private readonly CommanderDamagedFormatter _formatter = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void ALossTheCommanderSurvivesIsALineTheCommanderEventsRememberWithWhatIsLeft() =>
        Assert.Equal(
            new LoggedEvent(
                new CombatLogEntry(
                    $"{CombatLogMarkup.TimeTag(72)} [b][color=#C85360]CMD -8 HP[/color][/b] [color=#ECEFF4]Commander Vaelis[/color] [color=#9EAABB](74 left)[/color]",
                    IsCommanderFocus: true,
                    CombatLogCategory.Damage),
                $"{CombatLogMarkup.Stamp(72)} Commander Vaelis took 8 HP damage (Remaining HP: 74)",
                KillingBlow: null,
                Sighting: null),
            _formatter.Format(new CommanderDamagedEvent(72, LogUnits.Commander.Id, HpDamage: 8, RemainingHp: 74), _names));

    [Theory]
    [InlineData(0)]
    [InlineData(-3)]
    public void TheLossThatLeavesNoHpClaimsTheKillingBlowUnlessOneWasClaimedFirst(int remainingHp)
    {
        string summary = $"{CombatLogMarkup.Stamp(408)} Commander Vaelis took 41 HP damage (Remaining HP: {remainingHp})";

        LoggedEvent logged = _formatter.Format(new CommanderDamagedEvent(408, LogUnits.Commander.Id, HpDamage: 41, remainingHp), _names);

        Assert.Equal(summary, logged.CommanderSummary);
        Assert.Equal(new KillingBlow(summary, ReplacesEarlier: false), logged.KillingBlow);
    }
}
