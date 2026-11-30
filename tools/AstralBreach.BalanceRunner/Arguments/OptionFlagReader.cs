using System.Collections.Immutable;

namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>Reads one flag and its value from the command line, as <c>--flag value</c> or <c>--flag=value</c>.</summary>
internal static class OptionFlagReader
{
    private static readonly ImmutableArray<(OptionFlag Flag, string Name)> Flags =
    [
        (OptionFlag.Suite, "--suite"),
        (OptionFlag.Trials, "--trials"),
        (OptionFlag.Mode, "--mode"),
        (OptionFlag.Act, "--act"),
        (OptionFlag.Depth, "--depth")
    ];

    /// <summary>The flag that starts at <paramref name="index"/> of <paramref name="args"/>; flag names ignore case.</summary>
    public static ParseResult<FlagToken> Read(IReadOnlyList<string> args, int index)
    {
        string arg = args[index];
        foreach ((OptionFlag flag, string name) in Flags)
        {
            if (string.Equals(arg, name, StringComparison.OrdinalIgnoreCase))
            {
                return index + 1 < args.Count
                    ? ParseResult.Ok(new FlagToken(flag, args[index + 1], LastIndex: index + 1))
                    : ParseResult.Fail<FlagToken>($"Missing value for {name}.");
            }

            string prefix = $"{name}=";
            if (arg.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return ParseResult.Ok(new FlagToken(flag, arg[prefix.Length..], LastIndex: index));
            }
        }

        return ParseResult.Fail<FlagToken>($"Unknown argument '{arg}'.");
    }
}
