using AstralBreach.Application.Services;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.CosmeticDrops;

/// <summary>
/// Completes each battle a run policy has fought as the game does, through <see cref="BattleCompleter"/> for one player's
/// profile, and records what each fight showed and unlocked.
/// </summary>
internal sealed class FightDropRecorder(MetaProgression meta)
{
    private readonly List<FightDrop> _fights = [];

    public IReadOnlyList<FightDrop> Fights => _fights;

    /// <summary>Completes the run's ended battle; a run policy calls it once the battle is fought.</summary>
    public RunOperationResult Complete(RunSession session)
    {
        ArgumentNullException.ThrowIfNull(session);
        FightKind kind = FightKinds.Of(session.GetSnapshot());
        bool won = session.ActiveBattle?.GetSnapshot().Flow.Outcome == BattleOutcome.Victory;
        IReadOnlySet<CosmeticDefId> owned = meta.GetSnapshot().Cosmetics.UnlockedIds;

        RunOperationResult result = BattleCompleter.CompleteActiveBattle(session, meta);

        IReadOnlyList<CosmeticDefId> unlocked = [.. meta.GetSnapshot().Cosmetics.UnlockedIds.Except(owned)];
        _fights.Add(new FightDrop(kind, won, ShownCosmetics.In(session.GetSnapshot()), unlocked));
        return result;
    }
}
