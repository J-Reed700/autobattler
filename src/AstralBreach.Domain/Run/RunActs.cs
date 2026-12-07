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

    public static bool IsAct(int actNumber) => actNumber is >= First and <= Total;

    /// <summary>Whether <paramref name="actNumber"/> is the Act 4 Mythic Breach gauntlet.</summary>
    public static bool IsMythicBreach(int actNumber) => actNumber == MythicFinal;

    /// <summary>Whether <paramref name="actNumber"/> is the Act 5 Void Dimension endgame.</summary>
    public static bool IsVoidDimension(int actNumber) => actNumber == Total;

    /// <summary>Whether beating <paramref name="actNumber"/>'s boss opens an extraction threshold instead of forcing onward.</summary>
    public static bool AllowsExtractionAfterBoss(int actNumber) => actNumber is StandardFinal or MythicFinal;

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
    public static bool HasNext(int actNumber) => actNumber < Total;

    public static bool IsLast(int actNumber) => actNumber == Total;

    /// <summary>Whether a run can end in victory in <paramref name="actNumber"/> (by extracting after <see cref="StandardFinal"/> or <see cref="MythicFinal"/>, or clearing <see cref="Total"/>).</summary>
    public static bool CanWinIn(int actNumber) => AllowsExtractionAfterBoss(actNumber) || IsLast(actNumber);

    /// <summary>The victory tier awarded for winning in <paramref name="actNumber"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> cannot end a run in victory.</exception>
    public static RunVictoryTier VictoryTierFor(int actNumber) => actNumber switch
    {
        StandardFinal => RunVictoryTier.Standard,
        MythicFinal => RunVictoryTier.Mythic,
        Total => RunVictoryTier.VoidAscendant,
        _ => throw new ArgumentOutOfRangeException(
            nameof(actNumber),
            actNumber,
            $"Act {actNumber} cannot end a run in victory; a run is won in Acts {StandardFinal}, {MythicFinal}, or {Total}.")
    };
}
