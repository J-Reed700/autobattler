namespace AstralBreach.Client.Diagnostics.Goldens.Widgets;

/// <summary>How a widget golden's scenario lays out its steps and watches a move play out.</summary>
internal static class WidgetCues
{
    /// <summary>
    /// A hashed frame for each of the first two frames of a move, then hashes at doubling gaps until the move has long
    /// settled (64 frames in all), then the whole state written in full as <paramref name="label"/>.
    /// </summary>
    public static IEnumerable<GoldenCue> Settle(string label)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        foreach (int frames in new[] { 1, 1, 2, 4, 8, 16, 32 })
        {
            yield return GoldenCue.Wait(frames);
        }

        yield return GoldenCue.Checkpoint(label);
    }

    /// <summary>
    /// The cues of each step in turn, each step run only once the cues before it have passed: so what a step does to
    /// the scene happens in the frame its turn comes, never when the scenario is put together.
    /// </summary>
    public static IEnumerable<GoldenCue> InTurn(params Func<IEnumerable<GoldenCue>>[] steps)
    {
        ArgumentNullException.ThrowIfNull(steps);
        foreach (Func<IEnumerable<GoldenCue>> step in steps)
        {
            foreach (GoldenCue cue in step())
            {
                yield return cue;
            }
        }
    }
}
