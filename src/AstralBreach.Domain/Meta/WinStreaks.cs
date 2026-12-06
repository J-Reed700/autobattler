namespace AstralBreach.Domain.Meta;

/// <summary>Current and all-time best consecutive victory streaks across expeditions.</summary>
public sealed record WinStreaks(int Current, int Best)
{
    public static WinStreaks Empty { get; } = new(0, 0);

    public WinStreaks AfterVictory() => new(Current + 1, Math.Max(Best, Current + 1));

    public WinStreaks AfterDefeat() => this with { Current = 0 };
}
