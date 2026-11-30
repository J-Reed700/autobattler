namespace AstralBreach.Application.Tests.GoldenMaster;

/// <summary>
/// 64-bit FNV-1a accumulator. Golden output needs a hash that is stable across processes and machines,
/// which <see cref="HashCode"/> and <see cref="string.GetHashCode()"/> deliberately are not.
/// </summary>
internal sealed class Fnv1aHash
{
    private const ulong OffsetBasis = 14695981039346656037UL;
    private const ulong Prime = 1099511628211UL;
    private const int BitsPerByte = 8;
    private const int BytesPerUlong = sizeof(ulong);
    private const int BytesPerChar = sizeof(char);

    public ulong Value { get; private set; } = OffsetBasis;

    public void Add(ulong value) => AddBytes(value, BytesPerUlong);

    public void Add(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        foreach (char c in text)
        {
            AddBytes(c, BytesPerChar);
        }

        // Terminator keeps ("ab","c") and ("a","bc") from hashing alike.
        AddBytes(0, BytesPerChar);
    }

    private void AddBytes(ulong value, int byteCount)
    {
        for (int i = 0; i < byteCount; i++)
        {
            Value = (Value ^ (byte)(value >> (i * BitsPerByte))) * Prime;
        }
    }
}
