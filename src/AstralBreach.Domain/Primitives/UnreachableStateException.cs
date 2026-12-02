using System.Diagnostics.CodeAnalysis;

namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Thrown when an aggregate is restored from a state the game's own rules can never produce, so restoring it would
/// start play somewhere no player could be. The message names the broken rule.
/// </summary>
public sealed class UnreachableStateException : Exception
{
    public UnreachableStateException(string message)
        : base(message)
    {
    }

    /// <exception cref="UnreachableStateException">The state breaks the rule.</exception>
    public static void ThrowUnless([DoesNotReturnIf(false)] bool ruleHolds, string brokenRule)
    {
        if (!ruleHolds)
        {
            throw new UnreachableStateException(brokenRule);
        }
    }
}
