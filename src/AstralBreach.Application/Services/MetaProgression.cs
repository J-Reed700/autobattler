using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// The player's progress across runs: their run history, Breach Leaderboard records, and Hero cosmetics. Every change is saved as
/// it happens.
/// </summary>
public sealed class MetaProgression
{
    private readonly IMetaRepository _repository;
    private readonly IContentCatalog _catalog;
    private MetaProfile _profile;
    private MetaSnapshot _snapshot;

    private MetaProgression(IMetaRepository repository, IContentCatalog catalog, MetaProfile profile)
    {
        _repository = repository;
        _catalog = catalog;
        _profile = profile;
        _snapshot = MetaSnapshotBuilder.Build(profile, catalog);
    }

    /// <summary>
    /// Loads the player's saved progress, checked against <paramref name="catalog"/>. When the save exists but can't be
    /// used, the repository sets it aside, where the player's first change can't replace it, and the player starts afresh.
    /// </summary>
    public static MetaProgressionLoad Load(IMetaRepository repository, IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(repository);
        ArgumentNullException.ThrowIfNull(catalog);
        SaveLoadResult<MetaProfile> saved = repository.Load(catalog);
        var progression = new MetaProgression(repository, catalog, saved.Value ?? MetaProfile.Empty);
        return new MetaProgressionLoad(progression, saved.Status, saved.Diagnostic);
    }

    /// <summary>
    /// Progress that starts empty and is never saved: the player owns nothing yet, and every change lasts only as long as
    /// the progression. A run played apart from the player, such as a client golden's, can't touch their profile with it.
    /// </summary>
    public static MetaProgression Unsaved(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return new MetaProgression(new UnsavedMetaRepository(), catalog, MetaProfile.Empty);
    }

    /// <summary>
    /// Builds an unsaved progression by recording and validating every run in <paramref name="runs"/> through the Domain's
    /// rules, so fixtures and tests share one authoritative pipeline for scores, rankings, standings, and career records.
    /// </summary>
    /// <exception cref="UnreachableStateException">An input run breaks a <see cref="MetaProfile"/> rule.</exception>
    /// <exception cref="Domain.Content.UnknownContentException">An input run references content absent from <paramref name="catalog"/>.</exception>
    public static MetaProgression UnsavedFromRuns(IContentCatalog catalog, IEnumerable<RecordedRunInput> runs)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        ArgumentNullException.ThrowIfNull(runs);

        MetaProfile profile = MetaProfile.Empty;
        foreach (RecordedRunInput run in runs)
        {
            ArgumentNullException.ThrowIfNull(run);
            RunHistoryEntry entry = ToEntry(run);
            profile = profile.RecordRun(entry, catalog);
        }

        MetaProfile validated = MetaProfile.Restore(
            profile.Career,
            profile.RecordedRuns,
            profile.UnlockedCosmeticIds,
            profile.EquippedCosmeticsByCommander,
            catalog);
        return new MetaProgression(new UnsavedMetaRepository(), catalog, validated);
    }

    public MetaSnapshot GetSnapshot() => _snapshot;

    /// <summary>Returns the stored score and overall leaderboard rank of recorded run <paramref name="runId"/>.</summary>
    /// <exception cref="KeyNotFoundException"><paramref name="runId"/> is not currently recorded in this profile.</exception>
    public RunStandingSnapshot StandingOf(RunId runId)
    {
        RunHistoryEntry entry = _profile.GetRecordedRun(runId);
        return new RunStandingSnapshot(runId, RunScoreSnapshotMapper.ToSnapshot(entry.Score), _profile.RankOf(runId));
    }

    /// <summary>
    /// Adds the cosmetic the run's last won fight dropped to the player's collection: the one place the game unlocks a
    /// cosmetic. Completing the battle collects it (<see cref="BattleCompleter"/>), and so does continuing the saved run
    /// (<see cref="SavedRunResumer"/>), because the run is saved before the profile; the final victory leaves no saved
    /// run, so only its completion collects its drop. A drop the player owns already, or a run showing none, changes and
    /// saves nothing.
    /// </summary>
    internal void CollectDrop(RunSession run)
    {
        ArgumentNullException.ThrowIfNull(run);
        if (run.CosmeticDrop is { } drop)
        {
            UnlockCosmetic(drop);
        }
    }

    /// <summary>
    /// Adds the cosmetic to the player's collection; a cosmetic they own already changes nothing.
    /// </summary>
    internal void UnlockCosmetic(CosmeticDefId cosmeticId) => Apply(_profile.UnlockCosmetic(cosmeticId));

    /// <summary>
    /// Dresses the commander in the cosmetic, in the slot the catalog says it is made for. Putting on what the commander
    /// wears already changes nothing.
    /// </summary>
    /// <exception cref="KeyNotFoundException">The catalog doesn't define the cosmetic.</exception>
    /// <exception cref="InvalidOperationException">The player hasn't unlocked the cosmetic.</exception>
    public void EquipCosmetic(CommanderDefId commanderId, CosmeticDefId cosmeticId) =>
        Apply(_profile.EquipCosmetic(commanderId, _catalog.GetCosmetic(cosmeticId)));

    /// <summary>Empties the commander's slot; an empty slot changes nothing.</summary>
    public void ClearCosmetic(CommanderDefId commanderId, CosmeticSlot slot) =>
        Apply(_profile.ClearCosmetic(commanderId, slot));

    /// <summary>
    /// Returns the prestige-mastery cosmetics <paramref name="session"/> would newly unlock for the player right now,
    /// without modifying the profile. Call before <see cref="RecordFinishedRun"/>.
    /// </summary>
    /// <exception cref="ArgumentException">The run has not ended in victory or defeat.</exception>
    public IReadOnlyList<CosmeticDefId> EarnedMasteryUnlocks(RunSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        RunHistoryEntry entry = session.ToHistoryEntry(DateTimeOffset.UnixEpoch);
        return _profile.HasRecordedRun(entry.Identity.RunId)
            ? []
            : MetaCosmeticUnlocks.EarnedFromRun(entry, _catalog, _snapshot.Cosmetics.UnlockedIds);
    }

    /// <summary>
    /// Adds the session's run, finished at <paramref name="completedAtUtc"/>, to the player's history, records, and
    /// prestige-mastery cosmetic unlocks. Recording the same run again changes nothing.
    /// </summary>
    /// <exception cref="ArgumentException">The run has not ended in victory or defeat.</exception>
    public void RecordFinishedRun(RunSession session, DateTimeOffset completedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(session);
        Apply(_profile.RecordRun(session.ToHistoryEntry(completedAtUtc), _catalog));
    }

    private void Apply(MetaProfile updated)
    {
        if (ReferenceEquals(updated, _profile))
        {
            return;
        }

        _profile = updated;
        _snapshot = MetaSnapshotBuilder.Build(updated, _catalog);
        _repository.Save(updated);
    }

    private static RunHistoryEntry ToEntry(RecordedRunInput input)
    {
        RecordedRunDetailsInput details = input.Details;
        var identity = new RunIdentity(
            RunIds.For(input.Seed, input.CommanderId, input.RunStamp),
            input.Seed,
            input.CommanderId,
            input.Mode,
            input.BreachDepth);
        var outcome = new RunOutcome(
            details.Outcome.Victory,
            details.Outcome.ActReached,
            details.Outcome.BattlesWon,
            details.Outcome.ElitesDefeated,
            details.Outcome.FloorsCleared);
        var performance = new RunPerformance(
            details.Performance.RemainingHp,
            details.Performance.MaxHp,
            details.Performance.FinalSalvage,
            details.Performance.DeckSize,
            details.Performance.UpgradedCards,
            details.Performance.EnchantedCards,
            details.Performance.EquippedGearCount);
        var build = new RunBuildSummary(details.Build.RelicIds, details.Build.DeckCardIds);
        return RunHistoryEntry.Create(identity, outcome, performance, build, details.CompletedAtUtc);
    }
}
