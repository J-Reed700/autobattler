using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CombatLog;

/// <summary>The combat log panel's own colors.</summary>
internal static class CombatLogPalette
{
    /// <summary>The panel's matte backing: the inset surface, a little more see-through.</summary>
    public static readonly Color Backdrop = AstralPalette.SurfaceInset with { A = 0.92f };
}
