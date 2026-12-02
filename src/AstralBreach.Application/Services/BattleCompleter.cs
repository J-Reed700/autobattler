namespace AstralBreach.Application.Services;

/// <summary>
/// Completing a run's battle for the player: the run settles the battle, and the cosmetic the fight dropped joins the
/// player's collection at once (<see cref="MetaProgression.CollectDrop"/>). Every kind of fight drops one cosmetic at most
/// (an elite's trophy, a boss's, or the final victory's), so it is collected without a choice; a fight that could drop
/// two would need the player to choose.
/// </summary>
public static class BattleCompleter
{
    /// <summary>
    /// Settles the run's finished battle, whose spoils never drop a cosmetic the player owns, and collects the cosmetic it
    /// dropped. The run is saved first, so a crash before the profile is saved leaves the drop for continuing the run to
    /// collect (<see cref="SavedRunResumer"/>). Were the profile saved first, such a crash would leave the fight to be
    /// fought again, its spoils rolled against the grown collection, and one fight could yield two cosmetics. The final
    /// victory is the exception: saving a finished run deletes its file (<see cref="RunSession.Save"/>), so a crash
    /// before the profile is saved loses that cosmetic, as it loses the run's record. A refused completion or a lost
    /// battle collects nothing.
    /// </summary>
    public static RunOperationResult CompleteActiveBattle(RunSession run, MetaProgression meta)
    {
        ArgumentNullException.ThrowIfNull(run);
        ArgumentNullException.ThrowIfNull(meta);
        RunOperationResult result = run.CompleteActiveBattle(meta.GetSnapshot().Cosmetics.UnlockedIds);
        if (result.Succeeded)
        {
            meta.CollectDrop(run);
        }

        return result;
    }
}
