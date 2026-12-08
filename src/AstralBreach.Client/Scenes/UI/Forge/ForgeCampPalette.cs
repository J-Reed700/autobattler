using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>The forge's own colors.</summary>
internal static class ForgeCampPalette
{
    /// <summary>The forge's panel: the base surface, letting a little more of the forge's backdrop through.</summary>
    public static readonly Color PanelFill = new(AstralPalette.SurfaceBase, 0.86f);

    /// <summary>Tint on an ascendable unit row that cannot be afforded under the selected tribute.</summary>
    public static readonly Color UnaffordableTint = new(0.70f, 0.70f, 0.74f, 0.85f);
}
