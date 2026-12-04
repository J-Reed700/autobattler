using System.Text;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;
using Godot;
using static AstralBreach.Client.Diagnostics.SfxCheck;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Checks that a recorded override reaches the game through Godot's ResourceLoader. It packs stand-ins as an
/// exported game ships imported audio (a remap file next to the source path, the resource it points at) and
/// mounts the pack in this process: ui_click at both its .ogg and .wav paths, deploy at its .wav path only, and
/// nothing for card_select. <see cref="SfxOverrides"/> must then load ui_click's .ogg, deploy's .wav and nothing
/// for card_select, and <see cref="SfxStreamBank"/> must play those two stand-ins while still synthesizing
/// card_select. Last it mounts a remap at promote's .wav path whose imported resource is missing, so the file
/// exists but does not load; <see cref="SfxOverrides"/> must refuse it by throwing rather than fall back to the
/// synthesized cue.
/// <para>
/// The stand-ins are tiny <see cref="AudioStreamWav"/> resources, told apart by mix rate; no importer runs. So this
/// checks which paths are looked up and loaded, not what Godot makes of a real .ogg or .wav file.
/// </para>
/// <para>
/// The pack is written to a temporary folder and mounted from there, so nothing is written into the project. It
/// must run last: once mounted, the stand-ins replace those cues for the rest of the process.
/// </para>
/// </summary>
internal static class SfxOverrideCheck
{
    // Where the game looks for recorded overrides, stated here independently of SfxOverridePaths.
    private const string OverrideFolder = "res://Assets/Audio/";

    // Each stand-in gets its own mix rate, which tells them apart once loaded.
    private const int OggStandInRate = 11025;
    private const int WavStandInRate = 22050;
    private const int WavOnlyStandInRate = 16000;

    public static string Run()
    {
        SfxCue both = SfxCueTable.Get(SfxCueId.UiClick);
        SfxCue wavOnly = SfxCueTable.Get(SfxCueId.Deploy);
        SfxCue none = SfxCueTable.Get(SfxCueId.CardSelect);
        DirectoryInfo scratch = Directory.CreateTempSubdirectory("astral-sfx-overrides-");
        try
        {
            string pack = PackStandIns(scratch.FullName, both.OverrideName, wavOnly.OverrideName);
            Require(ProjectSettings.LoadResourcePack(pack), $"Godot could not mount the override pack {pack}.");

            RequireStandIn(SfxOverrides.TryLoad(both.OverrideName), OggStandInRate, $"SfxOverrides.TryLoad({both.OverrideName})");
            RequireStandIn(SfxOverrides.TryLoad(wavOnly.OverrideName), WavOnlyStandInRate, $"SfxOverrides.TryLoad({wavOnly.OverrideName})");
            Require(SfxOverrides.TryLoad(none.OverrideName) is null, $"SfxOverrides found an override for {none.OverrideName}, which has none.");
            SfxStreamBank bank = SfxStreamBank.LoadOrBake();
            RequireStandIn(bank.StreamFor(both.Id), OggStandInRate, $"SfxStreamBank for {both.OverrideName}");
            RequireStandIn(bank.StreamFor(wavOnly.Id), WavOnlyStandInRate, $"SfxStreamBank for {wavOnly.OverrideName}");
            Require(
                bank.StreamFor(none.Id) is AudioStreamWav { MixRate: not (OggStandInRate or WavStandInRate or WavOnlyStandInRate) },
                $"SfxStreamBank does not synthesize {none.OverrideName}, which has no override.");
            RequireRefusesUnloadable(scratch.FullName, SfxCueTable.Get(SfxCueId.Promote).OverrideName);
        }
        finally
        {
            scratch.Delete(recursive: true);
        }

        return $"a recorded {both.OverrideName}.ogg loads ahead of its .wav, a lone {wavOnly.OverrideName}.wav loads, " +
            $"both replace their synthesized cues, {none.OverrideName} stays synthesized, and an override file that does not load is refused";
    }

    // Mounted after the bank checks, since a bank built with this file mounted would refuse it too.
    private static void RequireRefusesUnloadable(string folder, string overrideName)
    {
        string pack = Path.Combine(folder, "sfx-unloadable-override.pck");
        var packer = new PckPacker();
        RequireOk(packer.PckStart(pack), "start the unloadable override pack");
        string fileName = $"{overrideName}.wav";
        string missing = $"res://.godot/imported/sfx-engine-check-{fileName}.res";
        string remap = $"[remap]\n\ntype=\"AudioStreamWAV\"\npath=\"{missing}\"\n";
        RequireOk(packer.AddFileFromBuffer($"{OverrideFolder}{fileName}.import", Encoding.UTF8.GetBytes(remap)), $"pack the {fileName} remap");
        RequireOk(packer.Flush(), "write the unloadable override pack");
        Require(ProjectSettings.LoadResourcePack(pack), $"Godot could not mount the override pack {pack}.");

        try
        {
            SfxOverrides.TryLoad(overrideName);
        }
        catch (InvalidOperationException)
        {
            return;
        }

        throw new InvalidOperationException($"SfxOverrides let the override for {overrideName} fall back to its synthesized cue, though its file does not load.");
    }

    private static void RequireStandIn(AudioStream? stream, int mixRate, string loader)
    {
        string found = stream is AudioStreamWav wav ? $"a stream at {wav.MixRate} Hz" : stream?.GetClass() ?? "nothing";
        Require(stream is AudioStreamWav loaded && loaded.MixRate == mixRate, $"{loader} loaded {found}, not the stand-in at {mixRate} Hz.");
    }

    private static string PackStandIns(string folder, string bothName, string wavOnlyName)
    {
        string pack = Path.Combine(folder, "sfx-overrides.pck");
        var packer = new PckPacker();
        RequireOk(packer.PckStart(pack), "start the override pack");
        AddStandIn(packer, folder, $"{bothName}.ogg", OggStandInRate);
        AddStandIn(packer, folder, $"{bothName}.wav", WavStandInRate);
        AddStandIn(packer, folder, $"{wavOnlyName}.wav", WavOnlyStandInRate);
        RequireOk(packer.Flush(), "write the override pack");
        return pack;
    }

    /// <summary>Adds the resource an import produces and the remap file that points the source path at it.</summary>
    private static void AddStandIn(PckPacker packer, string folder, string fileName, int mixRate)
    {
        string resourceFile = Path.Combine(folder, $"{fileName}.res");
        var standIn = new AudioStreamWav { Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = mixRate, Data = new byte[4] };
        RequireOk(ResourceSaver.Save(standIn, resourceFile), $"save the {fileName} stand-in");

        string imported = $"res://.godot/imported/sfx-engine-check-{fileName}.res";
        RequireOk(packer.AddFile(imported, resourceFile), $"pack the {fileName} stand-in");
        string remap = $"[remap]\n\ntype=\"AudioStreamWAV\"\npath=\"{imported}\"\n";
        RequireOk(packer.AddFileFromBuffer($"{OverrideFolder}{fileName}.import", Encoding.UTF8.GetBytes(remap)), $"pack the {fileName} remap");
    }

    private static void RequireOk(Error result, string step) => Require(result == Error.Ok, $"Could not {step}: {result}.");
}
