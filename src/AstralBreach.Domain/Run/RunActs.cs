namespace AstralBreach.Domain.Run;

/// <summary>A run is played through acts <see cref="First"/> to <see cref="Total"/>; beating the last act's boss wins it.</summary>
public static class RunActs
{
    public const int First = 1;
    public const int Total = 3;

    /// <summary>The acts a run is played in, in words, for a refusal of any other act to give as its reason.</summary>
    public static string PlayedRange { get; } = $"a run is played in Acts {First} to {Total}";

    public static bool IsAct(int actNumber) => actNumber is >= First and <= Total;

    /// <summary>Whether beating <paramref name="actNumber"/>'s boss leads on to another act instead of winning the run.</summary>
    public static bool HasNext(int actNumber) => actNumber < Total;

    public static bool IsLast(int actNumber) => actNumber == Total;
}
