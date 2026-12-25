using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The text a golden scene writes.
/// <list type="bullet">
/// <item>The header names the scene and the texture filter its viewport gives every canvas item that sets none of
/// its own, which no node's block records.</item>
/// <item>A full checkpoint writes the resources no earlier checkpoint wrote, every block that is new or differs from
/// the last full checkpoint, and the key of every block gone since. So the first holds the whole state and each later
/// one exactly what changed, and two recordings are equal only when every checkpoint's whole state is.</item>
/// <item>A frame checkpoint writes the hash of the whole state, which compares the state a wait ends on in one line.</item>
/// <item>An event the subject raises is written where it fires, between the checkpoints around it.</item>
/// </list>
/// </summary>
internal sealed class GoldenRecording
{
    private static ReadOnlySpan<byte> BlockSeparator => "\n\n"u8;

    private readonly StringBuilder _text = new();
    private readonly HashSet<string> _writtenResources = new(StringComparer.Ordinal);
    private Dictionary<string, string> _lastBlocks = new(StringComparer.Ordinal);
    private List<string> _lastOrder = [];

    public GoldenRecording(string sceneName, Viewport.DefaultCanvasItemTextureFilter canvasTextureFilter)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(sceneName);
        _text.Append("# client golden: ").Append(sceneName).Append('\n');
        _text.Append("# canvas texture filter: ").Append(canvasTextureFilter).Append('\n');
    }

    public int Checkpoints { get; private set; }

    public string Text => _text.ToString();

    public void Checkpoint(string label, int frame, GoldenState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        Checkpoints++;
        _text.Append(CultureInfo.InvariantCulture, $"== checkpoint {Checkpoints} at frame {frame}: {label}\n");
        foreach (GoldenBlock resource in state.Resources.Where(r => _writtenResources.Add(r.Key)))
        {
            _text.Append(resource.Text).Append('\n');
        }

        WriteChangedBlocks(state.Blocks);
    }

    public void Frame(int frame, GoldenState state)
    {
        ArgumentNullException.ThrowIfNull(state);
        Checkpoints++;
        _text.Append(CultureInfo.InvariantCulture, $"-- checkpoint {Checkpoints} at frame {frame}: #{HashOf(state.Blocks)} over {state.Blocks.Count} blocks\n");
    }

    public void Event(string description)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        _text.Append("event ").Append(description).Append('\n');
    }

    private void WriteChangedBlocks(IReadOnlyList<GoldenBlock> blocks)
    {
        var current = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (GoldenBlock block in blocks)
        {
            if (!current.TryAdd(block.Key, block.Text))
            {
                throw new InvalidOperationException($"Two blocks of one checkpoint share the key '{block.Key}'.");
            }

            if (!_lastBlocks.TryGetValue(block.Key, out string? last) || last != block.Text)
            {
                _text.Append(block.Text).Append('\n');
            }
        }

        foreach (string gone in _lastOrder.Where(key => !current.ContainsKey(key)))
        {
            _text.Append("gone ").Append(gone).Append('\n');
        }

        _lastBlocks = current;
        _lastOrder = [.. blocks.Select(b => b.Key)];
    }

    private static string HashOf(IReadOnlyList<GoldenBlock> blocks)
    {
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        foreach (GoldenBlock block in blocks)
        {
            hash.AppendData(Encoding.UTF8.GetBytes(block.Text));
            hash.AppendData(BlockSeparator);
        }

        return Convert.ToHexString(hash.GetHashAndReset())[..16].ToLowerInvariant();
    }
}
