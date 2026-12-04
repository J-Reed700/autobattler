using AstralBreach.Client.Scenes.UI.Title;

namespace AstralBreach.Client.Tests.Scenes.UI.Title;

public sealed class SectorSeedTests
{
    private const ulong Offered = 20261128UL;

    [Fact]
    public void AnEmptyOrBlankFieldEmbarksWithTheOfferedSeed()
    {
        foreach (string? text in new string?[] { null, "", "   ", "\t\n" })
        {
            Assert.Equal(Offered, SectorSeed.Parse(text, Offered));
        }
    }

    [Fact]
    public void ANumberIsTheSeedItselfOnceTrimmed()
    {
        Assert.Equal(424242UL, SectorSeed.Parse("424242", Offered));
        Assert.Equal(424242UL, SectorSeed.Parse("  424242 ", Offered));
        Assert.Equal(ulong.MaxValue, SectorSeed.Parse("18446744073709551615", Offered));
    }

    [Fact]
    public void ZeroIsNoSeedSoItIsHashedLikeText()
    {
        Assert.Equal(12638135523509116079UL, SectorSeed.Parse("0", Offered));
    }

    [Fact]
    public void TextIsHashedOnceTrimmedAndKeepsItsCase()
    {
        Assert.Equal(17379597925801703454UL, SectorSeed.Parse("astral tide", Offered));
        Assert.Equal(17379597925801703454UL, SectorSeed.Parse(" astral tide  ", Offered));
        Assert.Equal(2635716002463909598UL, SectorSeed.Parse("Astral Tide", Offered));
    }

    [Fact]
    public void TheLongestSeedTheFieldTakesIsHashedWhenItIsTooBigForANumber()
    {
        string longest = new('9', SectorSeed.MaxLength);

        Assert.Equal(24, SectorSeed.MaxLength);
        Assert.Equal(4883017010281709613UL, SectorSeed.Parse(longest, Offered));
    }

    [Fact]
    public void ASeedIsShownAsItsDigits()
    {
        Assert.Equal("20261128", SectorSeed.Text(20261128UL));
        Assert.Equal("18446744073709551615", SectorSeed.Text(ulong.MaxValue));
    }

    [Fact]
    public void RandomizeRollsASeedOfSixToNineDigits()
    {
        var random = new Random(7);
        for (int roll = 0; roll < 1000; roll++)
        {
            Assert.InRange(SectorSeed.Roll(random), 100000UL, 999999998UL);
        }
    }
}
