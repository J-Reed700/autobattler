using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>
/// Turns a finished run into what the run end shows: the backdrop, the outcome header, the commander, score &amp; telemetry,
/// the debrief, the final boss's cosmetic drop and the relics recovered.
/// </summary>
internal static class RunEndMapper
{
    /// <summary>The breach's own backdrop: the one a run that ended in the first act shows.</summary>
    public const string BreachBackdropKey = "bg_astral_breach";

    /// <summary>
    /// What the run end shows of <paramref name="run"/> and its recorded <paramref name="standing"/>. A lost run's
    /// post-mortem shows <paramref name="fatalSummary"/> (null when no killing blow was recorded) and the last entries of
    /// <paramref name="fatalLog"/>.
    /// </summary>
    public static RunEndModel Map(
        RunSnapshot run,
        string? fatalSummary,
        IReadOnlyList<string> fatalLog,
        RunStandingSnapshot standing)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(fatalLog);
        ArgumentNullException.ThrowIfNull(standing);
        bool victory = run.Phase switch
        {
            RunPhase.Victory => true,
            RunPhase.Defeat => false,
            RunPhase.MapNavigation or RunPhase.InBattle or RunPhase.BattleReward or RunPhase.ForgeCamp
                or RunPhase.VoidMarket or RunPhase.AnomalyShrine or RunPhase.ActTransition
                or RunPhase.TreasureVault or RunPhase.ArmoryRelay =>
                throw new InvalidOperationException($"Run end screen cannot map active phase {run.Phase}."),
            _ => throw new ArgumentOutOfRangeException(nameof(run), run.Phase, "Unsupported run phase.")
        };
        RunEndTone accent = victory ? RunEndTone.AccentBrass : RunEndTone.EnemyAccent;
        BreachDepthModifiers depth = BreachDepthModifiers.ForDepth(run.Settings.BreachDepth);

        return new RunEndModel(
            BackdropKey(run, victory),
            Outcome(run, victory, accent),
            Commander(run, depth),
            new RunEndTelemetryModel(Score(standing), RunEndStats.For(run, accent)),
            victory ? RunEndDebriefs.Commendation(run, depth) : RunEndDebriefs.PostMortem(run, fatalSummary, fatalLog),
            run.PhaseState.VictoryCosmeticReward,
            Relics(run.Inventory.Relics));
    }

    private static RunEndScoreModel Score(RunStandingSnapshot standing)
    {
        RunScoreSnapshot evaluated = standing.Score;
        string? rankText = standing.LeaderboardRank is int rank ? RunScoreText.RankStanding(rank) : null;
        return new RunEndScoreModel(
            standing.RunId,
            evaluated.Grade,
            RunScoreText.FormatScore(evaluated.TotalScore),
            RunScoreText.DepthMultiplierBadge(evaluated.DepthMultiplierPercent),
            rankText,
            standing.LeaderboardRank == 1,
            [.. evaluated.Feats.Select(static f => (RunScoreText.FeatName(f.Kind), RunScoreText.FeatDescription(f.Kind)))]);
    }

    private static string BackdropKey(RunSnapshot run, bool victory)
    {
        if (victory)
        {
            return run.Progress.VictoryTier == RunVictoryTier.VoidAscendant
                ? StarChartTheme.GetActBackdropKey(run.Progress.ActNumber)
                : "bg_title_citadel";
        }

        // The first act's run end is the breach's own backdrop, where the act map's is the chart's.
        return run.Progress.ActNumber == 1 ? BreachBackdropKey : StarChartTheme.GetActBackdropKey(run.Progress.ActNumber);
    }

    private static RunEndOutcomeModel Outcome(RunSnapshot run, bool victory, RunEndTone accent)
    {
        string eyebrow = string.Create(
            CultureInfo.InvariantCulture,
            $"{run.Commander.Definition.Name.ToUpperInvariant()}  ·  {BreachDepthText.Badge(run.Settings.BreachDepth)}  ·  {BattleModeText.NameCaps(run.Settings.Mode)}  ·  SEED {run.Settings.Seed}");
        (string title, string subtitle) = victory
            ? VictoryOutcomeText(run)
            : (
                "EXPEDITION TERMINATED",
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"Expedition signal lost in Act {run.Progress.ActNumber} of {run.Progress.TotalActs}. Telemetry archive sealed."));

        return new RunEndOutcomeModel(accent, eyebrow, title, subtitle);
    }

    private static (string Title, string Subtitle) VictoryOutcomeText(RunSnapshot run) => run.Progress.VictoryTier switch
    {
        RunVictoryTier.VoidAscendant => (
            "VOID DIMENSION CONQUERED · VOID ASCENDANT",
            string.Create(
                CultureInfo.InvariantCulture,
                $"Act {run.Progress.ActNumber} of {run.Progress.TotalActs} cleared. The Void Leviathan lies shattered beyond the Astral Horizon.")),
        RunVictoryTier.Mythic => (
            "MYTHIC BREACH CONQUERED",
            string.Create(
                CultureInfo.InvariantCulture,
                $"Act {run.Progress.ActNumber} of {run.Progress.TotalActs} cleared. The Mythic Colossal Sovereign lies shattered within the Breach.")),
        RunVictoryTier.Standard => (
            "BREACH CONQUERED",
            string.Create(
                CultureInfo.InvariantCulture,
                $"Act {run.Progress.ActNumber} of {run.Progress.TotalActs} cleared. The Singularity Citadel core falls silent beneath your command.")),
        RunVictoryTier.None => throw new InvalidOperationException("A victory run snapshot must carry a non-None VictoryTier."),
        _ => throw new ArgumentOutOfRangeException(nameof(run), run.Progress.VictoryTier, "Unknown run victory tier."),
    };

    private static RunEndCommanderModel Commander(RunSnapshot run, BreachDepthModifiers depth)
    {
        CommanderDefinition commander = run.Commander.Definition;
        string faction = FactionText.FullName(commander.FactionTag);
        string hull = HullReadoutText.For(run.Commander.CurrentHp, run.Commander.MaxHp);
        string meta = string.Create(
            CultureInfo.InvariantCulture,
            $"{faction}  ·  HP {hull}  ·  {BreachDepthText.Compact(depth)}  ·  {run.Progress.ElitesDefeated} ELITES SLAIN");

        return new RunEndCommanderModel(
            commander.Id,
            commander.UnitDefId,
            CommanderText.NameAndTitle(commander),
            meta);
    }

    private static RunEndRelicsModel Relics(IReadOnlyList<RelicDefinition> relics) => new(
        relics.Count == 1 ? "1 RELIC" : string.Create(CultureInfo.InvariantCulture, $"{relics.Count} RELICS"),
        [.. relics.Select(RelicCardMapper.For)]);
}
