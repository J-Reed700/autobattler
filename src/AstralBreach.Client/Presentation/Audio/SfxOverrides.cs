using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>Loads a drop-in recorded replacement for a synthesized cue from the paths <see cref="SfxOverridePaths"/> lists.</summary>
public static class SfxOverrides
{
    /// <summary>The recorded stream for <paramref name="overrideName"/>, or null when the project ships none.</summary>
    public static AudioStream? TryLoad(string overrideName)
    {
        foreach (string path in SfxOverridePaths.CandidatesFor(overrideName))
        {
            if (!ResourceLoader.Exists(path))
            {
                continue;
            }

            AudioStream? stream = ResourceLoader.Load<AudioStream>(path);
            if (stream is not null)
            {
                return stream;
            }
        }

        return null;
    }
}
