using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Centralizes tactile card frame StyleBoxes, circular metallic Energy Cost gems,
/// and shader-finished banner art styling for hand cards.
/// </summary>
internal static class CardFrameStyler
{
    public static StyleBoxFlat CreateCardShellStyle(
        Color typeColor,
        bool isSelected,
        bool isHovered,
        bool isAffordable,
        bool isHeroic)
    {
        Color bg = isSelected
            ? AstralPalette.SurfaceElevated
            : isAffordable
                ? (isHovered ? AstralPalette.SurfaceElevated : new Color(0.068f, 0.080f, 0.104f, 0.98f))
                : AstralPalette.SurfaceInset;

        Color border = isSelected
            ? AstralPalette.AccentBrassBright
            : isHovered
                ? typeColor.Lerp(AstralPalette.TextPrimary, 0.35f)
                : isHeroic
                    ? AstralPalette.AccentBrass.Darkened(0.15f)
                    : AstralPalette.HairlineStrong;

        int shadow = isSelected ? 16 : isHovered ? 12 : 7;
        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(bg, border, cornerRadius: 4, borderWidth: 1, shadowSize: shadow);
        style.ContentMarginLeft = 1f;
        style.ContentMarginRight = 1f;
        style.ContentMarginTop = 1f;
        style.ContentMarginBottom = 1f;
        return style;
    }

    public static StyleBoxFlat CreateEnergyGemStyle(bool hasEnoughEnergy)
    {
        Color bg = hasEnoughEnergy ? AstralPalette.AccentBrass : new Color(0.227f, 0.094f, 0.118f, 1.0f);
        Color rim = hasEnoughEnergy ? AstralPalette.AccentBrassBright : AstralPalette.EnemyAccent;

        var style = new StyleBoxFlat
        {
            BgColor = bg,
            BorderColor = rim,
            BorderWidthLeft = 2,
            BorderWidthRight = 2,
            BorderWidthTop = 2,
            BorderWidthBottom = 2,
            CornerRadiusTopLeft = 14,
            CornerRadiusTopRight = 14,
            CornerRadiusBottomLeft = 14,
            CornerRadiusBottomRight = 14,
            ShadowColor = new Color(0f, 0f, 0f, 0.45f),
            ShadowSize = 4,
            ShadowOffset = new Vector2(0f, 1f),
            ContentMarginLeft = 3f,
            ContentMarginRight = 3f,
            ContentMarginTop = 0f,
            ContentMarginBottom = 0f
        };
        return style;
    }

    public static void ApplyCardArt(
        ArtLibrary art,
        PanelContainer? portraitFrame,
        TextureRect? portraitRect,
        CardSnapshot card,
        Color typeColor,
        bool isAffordable,
        Color bodyBg)
    {
        if (portraitFrame is null || portraitRect is null)
        {
            return;
        }

        Texture2D? tex = art.ResolveCardArtwork(
            card.Profile.CardType,
            card.Payload.DeployUnitDefId,
            card.Payload.AugmentSlotCategory,
            card.Profile.Name,
            card.Profile.Description);

        portraitRect.Texture = tex is null ? null : ArtLibrary.WideVariant(tex);
        portraitRect.TextureFilter = CanvasItem.TextureFilterEnum.Nearest;
        portraitFrame.Visible = tex is not null;
        if (tex is not null)
        {
            CardBannerBuilder.ApplyBannerShader(portraitRect, typeColor, !isAffordable, bodyBg);
        }
    }
}
