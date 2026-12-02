using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// Turns a finished run into what the run end shows: the backdrop, the outcome header, the commander, the telemetry,
/// the debrief, the final boss's cosmetic drop and the relics recovered.
/// </summary>
internal static class RunEndMapper
{
    /// <summary>
    /// The breach's own backdrop: the run end's before it is given a run, that of a run ended in the first act, and the
    /// one shown in place of art that isn't loaded.
    /// </summary>
    public const string BreachBackdropKey = "bg_astral_breach";

    /// <summary>
    /// What the run end shows of <paramref name="run"/>. A lost run's post-mortem shows <paramref name="fatalSummary"/>
    /// (null when no killing blow was recorded) and the last entries of <paramref name="fatalLog"/>.
    /// </summary>
    public static RunEndModel Map(RunSnapshot run, string? fatalSummary, IReadOnlyList<string> fatalLog)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(fatalLog);
        bool victory = run.Phase == RunPhase.Victory;
        RunEndTone accent = victory ? RunEndTone.AccentBrass : RunEndTone.EnemyAccent;
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(run.Settings.BreachDepth);

        return new RunEndModel(
            BackdropKey(run, victory),
            Outcome(run, victory, accent),
            Commander(run, depth),
            RunEndStats.For(run, accent),
            victory ? RunEndDebriefs.Commendation(run, depth) : RunEndDebriefs.PostMortem(run, fatalSummary, fatalLog),
            run.PhaseState.VictoryCosmeticReward,
            Relics(run.Inventory.Relics));
    }

    private static string BackdropKey(RunSnapshot run, bool victory)
    {
        if (victory)
        {
            return "bg_title_citadel";
        }

        return run.Progress.ActNumber switch
        {
            >= 3 => "bg_act3_singularity",
            2 => "bg_act2_forge_spire",
            _ => BreachBackdropKey
        };
    }

    private static RunEndOutcomeModel Outcome(RunSnapshot run, bool victory, RunEndTone accent)
    {
        string modeLabel = run.Settings.Mode == BattleModeKind.TacticalClash ? "TACTICAL CLASH" : "REAL-TIME BLITZ";
        string eyebrow = string.Create(
            CultureInfo.InvariantCulture,
            $"{run.Commander.Definition.Name.ToUpperInvariant()}  ·  DEPTH {run.Settings.BreachDepth}  ·  {modeLabel}  ·  SEED {run.Settings.Seed}");
        string subtitle = victory
            ? string.Create(
                CultureInfo.InvariantCulture,
                $"Act {run.Progress.ActNumber} of {run.Progress.TotalActs} cleared. The Singularity Citadel core falls silent beneath your command.")
            : string.Create(
                CultureInfo.InvariantCulture,
                $"Expedition signal lost in Act {run.Progress.ActNumber} of {run.Progress.TotalActs}. Telemetry archive sealed.");

        return new RunEndOutcomeModel(accent, eyebrow, victory ? "BREACH CONQUERED" : "EXPEDITION TERMINATED", subtitle);
    }

    private static RunEndCommanderModel Commander(RunSnapshot run, BreachDepthModifiers depth)
    {
        CommanderDefinition commander = run.Commander.Definition;
        string faction = AstralPalette.FormatFactionLabel(commander.FactionTag);
        string hull = HullReadoutText.For(run.Commander.CurrentHp, run.Commander.MaxHp);
        string meta = string.Create(
            CultureInfo.InvariantCulture,
            $"{faction}  ·  HP {hull}  ·  D{run.Settings.BreachDepth} {depth.Title.ToUpperInvariant()}  ·  {run.Progress.ElitesDefeated} ELITES SLAIN");

        return new RunEndCommanderModel(
            commander.Id,
            commander.UnitDefId,
            NameInitialText.For(commander.Name),
            $"{commander.Name}  —  {commander.Title}",
            meta);
    }

    private static RunEndRelicsModel Relics(IReadOnlyList<RelicDefinition> relics) => new(
        relics.Count == 1 ? "1 RELIC" : string.Create(CultureInfo.InvariantCulture, $"{relics.Count} RELICS"),
        [.. relics.Select(Relic)]);

    private static RunEndRelicModel Relic(RelicDefinition relic) => new(
        relic.Rarity,
        relic.Name,
        BadgeText.For(relic.Rarity),
        relic.Description,
        $"{relic.Name} [{relic.Rarity}]\n{relic.Description}");
}
