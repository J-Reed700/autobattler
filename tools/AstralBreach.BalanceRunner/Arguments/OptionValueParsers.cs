using System.Collections.Immutable;
using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Arguments;

/// <summary>Reads the value given for each flag; each method says in its failure message what the flag accepts.</summary>
internal static class OptionValueParsers
{
    public static ParseResult<BalanceSuiteKind> Suite(string text) => text.ToLowerInvariant() switch
    {
        "encounters" => ParseResult.Ok(BalanceSuiteKind.Encounters),
        "units" => ParseResult.Ok(BalanceSuiteKind.Units),
        "cards" => ParseResult.Ok(BalanceSuiteKind.Cards),
        "drafts" => ParseResult.Ok(BalanceSuiteKind.Drafts),
        "all" => ParseResult.Ok(BalanceSuiteKind.All),
        _ => ParseResult.Fail<BalanceSuiteKind>($"Invalid suite '{text}'. Expected encounters, units, cards, drafts, or all.")
    };

    public static ParseResult<int> Trials(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int trials) && trials > 0
            ? ParseResult.Ok(trials)
            : ParseResult.Fail<int>("Invalid value for --trials. Expected a positive integer.");

    public static ParseResult<ImmutableArray<BattleModeKind>> Modes(string text) => text.ToLowerInvariant() switch
    {
        "tactical" => ParseResult.Ok<ImmutableArray<BattleModeKind>>([BattleModeKind.TacticalClash]),
        "blitz" => ParseResult.Ok<ImmutableArray<BattleModeKind>>([BattleModeKind.RealtimeBlitz]),
        "both" => ParseResult.Ok<ImmutableArray<BattleModeKind>>([BattleModeKind.TacticalClash, BattleModeKind.RealtimeBlitz]),
        _ => ParseResult.Fail<ImmutableArray<BattleModeKind>>($"Invalid mode '{text}'. Expected tactical, blitz, or both.")
    };

    /// <summary>The act to run, or null for every act.</summary>
    public static ParseResult<int?> Act(string text) => text.ToLowerInvariant() switch
    {
        "all" => ParseResult.Ok<int?>(null),
        "1" => ParseResult.Ok<int?>(1),
        "2" => ParseResult.Ok<int?>(2),
        "3" => ParseResult.Ok<int?>(3),
        _ => ParseResult.Fail<int?>($"Invalid act '{text}'. Expected 1, 2, 3, or all.")
    };

    /// <summary>A Breach Depth the content scales to; one outside that range is rejected, not clamped.</summary>
    public static ParseResult<int> Depth(string text) =>
        int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int depth)
        && depth is >= BreachDepthModifiers.MinBreachDepth and <= BreachDepthModifiers.MaxBreachDepth
            ? ParseResult.Ok(depth)
            : ParseResult.Fail<int>(
                $"Invalid value for --depth. Expected an integer from {BreachDepthModifiers.MinBreachDepth} to {BreachDepthModifiers.MaxBreachDepth}.");
}
