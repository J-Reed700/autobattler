using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>A deck card's art on the forge, faded into the card's surface; a card with no art shows none.</summary>
internal static class ForgeCardPortrait
{
    /// <summary>Adds the card's art to <paramref name="parent"/> as a banner as wide as the parent lets it be.</summary>
    public static void AddBanner(ArtLibrary art, Node parent, CardArtSubject portrait, float height)
    {
        ArgumentNullException.ThrowIfNull(parent);
        if (Create(art, portrait, height) is PanelContainer banner)
        {
            parent.AddChild(banner);
        }
    }

    /// <summary>Adds the card's art to <paramref name="parent"/> framed at its own size, a little wider than tall.</summary>
    public static void AddFramed(ArtLibrary art, Node parent, CardArtSubject portrait, float size)
    {
        ArgumentNullException.ThrowIfNull(parent);
        if (Create(art, portrait, size) is not PanelContainer banner)
        {
            return;
        }

        banner.CustomMinimumSize = new Vector2(size + 12f, size);
        banner.SizeFlagsHorizontal = Control.SizeFlags.ShrinkCenter;
        parent.AddChild(banner);
    }

    private static PanelContainer? Create(ArtLibrary art, CardArtSubject portrait, float size)
    {
        ArgumentNullException.ThrowIfNull(portrait);
        Texture2D? tex = art.ResolveCardArtwork(portrait.Type, portrait.DeployUnit, null, portrait.Name, portrait.Description);
        return tex is null
            ? null
            : CardBannerBuilder.CreateArtBanner(tex, AstralPalette.ForCardType(portrait.Type), size, fadeColor: AstralPalette.SurfaceElevated);
    }
}
