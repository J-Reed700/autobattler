using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// Every event the board shows, made by the scenario and fed to it the way a refresh feeds a battle's events, batch by
/// batch over the showcase units, each watched until its effects end; then a rebind with a reset while effects live.
/// </summary>
internal sealed class BoardEffects
{
    // More hits than the board keeps effects or sparks for at once, so the oldest give way.
    private const int HitsPastTheCaps = 66;

    private readonly BoardStage _stage;

    public BoardEffects(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        var showcase = new BoardShowcase(_stage.Catalog, _stage.Snapshot);
        _stage.Bind(showcase.Snapshot);
        yield return GoldenCue.Checkpoint("showcase units beside the battle's");

        var combat = new BoardCombatEvents(showcase);
        var units = new BoardUnitEvents(showcase);
        var weapons = new BoardWeaponEvents(showcase);
        foreach (GoldenCue cue in Batches(showcase.Snapshot, combat, units, weapons).SelectMany(batch => Watch(batch.Label, batch.Snapshot, batch.Events)))
        {
            yield return cue;
        }

        // A refresh with a reset drops every effect still alive, rings included, as starting a battle does.
        _stage.Show(showcase.Snapshot, [.. combat.MoreHitsThanTheBoardKeeps(HitsPastTheCaps), .. units.AbilityCasts()]);
        yield return GoldenCue.Checkpoint($"{HitsPastTheCaps} hits and the ability casts at once, more than the board keeps effects for");
        _stage.Refresh(resetActors: true);
        yield return GoldenCue.Checkpoint("rebound to the battle with a reset while effects lived");
    }

    private static IEnumerable<(string Label, BattleSnapshot Snapshot, IReadOnlyList<IDomainEvent> Events)> Batches(
        BattleSnapshot showcase,
        BoardCombatEvents combat,
        BoardUnitEvents units,
        BoardWeaponEvents weapons)
    {
        yield return ("deployments", showcase, combat.Deployments());
        yield return ("attacks", showcase, combat.Attacks());
        yield return ("ranged attacks from every weapon profile", showcase, weapons.RangedAttacks());
        yield return ("ranged casts from every weapon profile", showcase, weapons.RangedCasts());
        yield return ("damage", showcase, combat.Damage());
        yield return ("a critical hit and shields", showcase, combat.CritsAndShields());
        yield return ("shields and heals", showcase, units.ShieldsAndHeals());
        yield return ("ability casts", showcase, units.AbilityCasts());
        yield return ("statuses", showcase, units.Statuses());
        yield return ("blinks", showcase, units.Blinks());
        yield return ("promotions", showcase, units.Promotions());
        yield return ("deaths", units.WithoutTheOracle(), units.Deaths());
        yield return ("the polarity shifted to Solar", showcase, BoardUnitEvents.PolarityShift(BattlePolarity.Solar));
        yield return ("the polarity shifted to Umbral", showcase, BoardUnitEvents.PolarityShift(BattlePolarity.Umbral));
    }

    private IEnumerable<GoldenCue> Watch(string label, BattleSnapshot snapshot, IReadOnlyList<IDomainEvent> events)
    {
        _stage.Show(snapshot, events);
        return BoardWatch.UntilEffectsEnd($"synthesized {label}", _stage.Board);
    }
}
