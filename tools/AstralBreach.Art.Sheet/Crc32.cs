namespace AstralBreach.Art.Sheet;

/// <summary>The CRC-32 (IEEE 802.3) checksum that PNG chunks carry, computed bit by bit (images here are small).</summary>
internal static class Crc32
{
    public const uint Seed = 0xFFFFFFFFu;
    private const uint Polynomial = 0xEDB88320u;

    public static uint Append(uint crc, ReadOnlySpan<byte> data)
    {
        foreach (byte b in data)
        {
            crc ^= b;
            for (int bit = 0; bit < 8; bit++)
            {
                crc = (crc & 1u) != 0 ? (crc >> 1) ^ Polynomial : crc >> 1;
            }
        }

        return crc;
    }
}
