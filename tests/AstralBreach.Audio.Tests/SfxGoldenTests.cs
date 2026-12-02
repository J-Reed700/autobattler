using System.Collections.Immutable;
using System.Globalization;
using System.Security.Cryptography;
using AstralBreach.Audio.Cues;
using AstralBreach.Audio.Synthesis;
using AstralBreach.TestSupport;

namespace AstralBreach.Audio.Tests;

/// <summary>
/// Every cue, rendered without Godot, must match Golden/sfx-cues.golden.txt byte for byte. A hash that changes
/// means a sound changed: a deliberate change updates the golden in the same commit (rerun with
/// <c>ASTRAL_UPDATE_GOLDEN=1</c>), and anything else is a bug to find. This test is the only writer of the file;
/// <c>tools/sfx-golden.sh</c> bakes every cue inside Godot and must agree with it line for line.
/// </summary>
public sealed class SfxGoldenTests
{
    private const string TestProject = "AstralBreach.Audio.Tests";
    private const string GoldenName = "sfx-cues";

    private static readonly ImmutableArray<string> Header =
    [
        "# Sound-effect golden: every cue as SfxRenderer synthesizes it, one line per cue in cue-table order.",
        "# A deliberate change to a sound updates this file in the same commit: rerun the Audio tests with ASTRAL_UPDATE_GOLDEN=1.",
        "# tools/sfx-golden.sh bakes every cue inside Godot and must agree with these lines exactly.",
        "# cue | samples | mix_rate | bits | channels | volume_db | cooldown_ms | sha256 of the PCM bytes",
    ];

    [Fact]
    public void EveryCueRendersAsTheGoldenRecords()
    {
        GoldenFile.AssertMatches(TestProject, GoldenName, [.. Header, .. SfxCueTable.All.Select(Describe)]);
    }

    /// <summary>One golden line. The Godot dump writes the same format from the stream it plays.</summary>
    private static string Describe(SfxCue cue)
    {
        PcmClip clip = SfxRenderer.Render(cue.CreateRecipe);
        string sha256 = Convert.ToHexStringLower(SHA256.HashData(clip.Data.AsSpan()));
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{cue.OverrideName} | samples {clip.FrameCount} | mix_rate {clip.Format.SampleRateHertz} | bits {clip.Format.BitsPerSample} | " +
            $"channels {clip.Format.Channels} | volume_db {cue.VolumeDb} | cooldown_ms {cue.CooldownMs} | sha256 {sha256}");
    }
}
