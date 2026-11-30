using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Presentation.Audio;
using Godot;

namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// The sound-effect golden's cue lines, read back from the streams Godot holds: sample count, mix rate, sample
/// format, volume, cooldown and a SHA-256 of the PCM bytes. The format is the one SfxGoldenTests writes from the
/// rendered clips, so tools/sfx-golden.sh can compare the two line for line.
/// </summary>
internal static class SfxGoldenLines
{
    /// <summary>One line per cue, in cue-table order, each ending in a newline.</summary>
    public static string For(SfxStreamBank bank)
    {
        ArgumentNullException.ThrowIfNull(bank);
        var text = new StringBuilder();
        foreach (SfxCue cue in SfxCueTable.All)
        {
            text.Append(Line(cue, bank.StreamFor(cue.Id))).Append('\n');
        }

        return text.ToString();
    }

    /// <summary>
    /// The golden line for <paramref name="cue"/> played as <paramref name="stream"/>. Only a PCM
    /// <see cref="AudioStreamWav"/> has a line; any other stream (no stream, an Ogg Vorbis override, a compressed
    /// .wav import) throws. The golden describes synthesis only, so a PCM .wav override gets a line, but not the
    /// golden's.
    /// </summary>
    public static string Line(SfxCue cue, AudioStream stream)
    {
        ArgumentNullException.ThrowIfNull(cue);
        string name = cue.OverrideName;
        if (stream is not AudioStreamWav wav)
        {
            throw new InvalidOperationException($"Cue '{name}' plays a {stream?.GetClass() ?? "null stream"}, not a synthesized AudioStreamWav.");
        }

        int bits = wav.Format switch
        {
            AudioStreamWav.FormatEnum.Format8Bits => 8,
            AudioStreamWav.FormatEnum.Format16Bits => 16,
            _ => throw new InvalidOperationException($"Cue '{name}' is {wav.Format}, not PCM."),
        };
        int channels = wav.Stereo ? 2 : 1;
        byte[] data = wav.Data;
        int frameBytes = bits / 8 * channels;
        if (data.Length % frameBytes != 0)
        {
            throw new InvalidOperationException($"Cue '{name}' holds {data.Length} bytes, not whole {frameBytes}-byte frames.");
        }

        return string.Create(
            CultureInfo.InvariantCulture,
            $"{name} | samples {data.Length / frameBytes} | mix_rate {wav.MixRate} | bits {bits} | channels {channels} | " +
            $"volume_db {cue.VolumeDb} | cooldown_ms {cue.CooldownMs} | sha256 {Convert.ToHexStringLower(SHA256.HashData(data))}");
    }
}
