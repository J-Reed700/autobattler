namespace AstralBreach.Audio.Synthesis;

/// <summary>
/// One cue's synthesis: its length and, sample by sample, its dry signal before <see cref="SfxRenderer"/> applies
/// the DC block, edge ramps and soft clip every cue shares. An instance holds the state of a single render
/// (oscillator phases, filter memories, its own seeded noise), which is why the renderer takes a factory.
/// </summary>
public interface ISfxRecipe
{
    double DurationSeconds { get; }

    /// <summary>Advances the recipe one sample and returns its dry signal at <paramref name="time"/>.</summary>
    double NextSample(SampleTime time);
}
