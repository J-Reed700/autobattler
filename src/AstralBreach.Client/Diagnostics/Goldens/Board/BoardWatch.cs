using AstralBreach.Client.Scenes.Board;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>The cues the board scenario watches a step with.</summary>
internal static class BoardWatch
{
    /// <summary>The frames a watch of a step's effects lasts; <see cref="UntilEffectsEnd"/> checks it is long enough.</summary>
    public const int EffectsEnd = 70;

    // A full checkpoint at each end and a hash this often between, so a short-lived effect is hashed on its way.
    private const int HashStride = 5;

    private const string EffectLayerName = "Vfx3DLayer";

    /// <summary>
    /// <paramref name="frames"/> frames in all: a full checkpoint labelled <paramref name="label"/> first and one at the
    /// end, and the state's hash every few frames between.
    /// </summary>
    public static IEnumerable<GoldenCue> Frames(string label, int frames)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(frames, 2);
        yield return GoldenCue.Checkpoint(label);
        for (int left = frames - 2; left > 0; left -= HashStride)
        {
            yield return GoldenCue.Wait(Math.Min(left, HashStride));
        }

        yield return GoldenCue.Checkpoint($"{label}, frame {frames}");
    }

    /// <summary>
    /// Watches a step for <see cref="EffectsEnd"/> frames, then checks that every effect node it spawned on
    /// <paramref name="board"/> has ended by the last checkpoint, so the watch saw each one out.
    /// </summary>
    /// <exception cref="InvalidOperationException">An effect outlived the watch.</exception>
    public static IEnumerable<GoldenCue> UntilEffectsEnd(string label, HexBoard3DView board)
    {
        foreach (GoldenCue cue in Frames(label, EffectsEnd))
        {
            yield return cue;
        }

        Node layer = board.FindChild(EffectLayerName, recursive: true, owned: false)
            ?? throw new InvalidOperationException($"The board has no {EffectLayerName} to watch.");
        int alive = layer.GetChildren().Count(effect => !effect.IsQueuedForDeletion());
        if (alive > 0)
        {
            throw new InvalidOperationException($"{alive} effects outlived the {EffectsEnd}-frame watch of '{label}'.");
        }
    }
}
