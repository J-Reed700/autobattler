using AstralBreach.Gate.Cli;

namespace AstralBreach.Gate.Tests.Cli;

public sealed class ArgumentParserTests
{
    [Fact]
    public void NoArgumentsChecksTheChange() => Assert.IsType<ChangeRunRequest>(ArgumentParser.Parse([]));

    [Fact]
    public void EachModeIsRecognised()
    {
        Assert.IsType<FullRunRequest>(ArgumentParser.Parse(["--full"]));
        Assert.IsType<ListRequest>(ArgumentParser.Parse(["--list"]));
        Assert.IsType<AbRequest>(ArgumentParser.Parse(["ab"]));
        Assert.IsType<HelpRequest>(ArgumentParser.Parse(["--help"]));
        Assert.Equal(new ExplainRequest("data/units.json"), ArgumentParser.Parse(["--explain", "data/units.json"]));
    }

    [Theory]
    [InlineData("--explain")]
    [InlineData("--ful")]
    [InlineData("--full", "--list")]
    [InlineData("ab", "extra")]
    public void AnythingElseIsAUsageError(params string[] arguments) => Assert.IsType<UsageError>(ArgumentParser.Parse(arguments));
}
