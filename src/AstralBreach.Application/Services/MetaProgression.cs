using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>
/// The player's progress across runs: their run history and records, and their Hero cosmetics. Every change is saved as
/// it happens.
/// </summary>
public sealed class MetaProgression
{
    private readonly IMetaRepository _repository;
    private MetaProfile _profile;
    private MetaSnapshot _snapshot;

    private MetaProgression(IMetaRepository repository, MetaProfile profile)
    {
        _repository = repository;
        _profile = profile;
        _snapshot = MetaSnapshotBuilder.Build(profile);
    }

    /// <summary>
    /// Loads the player's saved progress. A save that exists but can't be used is moved aside rather than overwritten,
    /// and the player starts afresh.
    /// </summary>
    public static MetaProgressionLoad Load(IMetaRepository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        SaveLoadResult<MetaProfile> saved = repository.Load();
        if (saved.IsUnusable)
        {
            repository.PreserveUnreadableSave();
        }

        var progression = new MetaProgression(repository, saved.Value ?? MetaProfile.Empty);
        return new MetaProgressionLoad(progression, saved.Status, SaveWasSetAside: saved.IsUnusable, saved.Diagnostic);
    }

    public MetaSnapshot GetSnapshot() => _snapshot;

    /// <summary>Adds the cosmetic to the player's collection; a cosmetic they own already changes nothing.</summary>
    public void UnlockCosmetic(CosmeticDefId cosmeticId) => Apply(_profile.UnlockCosmetic(cosmeticId));

    /// <summary>
    /// Dresses the commander in the cosmetic for its slot, or empties the slot when the cosmetic is null. Putting on what
    /// the slot already holds changes nothing.
    /// </summary>
    /// <exception cref="InvalidOperationException">The player hasn't unlocked the cosmetic.</exception>
    public void EquipCosmetic(CommanderDefId commanderId, CosmeticSlot slot, CosmeticDefId? cosmeticId) =>
        Apply(_profile.EquipCosmetic(commanderId, slot, cosmeticId));

    /// <summary>
    /// Adds the session's run, finished at <paramref name="completedAtUtc"/>, to the player's history and records, and
    /// unlocks the cosmetic its victory awards. Recording the same run again changes nothing.
    /// </summary>
    /// <exception cref="ArgumentException">The run has not ended in victory or defeat.</exception>
    public void RecordFinishedRun(RunSession session, DateTimeOffset completedAtUtc)
    {
        ArgumentNullException.ThrowIfNull(session);
        RunSnapshot run = session.GetSnapshot();
        if (run.Phase is not (RunPhase.Victory or RunPhase.Defeat))
        {
            throw new ArgumentException($"Only a finished run can be recorded, but this one is in {run.Phase}.", nameof(session));
        }

        MetaProfile withTrophy = run.PhaseState.VictoryCosmeticReward is { } trophy ? _profile.UnlockCosmetic(trophy) : _profile;
        Apply(withTrophy.RecordRun(ToHistoryEntry(run, completedAtUtc)));
    }

    private static RunHistoryEntry ToHistoryEntry(RunSnapshot run, DateTimeOffset completedAtUtc) => new(
        RunId: run.Settings.RunId,
        Seed: run.Settings.Seed,
        CommanderId: run.Commander.Definition.Id,
        CommanderName: run.Commander.Definition.Name,
        Mode: run.Settings.Mode,
        BreachDepth: run.Settings.BreachDepth,
        Victory: run.Phase == RunPhase.Victory,
        ActReached: run.Progress.ActNumber,
        BattlesWon: run.Progress.BattlesWon,
        ElitesDefeated: run.Progress.ElitesDefeated,
        CompletedAtUtc: completedAtUtc);

    private void Apply(MetaProfile updated)
    {
        if (ReferenceEquals(updated, _profile))
        {
            return;
        }

        _profile = updated;
        _snapshot = MetaSnapshotBuilder.Build(updated);
        _repository.Save(updated);
    }
}
