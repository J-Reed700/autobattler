using System.Collections.Immutable;

namespace AstralBreach.Client.Presentation.Audio;

/// <summary>Where a recorded replacement for a synthesized cue may live, in the order they are tried.</summary>
public static class SfxOverridePaths
{
    private const string OverrideDirectory = "res://Assets/Audio/";

    private static readonly ImmutableArray<string> ExtensionsInLookupOrder = [".ogg", ".wav"];

    /// <summary>The resource paths to try for <paramref name="overrideName"/>; the first that loads is used.</summary>
    public static ImmutableArray<string> CandidatesFor(string overrideName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(overrideName);
        return [.. ExtensionsInLookupOrder.Select(extension => $"{OverrideDirectory}{overrideName}{extension}")];
    }
}
