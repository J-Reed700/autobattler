using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Leaderboard;

/// <summary>Color mappings for leaderboard grades and podium rank medals.</summary>
internal static class LeaderboardPalette
{
    public static Color GradeColor(RunGrade grade) => grade switch
    {
        RunGrade.SPlus => AstralPalette.TierApexGold,
        RunGrade.S => AstralPalette.AccentBrassBright,
        RunGrade.A => AstralPalette.PlayerAccent,
        RunGrade.B => AstralPalette.HpGreen,
        RunGrade.C => AstralPalette.TextSecondary,
        RunGrade.D => AstralPalette.TextDim,
        _ => throw new ArgumentOutOfRangeException(nameof(grade), grade, "Not a run grade.")
    };

    public static Color RankMedalColor(int rank) => rank switch
    {
        1 => AstralPalette.TierApexGold,
        2 => AstralPalette.PlayerAccent,
        3 => AstralPalette.AccentBrass,
        _ => AstralPalette.TextMuted
    };
}
