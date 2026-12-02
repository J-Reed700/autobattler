namespace AstralBreach.Client.Diagnostics.Goldens.Barks;

/// <summary>Watches a bark frame by frame, counting the frames since it was asked for.</summary>
internal static class BarkFrames
{
    /// <summary>
    /// The cues from <paramref name="from"/> frames after the ask to <paramref name="to"/>: a hashed frame each, but a
    /// full checkpoint for each frame <paramref name="labelOf"/> labels.
    /// </summary>
    public static IEnumerable<GoldenCue> Each(int from, int to, Func<int, string?> labelOf)
    {
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(to, from);
        for (int frame = from + 1; frame <= to; frame++)
        {
            string? label = labelOf(frame);
            yield return label is null ? GoldenCue.Wait(1) : GoldenCue.Checkpoint(label);
        }
    }
}
