using AstralBreach.BalanceRunner.Arguments;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Tests.Arguments;

/// <summary>The command line as the runner has always read it: the defaults, every flag, and the exact message of every error.</summary>
public sealed class BalanceArgumentParserTests
{
    private const string TrialsMessage = "Invalid value for --trials. Expected a positive integer.";
    private const string DepthMessage = "Invalid value for --depth. Expected an integer; a run is played at breach depth 0 to 5.";

    private static BalanceRunOptions Options(params string[] args)
    {
        ParseResult<BalanceRunOptions> result = BalanceArgumentParser.Parse(args);
        Assert.Null(result.Error);
        return result.Value;
    }

    private static string Error(params string[] args)
    {
        ParseResult<BalanceRunOptions> result = BalanceArgumentParser.Parse(args);
        Assert.NotNull(result.Error);
        return result.Error;
    }

    [Fact]
    public void NoArgumentsGiveTheDefaults()
    {
        BalanceRunOptions options = Options();

        Assert.Equal(BalanceSuiteKind.Encounters, options.Suite);
        Assert.Equal(20, options.Trials);
        Assert.Equal([BattleModeKind.TacticalClash], options.Modes);
        Assert.Null(options.ActFilter);
        Assert.Equal(0, options.Depth);
    }

    [Theory]
    [InlineData("encounters", "Encounters")]
    [InlineData("units", "Units")]
    [InlineData("cards", "Cards")]
    [InlineData("drafts", "Drafts")]
    [InlineData("all", "All")]
    [InlineData("DRAFTS", "Drafts")]
    [InlineData("Units", "Units")]
    public void SuiteNamesAreReadIgnoringCase(string text, string expected)
    {
        Assert.Equal(expected, Options("--suite", text).Suite.ToString());
        Assert.Equal(expected, Options($"--suite={text}").Suite.ToString());
    }

    [Theory]
    [InlineData("1", 1)]
    [InlineData("7", 7)]
    [InlineData("250", 250)]
    [InlineData(" 4", 4)]
    [InlineData("+3", 3)]
    public void TrialsTakeAPositiveInteger(string text, int expected)
    {
        Assert.Equal(expected, Options("--trials", text).Trials);
        Assert.Equal(expected, Options($"--trials={text}").Trials);
    }

    [Theory]
    [InlineData("tactical", new[] { BattleModeKind.TacticalClash })]
    [InlineData("blitz", new[] { BattleModeKind.RealtimeBlitz })]
    [InlineData("both", new[] { BattleModeKind.TacticalClash, BattleModeKind.RealtimeBlitz })]
    [InlineData("BOTH", new[] { BattleModeKind.TacticalClash, BattleModeKind.RealtimeBlitz })]
    public void ModesAreReadIgnoringCase(string text, BattleModeKind[] expected)
    {
        Assert.Equal(expected, Options("--mode", text).Modes);
        Assert.Equal(expected, Options($"--mode={text}").Modes);
    }

    [Theory]
    [InlineData("all", null)]
    [InlineData("ALL", null)]
    [InlineData("1", 1)]
    [InlineData("2", 2)]
    [InlineData("3", 3)]
    [InlineData("4", 4)]
    [InlineData("5", 5)]
    public void ActsAreOneToFiveOrAll(string text, int? expected)
    {
        Assert.Equal(expected, Options("--act", text).ActFilter);
        Assert.Equal(expected, Options($"--act={text}").ActFilter);
    }

    [Theory]
    [InlineData("0", 0)]
    [InlineData("3", 3)]
    [InlineData("5", 5)]
    [InlineData("+2", 2)]
    [InlineData(" 4", 4)]
    public void DepthTakesAnyDepthTheContentScalesTo(string text, int expected)
    {
        Assert.Equal(expected, Options("--depth", text).Depth);
        Assert.Equal(expected, Options($"--depth={text}").Depth);
    }

    [Fact]
    public void FlagNamesIgnoreCaseInBothForms()
    {
        BalanceRunOptions options = Options("--SUITE=Cards", "--Trials", "3", "--MODE=blitz", "--Act", "2", "--DEPTH=4");

        Assert.Equal(BalanceSuiteKind.Cards, options.Suite);
        Assert.Equal(3, options.Trials);
        Assert.Equal([BattleModeKind.RealtimeBlitz], options.Modes);
        Assert.Equal(2, options.ActFilter);
        Assert.Equal(4, options.Depth);
    }

    [Fact]
    public void ARepeatedFlagTakesItsLastValue()
    {
        BalanceRunOptions options = Options("--trials", "2", "--depth", "1", "--trials=9", "--suite", "units", "--suite=drafts", "--depth", "3");

        Assert.Equal(9, options.Trials);
        Assert.Equal(3, options.Depth);
        Assert.Equal(BalanceSuiteKind.Drafts, options.Suite);
    }

    [Fact]
    public void TheValueAfterAFlagIsTakenWhateverItLooksLike()
    {
        Assert.Equal("Invalid suite '--trials'. Expected encounters, units, cards, drafts, or all.", Error("--suite", "--trials"));
    }

    [Fact]
    public void AValueAfterAnEqualsSignMayBeEmptyAndIsThenInvalid()
    {
        Assert.Equal("Invalid suite ''. Expected encounters, units, cards, drafts, or all.", Error("--suite="));
        Assert.Equal(TrialsMessage, Error("--trials="));
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-5")]
    [InlineData("abc")]
    [InlineData("5x")]
    [InlineData("")]
    [InlineData("2147483648")]
    [InlineData("1.5")]
    public void TrialsOutsideAPositiveIntegerAreRejected(string text)
    {
        Assert.Equal(TrialsMessage, Error("--trials", text));
        Assert.Equal(TrialsMessage, Error($"--trials={text}"));
    }

    [Theory]
    [InlineData("x")]
    [InlineData("")]
    [InlineData("2.5")]
    [InlineData("99999999999")]
    [InlineData("6")]
    [InlineData("9")]
    [InlineData("-1")]
    [InlineData("-3")]
    public void DepthOutsideTheRangeOrNotAnIntegerIsRejected(string text)
    {
        Assert.Equal(DepthMessage, Error("--depth", text));
        Assert.Equal(DepthMessage, Error($"--depth={text}"));
    }

    [Theory]
    [InlineData("bad")]
    [InlineData("encounter")]
    [InlineData("")]
    public void AnUnknownSuiteIsRejectedWithItsText(string text)
    {
        Assert.Equal($"Invalid suite '{text}'. Expected encounters, units, cards, drafts, or all.", Error("--suite", text));
    }

    [Theory]
    [InlineData("fast")]
    [InlineData("realtime")]
    [InlineData("")]
    public void AnUnknownModeIsRejectedWithItsText(string text)
    {
        Assert.Equal($"Invalid mode '{text}'. Expected tactical, blitz, or both.", Error("--mode", text));
    }

    [Theory]
    [InlineData("6")]
    [InlineData("0")]
    [InlineData("first")]
    [InlineData("")]
    public void AnUnknownActIsRejectedWithItsText(string text)
    {
        Assert.Equal($"Invalid act '{text}'. Expected 1, 2, 3, 4, 5, or all.", Error("--act", text));
    }

    [Theory]
    [InlineData("--suite")]
    [InlineData("--trials")]
    [InlineData("--mode")]
    [InlineData("--act")]
    [InlineData("--depth")]
    public void AFlagWithoutAValueIsRejectedByItsCanonicalName(string flag)
    {
        Assert.Equal($"Missing value for {flag}.", Error(flag));
        Assert.Equal($"Missing value for {flag}.", Error("--trials", "2", flag.ToUpperInvariant()));
    }

    [Theory]
    [InlineData("--bogus")]
    [InlineData("-h")]
    [InlineData("help")]
    [InlineData("")]
    [InlineData("--trial")]
    [InlineData("trials=5")]
    public void AnUnknownArgumentIsRejectedWithItsText(string arg)
    {
        Assert.Equal($"Unknown argument '{arg}'.", Error(arg));
    }

    [Fact]
    public void AValueWithNoFlagIsAnUnknownArgument()
    {
        Assert.Equal("Unknown argument '5'.", Error("--trials", "5", "5"));
    }

    [Fact]
    public void TrialsAndDepthAreCheckedWhileReadingSoTheyFailBeforeTheSuiteModeAndAct()
    {
        Assert.Equal(TrialsMessage, Error("--suite", "bad", "--trials", "x"));
        Assert.Equal(DepthMessage, Error("--mode", "bad", "--depth", "x"));
    }

    [Fact]
    public void AnUnknownArgumentFailsBeforeTheSuiteModeAndActAreChecked()
    {
        Assert.Equal("Unknown argument '--foo'.", Error("--suite", "bad", "--foo"));
    }

    [Fact]
    public void TheFirstFailureWhileReadingIsTheOneReported()
    {
        Assert.Equal("Unknown argument '--foo'.", Error("--foo", "--trials", "x"));
        Assert.Equal(TrialsMessage, Error("--trials", "0", "--depth", "x", "--foo"));
        Assert.Equal("Missing value for --mode.", Error("--trials", "2", "--mode"));
    }

    [Fact]
    public void ASuiteIsCheckedBeforeAModeAndAModeBeforeAnAct()
    {
        Assert.Equal("Invalid suite 'bad'. Expected encounters, units, cards, drafts, or all.", Error("--act", "bad", "--mode", "bad", "--suite", "bad"));
        Assert.Equal("Invalid mode 'bad'. Expected tactical, blitz, or both.", Error("--act", "bad", "--mode", "bad"));
    }

    [Fact]
    public void ARepeatedFlagIsCheckedOnlyForItsLastValueWhenItIsTextButForEveryValueWhenItIsANumber()
    {
        Assert.Equal(BalanceSuiteKind.Units, Options("--suite", "bad", "--suite", "units").Suite);
        Assert.Equal(TrialsMessage, Error("--trials", "0", "--trials", "5"));
    }

    [Fact]
    public void AFailedReadHasNoValue()
    {
        ParseResult<BalanceRunOptions> result = BalanceArgumentParser.Parse(["--bogus"]);

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => result.Value);

        Assert.Contains("Unknown argument '--bogus'.", error.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheUsageLineNamesEveryFlag()
    {
        Assert.Equal(
            "Usage: AstralBreach.BalanceRunner [--suite encounters|units|cards|drafts|all] [--trials N] [--mode tactical|blitz|both] [--act 1|2|3|4|5|all] [--depth N]",
            UsageText.Line);
    }
}
