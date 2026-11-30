using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Presentation.Audio;
using Godot;
using static AstralBreach.Client.Diagnostics.SfxCheck;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Starts an <see cref="SfxManager"/> through the game's <see cref="SfxPlayback.Start(Node, Func{SfxStreamBank}, SfxPitchJitter, Func{long})"/>
/// with a bake that throws, then plays every cue through it. The bake must be attempted once, no voice may be left
/// under the manager, and no play may throw. The failure is a <see cref="NotSupportedException"/>, not the
/// <see cref="InvalidOperationException"/> the check's own failures throw, so a catch narrowed to one type shows.
/// The manager reports the failure to Godot's error log, which the check cannot read back: tools/sfx-golden.sh
/// requires exactly one ERROR line in the log, carrying <see cref="FailureMessage"/>.
/// </summary>
internal static class SfxFailedStartCheck
{
    /// <summary>The deliberate failure's message, which the one ERROR line in the check's log must carry.</summary>
    public const string FailureMessage = "sfx-engine-check: deliberate playback start failure";

    // More than one round, so a start retried on a later play would show.
    private const int Rounds = 3;

    /// <summary>Runs the check under <paramref name="host"/>; returns what it verified, or throws at the first failure.</summary>
    /// <param name="host">A node in the scene tree, as GameApp is for the game's manager.</param>
    public static string Run(Node host)
    {
        ArgumentNullException.ThrowIfNull(host);
        int bakes = 0;
        SfxStreamBank FailingBake()
        {
            bakes++;
            throw new NotSupportedException(FailureMessage);
        }

        SfxManager manager = SfxCheckManagers.StartedBy(
            owner => SfxPlayback.Start(owner, FailingBake, SfxPitchJitter.SeededFrom(0), () => 0));

        // Its _Ready makes the one start attempt, which fails and is reported.
        host.AddChild(manager);
        for (int round = 0; round < Rounds; round++)
        {
            foreach (SfxCue cue in SfxCueTable.All)
            {
                SfxManagerPlays.Play(manager, cue.Id);
            }
        }

        Require(bakes == 1, $"A bake that throws was attempted {bakes} times, not once.");
        Require(manager.GetChildCount() == 0, $"SfxManager holds {manager.GetChildCount()} children after its bake failed.");
        return $"a bake that throws is attempted once and leaves no voice behind; {Rounds * SfxCueTable.All.Length} " +
            "plays after it neither retry it nor throw";
    }
}
