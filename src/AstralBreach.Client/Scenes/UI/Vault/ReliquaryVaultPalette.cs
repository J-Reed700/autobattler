using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The reliquary vault's own colors.</summary>
internal static class ReliquaryVaultPalette
{
    /// <summary>The dossier panel: the base surface, letting a little more of the backdrop through.</summary>
    public static readonly Color DossierFill = new(AstralPalette.SurfaceBase, 0.86f);

    /// <summary>The tint that greys out a column holding no spoil.</summary>
    public static readonly Color ClosedColumnTint = new(0.68f, 0.70f, 0.75f, 0.62f);
}
