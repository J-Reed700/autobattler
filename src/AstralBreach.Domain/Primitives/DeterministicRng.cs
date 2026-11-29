namespace AstralBreach.Domain.Primitives;

public interface IRandomNumberGenerator
{
    ulong State { get; }
    int NextInt(int maxExclusive);
    int NextInt(int minInclusive, int maxExclusive);
    double NextDouble();
    void Shuffle<T>(IList<T> items);
}

/// <summary>
/// Pure deterministic Xorshift64* PRNG for reproducible battles, replays, and tests.
/// </summary>
public sealed class DeterministicRng : IRandomNumberGenerator
{
    private ulong _state;

    public DeterministicRng(ulong seed)
    {
        _state = seed == 0 ? 0x9E3779B97F4A7C15UL : seed;
    }

    public ulong State => _state;

    public ulong NextUInt64()
    {
        ulong x = _state;
        x ^= x >> 12;
        x ^= x << 25;
        x ^= x >> 27;
        _state = x;
        return x * 0x2545F4914F6CDD1DUL;
    }

    public int NextInt(int maxExclusive)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxExclusive);
        return (int)(NextUInt64() % (ulong)maxExclusive);
    }

    public int NextInt(int minInclusive, int maxExclusive)
    {
        if (maxExclusive <= minInclusive)
        {
            throw new ArgumentOutOfRangeException(nameof(maxExclusive), "maxExclusive must be greater than minInclusive.");
        }

        return minInclusive + NextInt(maxExclusive - minInclusive);
    }

    public double NextDouble()
    {
        // Use top 53 bits for uniform [0.0, 1.0) IEEE-754 double.
        return (NextUInt64() >> 11) * (1.0 / (1UL << 53));
    }

    public void Shuffle<T>(IList<T> items)
    {
        ArgumentNullException.ThrowIfNull(items);
        for (int i = items.Count - 1; i > 0; i--)
        {
            int j = NextInt(i + 1);
            (items[i], items[j]) = (items[j], items[i]);
        }
    }
}
