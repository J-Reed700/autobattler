using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// A run is played through acts <see cref="First"/> to <see cref="Total"/>: beating <see cref="StandardFinal"/>'s boss
/// opens the Breach Threshold where the player may extract for a standard victory or descend into <see cref="MythicFinal"/>
/// (the Mythic Breach); beating <see cref="MythicFinal"/>'s boss opens the Void Portal where the player may extract for a
/// mythic victory or step into <see cref="Total"/> (the Void Dimension), whose boss awards Void Ascendant victory.
/// </summary>
public static class RunActs
{
    public const int First = 1;
    public const int StandardFinal = 3;
    public const int MythicFinal = 4;
    public const int Total = 5;

    /// <summary>The acts a run is played in, in words, for a refusal of any other act to give as its reason.</summary>
    public static string PlayedRange { get; } = $"a run is played in Acts {First} to {Total}";

    /// <summary>The acts a run can be won in, in words, for a refusal of a victory in any other act to give as its reason.</summary>
    public static string WinnableRange { get; } =
        $"a run is won only in Acts {string.Join(", ", Enumerable.Range(First, Total - First + 1).Where(CanWinIn))}";

    public static bool IsAct(int actNumber) => actNumber is >= First and <= Total;

    /// <summary>The transition threshold opened after beating <paramref name="completedActNumber"/>'s boss.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="completedActNumber"/> has no following act.</exception>
    public static ActTransitionKind TransitionKindAfter(int completedActNumber) => completedActNumber switch
    {
        >= First and < StandardFinal => ActTransitionKind.Standard,
        StandardFinal => ActTransitionKind.BreachThreshold,
        MythicFinal => ActTransitionKind.VoidPortal,
        _ => throw new ArgumentOutOfRangeException(
            nameof(completedActNumber),
            completedActNumber,
            $"Act {completedActNumber} does not transition to a next act.")
    };

    /// <summary>Whether beating <paramref name="actNumber"/>'s boss leads on to another act instead of winning the run directly.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not an act.</exception>
    public static bool HasNext(int actNumber)
    {
        if (!IsAct(actNumber))
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {PlayedRange}.");
        }

        return actNumber < Total;
    }

    /// <summary>
    /// Whether a run can end in victory in <paramref name="actNumber"/>: the last act's boss wins it, and an earlier act
    /// wins it when the transition its boss opens offers extraction.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not an act.</exception>
    public static bool CanWinIn(int actNumber)
    {
        if (!IsAct(actNumber))
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {PlayedRange}.");
        }

        return !HasNext(actNumber) || ActTransitionKinds.OffersExtraction(TransitionKindAfter(actNumber));
    }

    /// <summary>
    /// The victory tier a run that ended in <paramref name="actNumber"/> achieved: <see cref="RunVictoryTier.None"/> unless
    /// it <paramref name="won"/>.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">The run won in an act that cannot end a run in victory.</exception>
    public static RunVictoryTier VictoryTierOf(bool won, int actNumber) => won ? VictoryTierFor(actNumber) : RunVictoryTier.None;

    private static RunVictoryTier VictoryTierFor(int actNumber) => actNumber switch
    {
        StandardFinal => RunVictoryTier.Standard,
        MythicFinal => RunVictoryTier.Mythic,
        Total => RunVictoryTier.VoidAscendant,
        _ => throw new ArgumentOutOfRangeException(
            nameof(actNumber),
            actNumber,
            $"Act {actNumber} cannot end a run in victory; {WinnableRange}.")
    };
}
