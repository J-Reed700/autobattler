using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>
/// The log's restrained BBCode colors, each written as the hex of the AstralPalette color it shows: muted
/// timestamps, crisp off-white actor names, and semantic accents for damage, crits, shields and kills.
/// </summary>
internal static class CombatLogInk
{
    public static readonly string Dim = Hex(AstralPalette.TextDim);
    public static readonly string Muted = Hex(AstralPalette.TextMuted);
    public static readonly string Secondary = Hex(AstralPalette.TextSecondary);
    public static readonly string Actor = Hex(AstralPalette.TextPrimary);
    public static readonly string Brass = Hex(AstralPalette.AccentBrass);
    public static readonly string BrassBright = Hex(AstralPalette.AccentBrassBright);
    public static readonly string Damage = Hex(AstralPalette.EnemyAccent);
    public static readonly string Shield = Hex(AstralPalette.ShieldCyan);
    public static readonly string Ally = Hex(AstralPalette.PlayerAccent);
    public static readonly string KillEnemy = Hex(AstralPalette.HpGreen);

    // ToHtml writes lowercase digits; the log has always written them in uppercase.
    private static string Hex(Color color) => "#" + color.ToHtml(includeAlpha: false).ToUpperInvariant();
}
