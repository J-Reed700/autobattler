namespace AstralBreach.Application.Rules;

/// <summary>Base progression points per floor, battle, elite, boss, clear bonus, and max hull integrity bonus.</summary>
public sealed record ScoreBaseFigures(
    int PerFloorCleared,
    int PerBattleWon,
    int PerEliteDefeated,
    int PerBossDefeated,
    int VictoryBonus,
    int MaxHullIntegrityBonus);
