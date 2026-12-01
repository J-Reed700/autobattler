using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Diagnostics.Goldens.Widgets;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.CombatLog;

/// <summary>
/// The log's scenario: filtered before it has a line, given events before any battle opens it, then three seeded
/// battles in turn, the first after a run of synthesized batches, the second opened and fought a pulse under the
/// commander filter, then system notes and clicks on its title and text.
/// </summary>
internal sealed class CombatLogScenario
{
    private readonly CombatLogStage _stage;
    private readonly CombatLogClicks _clicks;
    private readonly CombatLogFight _vaelis;
    private readonly CombatLogFight _boss;
    private readonly CombatLogFight _kaelen;

    public CombatLogScenario(CombatLogStage stage)
    {
        _stage = stage;
        _clicks = new CombatLogClicks(stage);
        _vaelis = new CombatLogFight(stage, CombatLogBattles.VaelisOverrun(stage.Catalog), "Vaelis overrun");
        _boss = new CombatLogFight(stage, CombatLogBattles.BossBeaten(stage.Catalog), "boss beaten");
        _kaelen = new CombatLogFight(stage, CombatLogBattles.KaelenOverrun(stage.Catalog), "Kaelen overrun");
    }

    public IEnumerable<GoldenCue> Play() => WidgetCues.InTurn(
        Built,
        () => _clicks.Filter("CMD", "before any battle"),
        () => _clicks.Filter("ALL", "before any battle"),
        BeforeAnyBattle,
        _vaelis.Opened,
        Synthesized,
        () => _clicks.Filter("CMD", "over the synthesized events"),
        () => _clicks.Filter("ALL", "over the synthesized events"),
        () => _vaelis.ToTheEnd(playingCards: false),
        () => _clicks.Filter("CMD", "after the overrun"),
        _boss.Opened,
        () => _boss.Pulses(1, playingCards: true),
        () => _clicks.Filter("ALL", "a pulse into the boss fight"),
        () => _boss.ToTheEnd(playingCards: true),
        _kaelen.Opened,
        () => _kaelen.ToTheEnd(playingCards: false),
        () => _clicks.Filter("CMD", "after Kaelen's overrun"),
        () => _clicks.Filter("CMD", "again, with it on"),
        () => _clicks.Filter("ALL", "after Kaelen's overrun"),
        Notes,
        _clicks.Title,
        _clicks.Text);

    private static UnitId Commander(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units.Single(u => u.Faction == Faction.Player && u.Profile.UnitClass == UnitClass.Commander).Id;

    private static UnitId FirstEnemy(BattleSnapshot snapshot) =>
        snapshot.Battlefield.Units.First(u => u.Faction == Faction.Enemy).Id;

    private static IEnumerable<GoldenCue> Built()
    {
        yield return GoldenCue.Checkpoint("built in the dock, before any battle");
    }

    // Before any battle opens the log it has no catalog. An empty batch still teaches it the units on the field, so
    // the next batch, whose snapshot shows none, names them all the same.
    private IEnumerable<GoldenCue> BeforeAnyBattle()
    {
        BattleSnapshot snapshot = _vaelis.Snapshot;
        _stage.Log.RecordEvents(snapshot, []);
        yield return GoldenCue.Checkpoint("an empty batch, before any battle");
        BattleSnapshot fieldless = snapshot with { Battlefield = snapshot.Battlefield with { Units = [] } };
        _stage.Log.RecordEvents(fieldless, new CombatLogBatches(Commander(snapshot)).BeforeACatalog(FirstEnemy(snapshot)));
        yield return GoldenCue.Checkpoint("events before any battle, with no catalog and a snapshot showing no units");
    }

    private IEnumerable<GoldenCue> Synthesized()
    {
        BattleSnapshot snapshot = _vaelis.Snapshot;
        foreach ((string label, IReadOnlyList<IDomainEvent> events) in new CombatLogBatches(Commander(snapshot)).All())
        {
            _stage.Log.RecordEvents(snapshot, events);
            yield return GoldenCue.Checkpoint($"synthesized, {label}");
        }
    }

    private IEnumerable<GoldenCue> Notes()
    {
        _stage.Log.AppendSystemNote("Reinforcements inbound");
        yield return GoldenCue.Checkpoint("a system note");
        _stage.Log.AppendSystemNote("   ");
        yield return GoldenCue.Checkpoint("a blank system note");
        _stage.Log.AppendSystemNote("Relay [ALPHA] online");
        yield return GoldenCue.Checkpoint("a system note with a bracket");
    }
}
