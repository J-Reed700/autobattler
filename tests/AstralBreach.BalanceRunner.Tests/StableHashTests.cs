using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests;

/// <summary>
/// A trial seeded from a content id must replay in every process, so the hash is pinned. It mixes one UTF-16 code unit
/// per step, which for ASCII text is the published byte-wise FNV-1a value and for any other text is not.
/// </summary>
public sealed class StableHashTests
{
    [Theory]
    [InlineData("", 0xcbf29ce484222325UL)]
    [InlineData("a", 0xaf63dc4c8601ec8cUL)]
    [InlineData("foobar", 0x85944171f73967e8UL)]
    public void AsciiTextHashesToThePublishedFnv1aValue(string text, ulong expected)
    {
        Assert.Equal(expected, StableHash.Of(text));
    }

    [Fact]
    public void ACodeUnitAboveOneByteIsMixedWhole()
    {
        const char unit = 'Ł';

        Assert.Equal(Fnv1a.Step(Fnv1a.OffsetBasis, unit), StableHash.Of(unit.ToString()));
    }
}
