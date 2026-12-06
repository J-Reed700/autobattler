namespace AstralBreach.Application.Snapshots;

/// <summary>Cumulative battles won and elites slain across a commander's career.</summary>
public sealed record CommanderCombatTotalsSnapshot(int TotalBattlesWon, int TotalElitesDefeated);
