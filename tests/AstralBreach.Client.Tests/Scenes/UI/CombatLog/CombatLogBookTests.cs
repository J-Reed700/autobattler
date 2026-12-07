using AstralBreach.Application.Commands;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.CombatLog;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Client.Tests.Scenes.UI.Battle;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.TestSupport;

namespace AstralBreach.Client.Tests.Scenes.UI.CombatLog;

public sealed class CombatLogBookTests
{
    private static readonly string Opening = CombatLogMarkup.BattleEngaged(1, 1);

    private readonly CombatLogBook _book = new();

    [Fact]
    public void ABookThatHasTakenNoLinesSaysTheCommanderHasNone()
    {
        Assert.Equal(new CombatLogDisplay(CombatLogMarkup.NothingForTheCommander, "0"), _book.Display(CombatLogFilter.All, string.Empty));
        Assert.Equal(new CombatLogDisplay(CombatLogMarkup.NothingForTheCommander, "0/0"), _book.Display(CombatLogFilter.Commander, string.Empty));
    }

    [Fact]
    public void ABattleOpensOnItsWaveWithNoBlowsToTheCommander()
    {
        BattleSnapshot battle = LogUnits.Battle();

        _book.Reset(ShippedContent.Catalog, battle with { Forecast = battle.Forecast with { CurrentWave = 2, TotalWaves = 5 } });

        Assert.Equal(new CombatLogDisplay(CombatLogMarkup.BattleEngaged(2, 5), "1"), _book.Display(CombatLogFilter.All, string.Empty));
        Assert.Equal(1, _book.LinesLogged);
        Assert.Null(_book.KillingBlowSummary);
        Assert.Empty(_book.RecentCommanderEvents);
    }

    [Fact]
    public void RecordsALineForEachEventWorthOneInTheOrderTheyCame()
    {
        Start();
        IDomainEvent crit = Crit(tick: 20);
        IDomainEvent pulse = new PulseStartedEvent(40, PulseNumber: 2);

        _book.Record(LogUnits.Battle(), [crit, new ManaChangedEvent(30, null, LogUnits.Hound.Id, 10, 20), pulse]);

        Assert.Equal(new CombatLogDisplay(string.Join("\n", Opening, LineFor(crit), LineFor(pulse)), "3"), _book.Display(CombatLogFilter.All, string.Empty));
        Assert.Equal(3, _book.LinesLogged);
    }

    [Fact]
    public void TheCommanderFilterKeepsOnlyTheCommandersLinesAndCountsThemAgainstAll()
    {
        Start();
        IDomainEvent pulse = new PulseStartedEvent(40, PulseNumber: 2);

        _book.Record(LogUnits.Battle(), [Crit(tick: 20), pulse]);

        Assert.Equal(new CombatLogDisplay(string.Join("\n", Opening, LineFor(pulse)), "2/3"), _book.Display(CombatLogFilter.Commander, string.Empty));
    }

    [Fact]
    public void CategoryFiltersAndPlainTextSearchIsolateHealsCastsAndUnitNamesWithoutMatchingBbCode()
    {
        Start();
        IDomainEvent cast = new AbilityCastEvent(20, LogUnits.Railgunner.Id, new AbilityDefId("ab_rail_pierce"), LogUnits.Hound.Id);
        IDomainEvent heal = new HealAppliedEvent(30, LogUnits.Railgunner.Id, LogUnits.Commander.Id, 24);
        IDomainEvent shield = new ShieldGainedEvent(35, LogUnits.Commander.Id, LogUnits.Railgunner.Id, 18);
        IDomainEvent crit = Crit(tick: 40);

        _book.Record(LogUnits.Battle(), [cast, heal, shield, crit]);

        Assert.Equal(new CombatLogDisplay(LineFor(cast), "1/5"), _book.Display(CombatLogFilter.Cast, string.Empty));
        Assert.Equal(new CombatLogDisplay(string.Join("\n", LineFor(heal), LineFor(shield)), "2/5"), _book.Display(CombatLogFilter.Heal, string.Empty));
        Assert.Equal(new CombatLogDisplay(LineFor(crit), "1/5"), _book.Display(CombatLogFilter.Damage, string.Empty));
        Assert.Equal(new CombatLogDisplay(LineFor(cast), "1/5"), _book.Display(CombatLogFilter.All, "hypervelocity"));
        Assert.Equal(new CombatLogDisplay(CombatLogMarkup.NothingMatching(CombatLogFilter.All, "color"), "0/5"), _book.Display(CombatLogFilter.All, "color"));
    }

    [Fact]
    public void AHitThatCostsACommanderWhoseNameDoesntSaySoHpIsAWarningTheCommanderEventsRemember()
    {
        var kaelen = new UnitSighting(new UnitId(4), "Kaelen, The Reef Symbiont", Faction.Player);
        BattleSnapshot battle = TestBattle.With(
            LogUnits.OnField(kaelen, new HexCoord(0, 0)).AsClass(UnitClass.Commander),
            LogUnits.OnField(LogUnits.Hound, new HexCoord(5, 0)));
        _book.Reset(ShippedContent.Catalog, battle);

        _book.Record(battle, [new DamageDealtEvent(406, LogUnits.Hound.Id, kaelen.Id, new HexCoord(0, 0), new LandedDamage(9, 0, 9, DamageType.Kinetic, DamageOrigin.Attack, false, false))]);

        string warning = $"{CombatLogMarkup.TimeTag(406)} [b][color=#C85360]WARN[/color][/b] [color=#ECEFF4]Rift Hound[/color] [color=#636E80]→[/color] [color=#ECEFF4]Kaelen, The Reef Symbiont[/color]: [color=#C85360]-9 HP[/color]";
        Assert.Equal(new CombatLogDisplay(string.Join("\n", Opening, warning), "2/2"), _book.Display(CombatLogFilter.Commander, string.Empty));
        Assert.Equal([$"{CombatLogMarkup.Stamp(406)} Rift Hound hit Kaelen, The Reef Symbiont for 9 HP (Kinetic)"], _book.RecentCommanderEvents);
    }

    [Fact]
    public void KeepsOnlyTheLatest240LinesButCountsEveryLineItTook()
    {
        Start();

        _book.Record(LogUnits.Battle(), [.. Enumerable.Range(1, 240).Select(Crit)]);

        CombatLogDisplay display = _book.Display(CombatLogFilter.All, string.Empty);
        Assert.Equal("240", display.Count);
        Assert.StartsWith(LineFor(Crit(1)) + "\n", display.Text, StringComparison.Ordinal);
        Assert.Equal(241, _book.LinesLogged);
        // With the opening line gone, nothing is left for the commander.
        Assert.Equal(new CombatLogDisplay(CombatLogMarkup.NothingForTheCommander, "0/240"), _book.Display(CombatLogFilter.Commander, string.Empty));
    }

    [Fact]
    public void RemembersOnlyTheLatest12BlowsToTheCommander()
    {
        Start();
        IDomainEvent[] blows = [.. Enumerable.Range(1, 13).Select(tick => new CommanderDamagedEvent(tick, LogUnits.Commander.Id, HpDamage: 1, RemainingHp: 80 - tick))];

        _book.Record(LogUnits.Battle(), blows);

        Assert.Equal<string>([.. blows.Skip(1).Select(SummaryOf)], _book.RecentCommanderEvents);
    }

    [Fact]
    public void TheCommandersDeathTakesTheKillingBlowFromTheLossThatLeftItWithNoHp()
    {
        Start();
        IDomainEvent firstLoss = new CommanderDamagedEvent(400, LogUnits.Commander.Id, HpDamage: 41, RemainingHp: 0);
        IDomainEvent death = new UnitDiedEvent(402, LogUnits.Commander.Id, LogUnits.Hound.Id, Faction.Player, new HexCoord(0, 0));

        _book.Record(LogUnits.Battle(), [firstLoss, new CommanderDamagedEvent(401, LogUnits.Commander.Id, HpDamage: 5, RemainingHp: -5)]);
        Assert.Equal(SummaryOf(firstLoss), _book.KillingBlowSummary);

        _book.Record(LogUnits.Battle(), [death, new CommanderDamagedEvent(403, LogUnits.Commander.Id, HpDamage: 1, RemainingHp: -6)]);
        Assert.Equal(SummaryOf(death), _book.KillingBlowSummary);
    }

    [Fact]
    public void ADeployedUnitGoesByItsDefinitionsNameFromThenOn()
    {
        Start();
        var frozen = new StatusAppliedEvent(30, null, new UnitId(9), StatusType.Stasis, StacksAdded: 1, TriggeredFreeze: true);

        _book.Record(LogUnits.Battle(), [new UnitDeployedEvent(20, new UnitId(9), new UnitDefId("railgunner"), Faction.Enemy, new HexCoord(4, 0))]);
        _book.Record(LogUnits.Battle(), [frozen]);

        Assert.EndsWith("[color=#ECEFF4]Astral Railgunner[/color] [color=#7CB5D1]frozen[/color]", _book.Display(CombatLogFilter.All, string.Empty).Text, StringComparison.Ordinal);
    }

    [Fact]
    public void ANewBattleForgetsTheLastOnesLinesBlowsAndUnits()
    {
        Start();
        _book.Record(LogUnits.Battle(), [Crit(tick: 20), new CommanderDamagedEvent(400, LogUnits.Commander.Id, HpDamage: 41, RemainingHp: 0)]);

        _book.Reset(ShippedContent.Catalog, TestBattle.With());

        Assert.Null(_book.KillingBlowSummary);
        Assert.Empty(_book.RecentCommanderEvents);
        Assert.Equal("1", _book.Display(CombatLogFilter.All, string.Empty).Count);
        Assert.Throws<KeyNotFoundException>(
            () => _book.Record(TestBattle.With(), [new StatusAppliedEvent(30, null, LogUnits.Hound.Id, StatusType.Stasis, StacksAdded: 1, TriggeredFreeze: true)]));
    }

    [Fact]
    public void ABookNotYetResetForABattleRefusesEvents() =>
        Assert.Throws<InvalidOperationException>(() => _book.Record(LogUnits.Battle(), [Crit(tick: 20)]));

    [Fact]
    public void EventsThatWriteNoLineLeaveTheLinesTakenAsTheyWere()
    {
        Start();

        _book.Record(LogUnits.Battle(), [new ManaChangedEvent(20, null, LogUnits.Hound.Id, 10, 20), new AttackExecutedEvent(20, LogUnits.Hound.Id, LogUnits.Railgunner.Id, 4, IsCritical: false)]);

        Assert.Equal(1, _book.LinesLogged);
    }

    // Every unit enters a battle through a deployment event or stands on a snapshot, so a whole fought battle's events
    // name only units the log has seen.
    [Fact]
    public void EveryEventOfAFoughtBattleNamesAUnitTheLogHasSeen()
    {
        IContentCatalog catalog = ShippedContent.Catalog;
        BattleSession battle = TestRuns.InBattle(catalog).ActiveBattle ?? throw new InvalidOperationException("The run has no battle.");
        _ = battle.DrainVisualEvents();
        _book.Reset(catalog, battle.GetSnapshot());

        for (int step = 0; battle.GetSnapshot().Flow.Outcome == BattleOutcome.InProgress && step < 400; step++)
        {
            CommandResult result = battle.GetSnapshot().Flow.Phase == BattlePhase.ClashPulse
                ? battle.Execute(new AdvanceTicksCommand(20))
                : battle.Execute(new StartClashPulseCommand());
            Assert.True(result.Succeeded, result.Error.ToString());
            _book.Record(battle.GetSnapshot(), battle.DrainVisualEvents());
        }

        Assert.NotEqual(BattleOutcome.InProgress, battle.GetSnapshot().Flow.Outcome);
        Assert.True(_book.LinesLogged > 1);
    }

    private static IDomainEvent Crit(int tick) => new AttackExecutedEvent(tick, LogUnits.Railgunner.Id, LogUnits.Hound.Id, 14, IsCritical: true);

    private static string LineFor(IDomainEvent ev) => new CombatLogFormatters().Format(ev, LogUnits.Roster()).Entry!.BbLine;

    private static string SummaryOf(IDomainEvent ev) => new CombatLogFormatters().Format(ev, LogUnits.Roster()).CommanderSummary!;

    private void Start() => _book.Reset(ShippedContent.Catalog, LogUnits.Battle());
}
