using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Scenes.UI.CombatLog.Formatters;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog.Formatters;

public sealed class DamageDealtFormatterTests
{
    private readonly DamageDealtFormatter _formatter = new();
    private readonly CombatLogRoster _names = LogUnits.Roster();

    [Fact]
    public void AHitThatCostsTheCommanderHpIsAWarningTheCommanderEventsRemember() =>
        Assert.Equal(
            new LoggedEvent(
                new CombatLogEntry(
                    $"{CombatLogMarkup.TimeTag(406)} [b][color=#C85360]WARN[/color][/b] [color=#ECEFF4]Rift Hound[/color] [color=#636E80]→[/color] [color=#ECEFF4]Commander Vaelis[/color]: [color=#7CB5D1]-6 shd[/color] [color=#C85360]-9 HP[/color]",
                    IsCommanderFocus: true,
                    CombatLogCategory.Damage),
                $"{CombatLogMarkup.Stamp(406)} Rift Hound hit Commander Vaelis for 15 (6 shd, 9 HP) (Kinetic)",
                KillingBlow: null,
                Sighting: null),
            _formatter.Format(Hit(LogUnits.Hound.Id, LogUnits.Commander, Landed(shield: 6, hp: 9)), _names));

    [Fact]
    public void ASmallBasicHitTheCommandersShieldTakesWholeShowsNothing() =>
        Assert.Same(LoggedEvent.Nothing, _formatter.Format(Hit(LogUnits.Hound.Id, LogUnits.Commander, Landed(shield: 6, hp: 0)), _names));

    [Fact]
    public void ASmallBasicHitOnThePlayersUnitShowsNothing() =>
        Assert.Same(LoggedEvent.Nothing, _formatter.Format(Hit(LogUnits.Hound.Id, LogUnits.Railgunner, Landed(shield: 0, hp: 7)), _names));

    [Theory]
    [InlineData(8, false)]
    [InlineData(3, true)]
    public void AHeavyHitOrAnAbilitysHitOnThePlayersUnitIsAPlainLine(int hp, bool isAbilityDamage) =>
        Assert.Equal(
            LoggedEvent.Line(
                $"{CombatLogMarkup.TimeTag(406)} [color=#ECEFF4]Rift Hound[/color] [color=#636E80]→[/color] [color=#ECEFF4]Astral Railgunner[/color]: [color=#C85360]-{hp} HP[/color]",
                isCommanderFocus: false,
                CombatLogCategory.Damage),
            _formatter.Format(Hit(LogUnits.Hound.Id, LogUnits.Railgunner, Landed(shield: 0, hp) with { Origin = isAbilityDamage ? DamageOrigin.Ability : DamageOrigin.Attack }), _names));

    [Fact]
    public void AnyHitOnAnEnemyIsAPlainLine() =>
        Assert.Equal(
            $"{CombatLogMarkup.TimeTag(406)} [color=#ECEFF4]Astral Railgunner[/color] [color=#636E80]→[/color] [color=#ECEFF4]Rift Hound[/color]: [color=#C85360]-1 HP[/color]",
            _formatter.Format(Hit(LogUnits.Railgunner.Id, LogUnits.Hound, Landed(shield: 0, hp: 1)), _names).Entry!.BbLine);

    [Fact]
    public void AHitWithNoSourceIsAHazards() =>
        Assert.Equal(
            $"{CombatLogMarkup.Stamp(406)} Hazard hit Commander Vaelis for 9 HP (Kinetic)",
            _formatter.Format(Hit(source: null, LogUnits.Commander, Landed(shield: 0, hp: 9)), _names).CommanderSummary);

    private static DamageDealtEvent Hit(UnitId? source, UnitSighting target, LandedDamage damage) =>
        new(406, source, target.Id, new HexCoord(0, 0), damage);

    private static LandedDamage Landed(int shield, int hp) =>
        new(shield + hp, shield, hp, DamageType.Kinetic, DamageOrigin.Attack, false, false);
}
