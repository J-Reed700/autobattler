namespace AstralBreach.Art.Units.Profile;

/// <summary>FNV-1a with an avalanche finish: the same id gives the same look on every machine and run.</summary>
public static class StableHash
{
    public static uint Of(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        uint h = 2166136261u;
        foreach (char c in text)
        {
            h = (h ^ c) * 16777619u;
        }

        return Avalanche(h);
    }

    /// <summary>A second, independent hash derived from <paramref name="seed"/> for the given <paramref name="channel"/>.</summary>
    public static uint Of(uint seed, int channel) => Avalanche(seed ^ (0x9E3779B9u * (uint)(channel + 1)));

    /// <summary>A deterministic value in [0, 1) for one channel of a seed.</summary>
    public static float Unit(uint seed, int channel) => (Of(seed, channel) & 0xFFFFFFu) / 16777216f;

    private static uint Avalanche(uint h)
    {
        h ^= h >> 16;
        h *= 0x7FEB352Du;
        h ^= h >> 15;
        h *= 0x846CA68Bu;
        return h ^ (h >> 16);
    }
}
