using AstralBreach.Domain.Primitives;

using AstralBreach.Client.Diagnostics.Goldens.Board;

namespace AstralBreach.Client.Diagnostics.Goldens.Battle;

/// <summary>The cues the battle golden watches the screen play on with.</summary>
internal static class BattleWatch
{
    // A hash this often while the screen plays on by itself.
    private const int Stride = 10;

    // Far longer than any battle the scenes watch, so only a stuck one hits it.
    private const int MostFrames = 12000;

    // Long enough for a dealt hand to glide up into its fan.
    private const int HandDealt = 40;

    /// <summary>The node's battle bound, and watched while its opening hand is dealt into the fan.</summary>
    public static IEnumerable<GoldenCue> Entered(BattleStage stage, int node, string label)
    {
        stage.Enter(node);
        return BoardWatch.Frames(label, HandDealt);
    }

    /// <summary>Frames pass, the state hashed every few, until <paramref name="done"/> holds; then a full checkpoint.</summary>
    /// <exception cref="InvalidOperationException">It never held.</exception>
    public static IEnumerable<GoldenCue> Until(Func<bool> done, string label)
    {
        for (int frames = 0; !done(); frames += Stride)
        {
            if (frames > MostFrames)
            {
                throw new InvalidOperationException($"'{label}' did not come within {MostFrames} frames.");
            }

            yield return GoldenCue.Wait(Stride);
        }

        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>
    /// The pulse plays out until the battle pauses for its next command phase or ends; if a new command phase starts,
    /// waits for its dealt cards to fan out.
    /// </summary>
    public static IEnumerable<GoldenCue> Pulse(BattleStage stage, string label)
    {
        foreach (GoldenCue cue in Until(
                     () => stage.Run.ActiveBattle?.GetSnapshot() is not { Flow: { Phase: BattlePhase.ClashPulse, Outcome: BattleOutcome.InProgress } },
                     label))
        {
            yield return cue;
        }

        if (stage.Run.ActiveBattle?.GetSnapshot() is { Flow: { Phase: BattlePhase.Command, Outcome: BattleOutcome.InProgress } })
        {
            yield return GoldenCue.Wait(HandDealt);
        }
    }

    /// <summary>The battle plays on until it ends and the screen has handed it to the run.</summary>
    public static IEnumerable<GoldenCue> End(BattleStage stage, string label) =>
        Until(() => stage.Run.ActiveBattle is null, label);
}
