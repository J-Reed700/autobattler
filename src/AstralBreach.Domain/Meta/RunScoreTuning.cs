using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Meta;

/// <summary>Single owner of all expedition scoring weights, feat thresholds, and grade cutoffs.</summary>
public static class RunScoreTuning
{
    public const int PointsPerFloorCleared = 15;
    public const int PointsPerBattleWon = 25;
    public const int PointsPerEliteDefeated = 120;
    public const int PointsPerBossDefeated = 250;
    public const int VictoryBonus = 600;
    public const int MaxHullIntegrityBonus = 300;
    public const int PointsPerRelic = 45;
    public const int PointsPerUpgradedCard = 20;
    public const int PointsPerEnchantedCard = 35;
    public const int PointsPerEquippedGear = 25;
    public const int SalvagePerPoint = 2;

    public const int ApexDepthClearBonus = 500;
    public const int UnbrokenHullBonus = 350;
    public const int EliteHunterThreshold = 4;
    public const int EliteHunterBonus = 250;
    public const int LeanDoctrineMaxDeckSize = 14;
    public const int LeanDoctrineBonus = 200;
    public const int RelicSovereignThreshold = 6;
    public const int RelicSovereignBonus = 200;
    public const int MasterForgedThreshold = 6;
    public const int MasterForgedBonus = 175;
    public const int BlitzCommanderBonus = 150;
    public const int VaultTycoonThreshold = 250;
    public const int VaultTycoonBonus = 150;

    public const int GradeSPlusMin = 5000;
    public const int GradeSMin = 3600;
    public const int GradeAMin = 2500;
    public const int GradeBMin = 1600;
    public const int GradeCMin = 900;

    /// <summary>Minimum score thresholds ordered from highest rank band to lowest thresholded band.</summary>
    public static ImmutableArray<(RunGrade Grade, int MinScore)> GradeThresholds { get; } =
    [
        (RunGrade.SPlus, GradeSPlusMin),
        (RunGrade.S, GradeSMin),
        (RunGrade.A, GradeAMin),
        (RunGrade.B, GradeBMin),
        (RunGrade.C, GradeCMin)
    ];
}
