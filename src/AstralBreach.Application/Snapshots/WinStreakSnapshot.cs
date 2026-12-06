namespace AstralBreach.Application.Snapshots;

/// <summary>Current and all-time best consecutive victory streaks.</summary>
public sealed record WinStreakSnapshot(int Current, int Best);
