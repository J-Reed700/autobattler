using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>Reads the runner's command line into its options, or into the message that says what is wrong with it.</summary>
internal static class BalanceArgumentParser
{
    public static ParseResult<BalanceRunOptions> Parse(IReadOnlyList<string> args)
    {
        ArgumentNullException.ThrowIfNull(args);
        RawOptions raw = RawOptions.Defaults;

        for (int i = 0; i < args.Count; i++)
        {
            ParseResult<FlagToken> token = OptionFlagReader.Read(args, i);
            if (token.Error is not null)
            {
                return ParseResult.Fail<BalanceRunOptions>(token.Error);
            }

            ParseResult<RawOptions> applied = Apply(raw, token.Value);
            if (applied.Error is not null)
            {
                return ParseResult.Fail<BalanceRunOptions>(applied.Error);
            }

            raw = applied.Value;
            i = token.Value.LastIndex;
        }

        return Resolve(raw);
    }

    private static ParseResult<RawOptions> Apply(RawOptions raw, FlagToken token) => token.Flag switch
    {
        OptionFlag.Suite => ParseResult.Ok(raw with { Suite = token.Value }),
        OptionFlag.Trials => OptionValueParsers.Trials(token.Value).Select(trials => raw with { Trials = trials }),
        OptionFlag.Mode => ParseResult.Ok(raw with { Mode = token.Value }),
        OptionFlag.Act => ParseResult.Ok(raw with { Act = token.Value }),
        OptionFlag.Depth => OptionValueParsers.Depth(token.Value).Select(depth => raw with { Depth = depth }),
        _ => throw new ArgumentOutOfRangeException(nameof(token), token.Flag, "No reader for this flag.")
    };

    private static ParseResult<BalanceRunOptions> Resolve(RawOptions raw)
    {
        ParseResult<BalanceSuiteKind> suite = OptionValueParsers.Suite(raw.Suite);
        if (suite.Error is not null)
        {
            return ParseResult.Fail<BalanceRunOptions>(suite.Error);
        }

        ParseResult<ImmutableArray<BattleModeKind>> modes = OptionValueParsers.Modes(raw.Mode);
        if (modes.Error is not null)
        {
            return ParseResult.Fail<BalanceRunOptions>(modes.Error);
        }

        ParseResult<int?> act = OptionValueParsers.Act(raw.Act);
        return act.Error is not null
            ? ParseResult.Fail<BalanceRunOptions>(act.Error)
            : ParseResult.Ok(new BalanceRunOptions(suite.Value, raw.Trials, modes.Value, act.Value, raw.Depth));
    }
}
