using AstralBreach.Client.Presentation.Audio;
using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// The Godot side of the sound checks, run headless by tools/sfx-golden.sh as its own scene with the user argument
/// <c>--sfx-golden-out=&lt;file&gt;</c>. It covers what no plain test can run, in this order:
/// <list type="number">
/// <item>the golden: every cue loaded or baked by <see cref="SfxStreamBank"/>, the game's own path, written as
/// <see cref="SfxGoldenLines"/> for the script to compare with the golden the Audio tests write. The golden
/// describes synthesis, so this passes only while the project ships no override;</item>
/// <item>planned playback: <see cref="SfxPlaybackCheck"/> plays every cue through an SfxManager started with a
/// fixed pitch seed and clock, and checks each voice against the plan;</item>
/// <item>the game's start: <see cref="SfxProductionStartCheck"/> plays through an SfxManager started as the game
/// starts it, system clock and pitch seed included;</item>
/// <item>a failed start: <see cref="SfxFailedStartCheck"/> plays through an SfxManager started through the game's
/// <see cref="SfxPlayback"/> start with a bake that throws;</item>
/// <item>overrides: <see cref="SfxOverrideCheck"/> mounts override stand-ins for two cues and loads them the way
/// the game does. It runs last, because the mounted stand-ins replace those cues for the rest of the process.</item>
/// </list>
/// Each passing check prints a <c>SFX ENGINE CHECK OK</c> line. It quits with exit code 0 once all have passed and 1
/// at the first failure, so the script never waits on a stuck engine.
/// </summary>
public sealed partial class SfxEngineCheck : Node
{
    private const string OutputFlag = "--sfx-golden-out=";
    private const string PassMarker = "SFX ENGINE CHECK OK: ";

    public override void _Ready()
    {
        int exitCode = 1;
        try
        {
            SfxStreamBank bank = SfxStreamBank.LoadOrBake();
            File.WriteAllText(OutputPath(OS.GetCmdlineUserArgs()), SfxGoldenLines.For(bank));
            GD.Print(PassMarker + SfxPlaybackCheck.Run(this, bank));
            GD.Print(PassMarker + SfxProductionStartCheck.Run(this, bank));
            GD.Print(PassMarker + SfxFailedStartCheck.Run(this));
            GD.Print(PassMarker + SfxOverrideCheck.Run());
            exitCode = 0;
        }
        catch (Exception ex)
        {
            GD.PrintErr($"SFX ENGINE CHECK FAIL: {ex}");
        }

        GetTree().Quit(exitCode);
    }

    private static string OutputPath(IReadOnlyList<string> userArgs)
    {
        string? flag = userArgs.SingleOrDefault(a => a.StartsWith(OutputFlag, StringComparison.Ordinal));
        if (flag is null || flag.Length == OutputFlag.Length)
        {
            throw new ArgumentException($"Pass {OutputFlag}<file> after '--'.", nameof(userArgs));
        }

        return flag[OutputFlag.Length..];
    }
}
