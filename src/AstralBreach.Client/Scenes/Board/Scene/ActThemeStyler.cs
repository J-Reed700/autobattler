using AstralBreach.Client.Scenes.Board.Lighting;

namespace AstralBreach.Client.Scenes.Board.Scene;

/// <summary>Restyles the board for an act: the sky shader's palette, the key and rim lights, and the monoliths' runes.</summary>
internal static class ActThemeStyler
{
    public static void Apply(ActTheme theme, BoardBackdrop backdrop, PolarityLighting lighting)
    {
        backdrop.Sky.ShowPalette(theme.Sky);

        lighting.SetActColors(theme.KeyLight, theme.PlayerRim);
        lighting.SnapToTarget();
        backdrop.Lights.Show(lighting);
        backdrop.Lights.ShowEnemyRim(theme.EnemyRim);

        backdrop.Monoliths.ShowRunes(theme.LeftRunes, theme.RightRunes);
    }
}
