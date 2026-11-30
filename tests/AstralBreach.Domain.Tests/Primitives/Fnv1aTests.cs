using System.Text;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Primitives;

/// <summary>
/// The primitive is pinned to the published 64-bit FNV-1a test vectors when it mixes one byte per step. The callers
/// differ in what one step mixes, and the last two tests show that this choice changes the hash, so a caller moved to
/// another granularity hashes differently and its own goldens and tests catch it.
/// </summary>
public sealed class Fnv1aTests
{
    [Theory]
    [InlineData("", 0xcbf29ce484222325UL)]
    [InlineData("a", 0xaf63dc4c8601ec8cUL)]
    [InlineData("foobar", 0x85944171f73967e8UL)]
    public void MixingOneBytePerStepMatchesThePublishedTestVectors(string text, ulong expected)
    {
        ulong hash = Fnv1a.OffsetBasis;
        foreach (byte b in Encoding.ASCII.GetBytes(text))
        {
            hash = Fnv1a.Step(hash, b);
        }

        Assert.Equal(expected, hash);
    }

    [Fact]
    public void MixingAWholeValueDiffersFromMixingItsBytes()
    {
        const ulong value = 0x0102030405060708UL;

        ulong whole = Fnv1a.Step(Fnv1a.OffsetBasis, value);
        ulong bytewise = Fnv1a.OffsetBasis;
        foreach (byte b in BitConverter.GetBytes(value))
        {
            bytewise = Fnv1a.Step(bytewise, b);
        }

        Assert.NotEqual(bytewise, whole);
    }

    [Fact]
    public void MixingAUtf16UnitDiffersFromMixingItsLowByteOnly()
    {
        const char unit = 'Ł';

        ulong whole = Fnv1a.Step(Fnv1a.OffsetBasis, unit);
        ulong lowByteOnly = Fnv1a.Step(Fnv1a.OffsetBasis, unchecked((byte)unit));

        Assert.NotEqual(lowByteOnly, whole);
    }
}
