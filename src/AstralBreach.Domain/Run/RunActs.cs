namespace AstralBreach.Domain.Run;

/// <summary>
/// A run is played through acts <see cref="First"/> to <see cref="Total"/>: beating <see cref="StandardFinal"/>'s boss
/// opens the Breach Threshold where the player may extract for a standard victory or descend into <see cref="Total"/>
/// (the Mythic Breach), whose boss awards a mythic victory.
/// </summary>
public static class RunActs
{
    public const int First = 1;
    public const int StandardFinal = 3;
    public const int Total = 4;

    /// <summary>The acts a run is played in, in words, for a refusal of any other act to give as its reason.</summary>
    public static string PlayedRange { get; } = $"a run is played in Acts {First} to {Total}";

    public static bool IsAct(int actNumber) => actNumber is >= First and <= Total;

    /// <summary>Whether <paramref name="actNumber"/> is the post-campaign Mythic Breach act.</summary>
    public static bool IsMythicBreach(int actNumber) => actNumber == Total;

    /// <summary>Whether beating <paramref name="actNumber"/>'s boss opens the Breach Threshold, allowing extraction for a standard victory.</summary>
    public static bool AllowsExtractionAfterBoss(int actNumber) => actNumber == StandardFinal;

    /// <summary>Whether beating <paramref name="actNumber"/>'s boss leads on to another act instead of winning the run directly.</summary>
    public static bool HasNext(int actNumber) => actNumber < Total;

    /// <summary>Whether a run can end in victory in <paramref name="actNumber"/> (by extracting after <see cref="StandardFinal"/> or clearing <see cref="Total"/>).</summary>
    public static bool CanWinIn(int actNumber) => AllowsExtractionAfterBoss(actNumber) || IsMythicBreach(actNumber);

    /// <summary>Whether an ended run achieved a Mythic victory by clearing the Act 4 Mythic Breach.</summary>
    public static bool IsMythicVictory(bool victory, int actNumber) => victory && IsMythicBreach(actNumber);
}
