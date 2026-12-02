using System.Collections.Immutable;
using AstralBreach.Art.Units.Profile;

namespace AstralBreach.Art.Tests;

/// <summary>Keywords match whole words of a unit id, never fragments of a longer word.</summary>
public sealed class KeywordTableTests
{
    [Fact]
    public void BroodMotherResolvesToInsectoidNotMoth()
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve("ossuary_brood_mother");
        Assert.Equal(BodyPlan.Insectoid, profile.Plan);
        Assert.NotEqual(FlyerRole.Moth, profile.Flyer);
    }

    [Fact]
    public void MothAsAWholeWordResolvesToFlyerWithTheMothRole()
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve("eclipse_star_moth");
        Assert.Equal(BodyPlan.Flyer, profile.Plan);
        Assert.Equal(FlyerRole.Moth, profile.Flyer);
    }

    [Fact]
    public void BehemothResolvesToBeastNotFlyer()
    {
        Assert.Equal(BodyPlan.Beast, UnitProfileResolver.Resolve("ossuary_behemoth").Plan);
    }

    [Fact]
    public void MultiWordKeywordsNeedAConsecutiveRun()
    {
        var table = new KeywordTable<BodyPlan>([("brood_mother", BodyPlan.Insectoid)]);
        Assert.Equal(BodyPlan.Insectoid, table.Match("ossuary_brood_mother"));
        Assert.Null(table.Match("brood_hive_mother"));
        Assert.Null(table.Match("brood"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("_moth")]
    [InlineData("moth_")]
    [InlineData("brood__mother")]
    [InlineData("_")]
    public void MalformedKeywordsAreRejectedByTheConstructor(string keyword)
    {
        ImmutableArray<(string, BodyPlan)> rows = [(keyword, BodyPlan.Flyer)];
        Assert.Throws<ArgumentException>(() => new KeywordTable<BodyPlan>(rows));
    }
}
