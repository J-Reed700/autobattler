using Godot;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>Loads a drop-in recorded replacement for a synthesized cue from the paths <see cref="SfxOverridePaths"/> lists.</summary>
public static class SfxOverrides
{
    /// <summary>The recorded stream for <paramref name="overrideName"/>, or null when the project ships none.</summary>
    /// <exception cref="InvalidOperationException">The project ships a file for it that does not load as audio.</exception>
    public static AudioStream? TryLoad(string overrideName)
    {
        foreach (string path in SfxOverridePaths.CandidatesFor(overrideName))
        {
            if (!ResourceLoader.Exists(path))
            {
                continue;
            }

            return ResourceLoader.Load<AudioStream>(path)
                ?? throw new InvalidOperationException($"The sound override '{path}' exists but does not load as audio.");
        }

        return null;
    }
}
