using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class UnitDiedFormatterTests
{
    private readonly UnitDiedFormatter _formatter = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void TheCommandersDeathIsTheFatalBlowAndClaimsTheKillingBlowOverAnyEarlierClaim()
    {
        string summary = $"{CombatLogMarkup.Stamp(410)} FATAL BLOW: Commander Vaelis was slain by Rift Hound!";

        Assert.Equal(
            new LoggedEvent(
                new CombatLogEntry(
                    $"{CombatLogMarkup.TimeTag(410)} [b][color=#C85360]FATAL[/color][/b] [color=#ECEFF4]Commander Vaelis[/color] [color=#C85360]slain by[/color] [color=#ECEFF4]Rift Hound[/color]",
                    IsCommanderFocus: true,
                    CombatLogCategory.Damage),
                summary,
                new KillingBlow(summary, ReplacesEarlier: true),
                Sighting: null),
            _formatter.Format(Death(LogUnits.Commander, LogUnits.Hound.Id), _names));
    }

    [Fact]
    public void ThePlayersLossIsAKillInTheDamageInkTheCommanderFilterKeeps() =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(410)} [b][color=#C85360]KILL[/color][/b] [color=#ECEFF4]Astral Railgunner[/color] [color=#636E80]by[/color] [color=#ECEFF4]Rift Hound[/color]",
                isCommanderFocus: true,
                CombatLogCategory.Damage),
            _formatter.Format(Death(LogUnits.Railgunner, LogUnits.Hound.Id), _names));

    [Fact]
    public void AnEnemysLossIsAKillInSageAndADeathWithNoKillerIsPutDownToDamageOverTime() =>
        Assert.Equal(
            $"{CombatLogMarkup.TimeTag(410)} [b][color=#5BAF86]KILL[/color][/b] [color=#ECEFF4]Rift Hound[/color] [color=#636E80]by[/color] [color=#ECEFF4]DoT[/color]",
            _formatter.Format(Death(LogUnits.Hound, killer: null), _names).Entry!.BbLine);

    private static UnitDiedEvent Death(UnitSighting victim, UnitId? killer) =>
        new(410, victim.Id, killer, victim.Faction, new HexCoord(0, 0));
}
