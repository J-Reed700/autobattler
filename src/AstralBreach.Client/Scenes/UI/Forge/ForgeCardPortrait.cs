using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A deck card's art on the forge, faded into the card's surface.</summary>
internal static class ForgeCardPortrait
{
    /// <summary>Adds the card's art to <paramref name="parent"/> as a banner as wide as the parent lets it be.</summary>
    public static void AddBanner(ArtLibrary art, Node parent, CardArtSubject portrait, float height)
    {
        ArgumentNullException.ThrowIfNull(parent);
        parent.AddChild(Create(art, portrait, height));
    }

    /// <summary>Adds the card's art to <paramref name="parent"/> framed at its own size, a little wider than tall.</summary>
    public static void AddFramed(ArtLibrary art, Node parent, CardArtSubject portrait, float size)
    {
        ArgumentNullException.ThrowIfNull(parent);
        PanelContainer banner = Create(art, portrait, size);
        banner.CustomMinimumSize = new Vector2(size + 12f, size);
        banner.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        parent.AddChild(banner);
    }

    private static PanelContainer Create(ArtLibrary art, CardArtSubject portrait, float size)
    {
        ArgumentNullException.ThrowIfNull(portrait);
        Texture2D tex = art.ResolveCardArtwork(
            portrait.Type, portrait.DeployUnit, null, portrait.Name, portrait.Description, portrait.StartingStage);
        return CardBannerBuilder.CreateArtBanner(tex, AstralPalette.ForCardType(portrait.Type), size, BannerBrightness.Lit, AstralPalette.SurfaceElevated);
    }
}
