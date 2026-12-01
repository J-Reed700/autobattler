using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The run end's debrief block: a won run's commendation, or a lost run's post-mortem.</summary>
internal static class RunEndDebriefs
{
    // How many of the fatal log's last entries the post-mortem lists.
    private const int FatalLogEntriesShown = 6;

    /// <summary>A won run's commendation, and the rules the breach depth put in force, if any.</summary>
    public static RunEndDebriefModel Commendation(RunSnapshot run, BreachDepthModifiers depth)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(depth);
        string hull = HullReadoutText.For(run.Commander.CurrentHp, run.Commander.MaxHp);
        string commendation =
            string.Create(
                CultureInfo.InvariantCulture,
                $"Commander {run.Commander.Definition.Name} completed all {run.Progress.TotalActs} sectors at Breach Depth {run.Settings.BreachDepth} ({depth.Title}), ") +
            string.Create(
                CultureInfo.InvariantCulture,
                $"surviving with {hull} HP across {run.Progress.BattlesWon} engagements and {run.Progress.ElitesDefeated} elite eliminations.");
        string? rules = depth.ActiveRuleSummaries.Count > 0
            ? $"Active Depth Modifiers: {string.Join(" ", depth.ActiveRuleSummaries)}"
            : null;

        return new RunEndDebriefModel(true, "EXPEDITION COMMENDATION  ·  OPERATION COMPLETE", commendation, rules);
    }

    /// <summary>
    /// A lost run's post-mortem: <paramref name="fatalSummary"/>, or where the commander fell when it is blank, and the
    /// last entries of <paramref name="fatalLog"/>, if any.
    /// </summary>
    public static RunEndDebriefModel PostMortem(RunSnapshot run, string? fatalSummary, IReadOnlyList<string> fatalLog)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(fatalLog);
        string summary = !string.IsNullOrWhiteSpace(fatalSummary)
            ? fatalSummary
            : string.Create(
                CultureInfo.InvariantCulture,
                $"Commander fell during Act {run.Progress.ActNumber} of {run.Progress.TotalActs}. Telemetry archive sealed.");
        string? events = fatalLog.Count > 0
            ? string.Join("\n", fatalLog.TakeLast(FatalLogEntriesShown).Select(entry => $"— {entry}"))
            : null;

        return new RunEndDebriefModel(false, "POST-MORTEM DEBRIEF  ·  FINAL COMBAT LOG", summary, events);
    }
}
