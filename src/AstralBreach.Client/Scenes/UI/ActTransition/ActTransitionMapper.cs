using System.Globalization;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>
/// Turns the run's pending act transition into what the act transition shows: the chapter header for the act completed
/// and the act ahead, the sanctum vault's boss relics, the boss's cosmetic drop, and the run's readiness for the next act.
/// </summary>
internal static class ActTransitionMapper
{
    /// <summary>What the act transition shows of <paramref name="run"/>.</summary>
    /// <exception cref="InvalidOperationException">The run has no pending act transition.</exception>
    /// <exception cref="KeyNotFoundException">The sanctum vault offers a relic the catalog lacks.</exception>
    public static ActTransitionModel Map(RunSnapshot run, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(catalog);
        ActTransitionSnapshot transition = run.PhaseState.PendingActTransition ?? throw new InvalidOperationException(
            $"The act transition screen needs a pending act transition, but the run is in {run.Phase}.");

        return new ActTransitionModel(
            StarChartTheme.GetActBackdropKey(transition.NextActNumber),
            Header(transition, run.Progress.TotalActs),
            Vault(transition, catalog),
            transition.CosmeticReward,
            run.Commander.Definition.Id,
            Readiness(run, transition.Awards, catalog),
            transition.Threshold);
    }

    /// <summary>The chapter header for <paramref name="transition"/> in a run of <paramref name="totalActs"/> acts.</summary>
    /// <exception cref="ArgumentOutOfRangeException">The transition follows an act with no next act.</exception>
    public static TransitionHeaderModel Header(ActTransitionSnapshot transition, int totalActs)
    {
        ArgumentNullException.ThrowIfNull(transition);
        int nextAct = transition.NextActNumber;
        string numeral = CompletedActNumeral(transition);
        (string eyebrow, string tail) = transition.Threshold.Kind switch
        {
            ActTransitionKind.Standard => (
                $"ACT {numeral} COMPLETE  ·  SECTOR BREACHED",
                "Systems repaired and tactical manifest synchronized for descent."),
            ActTransitionKind.BreachThreshold => (
                $"ACT {numeral} COMPLETE  ·  BREACH THRESHOLD",
                "Extract now to claim standard victory, or descend into the Mythic Breach."),
            ActTransitionKind.VoidPortal => (
                $"ACT {numeral} CONQUERED  ·  VOID PORTAL OPENED",
                "BEYOND THE ASTRAL BREACH — STEP INTO THE VOID DIMENSION"),
            _ => throw new ArgumentOutOfRangeException(nameof(transition), transition.Threshold.Kind, "Unknown act transition kind.")
        };
        return new TransitionHeaderModel(
            eyebrow,
            StarChartTheme.GetActTitle(nextAct),
            string.Create(CultureInfo.InvariantCulture, $"Act {nextAct} of {totalActs} — {StarChartTheme.GetActSubtitle(nextAct)}. ") + tail);
    }

    /// <summary>The sanctum vault of <paramref name="transition"/>.</summary>
    /// <exception cref="KeyNotFoundException">The vault offers a relic the catalog lacks.</exception>
    public static TransitionVaultModel Vault(ActTransitionSnapshot transition, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(transition);
        ArgumentNullException.ThrowIfNull(catalog);
        bool anyClaimed = transition.ClaimedRelicId.HasValue;
        bool depleted = transition.RelicChoices.Count == 0;
        string status = depleted
            ? "SANCTUM ARMORY  ·  VAULT DEPLETED"
            : anyClaimed
                ? "SANCTUM ARMORY  ·  BOSS RELIC ACQUIRED"
                : "SANCTUM ARMORY  ·  SELECT ONE BOSS RELIC";

        IReadOnlyList<RelicDossierModel> dossiers =
            [.. transition.RelicChoices.Select(relicId => Dossier(catalog.GetRelic(relicId), transition.ClaimedRelicId))];

        return new TransitionVaultModel(status, anyClaimed ? TransitionTone.HpGreen : TransitionTone.TextSecondary, depleted, dossiers);
    }

    /// <summary>The dossier of <paramref name="relic"/> in a vault whose claimed relic is <paramref name="claimedRelicId"/>, if any.</summary>
    public static RelicDossierModel Dossier(RelicDefinition relic, RelicDefId? claimedRelicId)
    {
        ArgumentNullException.ThrowIfNull(relic);
        RelicDossierState state = claimedRelicId is not RelicDefId claimed
            ? RelicDossierState.Offered
            : claimed == relic.Id ? RelicDossierState.Claimed : RelicDossierState.Unavailable;
        return new RelicDossierModel(
            relic.Id,
            RelicText.RarityLine(relic.Rarity),
            relic.Name,
            relic.Description,
            relic.ArtKind ?? throw new InvalidOperationException($"Relic '{relic.Id.Value}' has no art kind."),
            state);
    }

    /// <summary>The run's readiness for the next act, after the transition's <paramref name="awards"/>.</summary>
    public static TransitionReadinessModel Readiness(RunSnapshot run, ActTransitionAwardsSnapshot awards, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(awards);
        ArgumentNullException.ThrowIfNull(catalog);
        RunCommanderSnapshot commander = run.Commander;
        string hull = HullReadoutText.For(commander.CurrentHp, commander.MaxHp);
        int salvage = run.Inventory.Salvage;
        int depth = run.Settings.BreachDepth;
        return new TransitionReadinessModel(
            awards.MaxHpBonus > 0
                ? string.Create(CultureInfo.InvariantCulture, $"{hull}  (+{awards.HpRestored} HP, +{awards.MaxHpBonus} MAX)")
                : string.Create(CultureInfo.InvariantCulture, $"{hull}  (+{awards.HpRestored} REPAIRED)"),
            HullColor.IsLow(commander.CurrentHp, commander.MaxHp) ? TransitionTone.EnemyAccent : TransitionTone.HpGreen,
            awards.SalvageAwarded > 0
                ? $"{SalvageAmountText.For(salvage)}  ({SalvageAmountText.Delta(awards.SalvageAwarded)})"
                : SalvageAmountText.For(salvage),
            string.Create(CultureInfo.InvariantCulture, $"{run.Inventory.Deck.Count} CARDS"),
            BreachDepthText.Compact(BreachDepthModifiers.ForDepth(depth)),
            awards.AwakenedBounty is { } bounty ? BountyPaid(bounty, catalog) : null);
    }

    // An awakened boss's bounty is a relic, or the Salvage paid in its place once the run owns every relic.
    private static string BountyPaid(AwakenedBountySnapshot bounty, IContentCatalog catalog) =>
        bounty.RelicId is { } relicId ? catalog.GetRelic(relicId).Name : SalvageAmountText.Delta(bounty.Salvage);

    // The act the transition follows, in Roman numerals. Acts I–IV can transition onward; Act V ends the run.
    private static string CompletedActNumeral(ActTransitionSnapshot transition) => transition.CompletedActNumber switch
    {
        1 => "I",
        2 => "II",
        3 => "III",
        4 => "IV",
        int act => throw new ArgumentOutOfRangeException(nameof(transition), act, "Only the first four acts end in an act transition."),
    };
}
