using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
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
        bool isHeroic) =>
        CreateCardShellStyle(typeColor, isSelected, isHovered, isAffordable, isHeroic, HeroicCardCosmetic.None);

    public static StyleBoxFlat CreateCardShellStyle(
        Color typeColor,
        bool isSelected,
        bool isHovered,
        bool isAffordable,
        bool isHeroic,
        HeroicCardCosmetic cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        Color bg = isSelected
            ? AstralPalette.SurfaceElevated
            : isAffordable
                ? (isHovered ? AstralPalette.SurfaceElevated : new Color(0.068f, 0.080f, 0.104f, 0.98f))
                : AstralPalette.SurfaceInset;

        Color border = ResolveShellBorder(typeColor, isSelected, isHovered, isHeroic, cosmetic);
        int shadow = isSelected ? 16 : isHovered ? 12 : (isHeroic && cosmetic.HasStyle ? 10 : 7);
        StyleBoxFlat style = AstralUiKit.MakeTacticalPanel(bg, border, cornerRadius: 4, borderWidth: 1, shadowSize: shadow);
        style.ContentMarginLeft = 1f;
        style.ContentMarginRight = 1f;
        style.ContentMarginTop = 1f;
        style.ContentMarginBottom = 1f;
        return style;
    }

    public static Color ResolveHeroicStripColor(Color baseStrip, bool isAffordable, bool isHeroic, HeroicCardCosmetic cosmetic)
    {
        ArgumentNullException.ThrowIfNull(cosmetic);
        if (!isHeroic || !cosmetic.HasStyle)
        {
            return baseStrip;
        }

        Color accent = HeroicBorderAccent(cosmetic);
        return isAffordable ? accent : accent.Darkened(0.45f);
    }

    public static StyleBoxFlat CreateEnergyGemStyle(bool hasEnoughEnergy)
    {
        Color bg = hasEnoughEnergy ? AstralPalette.AccentBrass : new Color(0.227f, 0.094f, 0.118f, 1.0f);
        Color rim = hasEnoughEnergy ? AstralPalette.AccentBrassBright : AstralPalette.EnemyAccent;

        return new StyleBoxFlat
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
    }

    public static void ApplyCardArt(
        ArtLibrary art,
        PanelContainer portraitFrame,
        TextureRect portraitRect,
        CardSnapshot card,
        Color typeColor,
        bool isAffordable,
        Color bodyBg) =>
        ApplyCardArt(
            art,
            portraitFrame,
            portraitRect,
            card,
            new CardFrameLook(typeColor, isAffordable, card.Profile.IsHero, typeColor, bodyBg, Colors.White),
            HeroicCardCosmetic.None);

    public static void ApplyCardArt(
        ArtLibrary art,
        PanelContainer portraitFrame,
        TextureRect portraitRect,
        CardSnapshot card,
        CardFrameLook frame,
        HeroicCardCosmetic cosmetic)
    {
        ArgumentNullException.ThrowIfNull(frame);
        ArgumentNullException.ThrowIfNull(cosmetic);
        Texture2D tex = art.ResolveCardArtwork(
            card.Profile.CardType,
            card.Payload.DeployUnitDefId,
            CardSlot.Of(card),
            card.Profile.Name,
            card.Profile.Description);

        portraitRect.Texture = ArtLibrary.WideVariant(tex);
        portraitFrame.Visible = true;
        CardBannerBuilder.ApplyBannerShader(
            portraitRect,
            frame.TypeColor,
            frame.IsAffordable ? BannerBrightness.Lit : BannerBrightness.Dimmed,
            frame.Body);
        if (card.Profile.IsHero)
        {
            CardBannerBuilder.ApplyHeroicFoil(portraitRect, cosmetic.Frame, cosmetic.ActiveSet);
        }
    }

    private static Color ResolveShellBorder(
        Color typeColor,
        bool isSelected,
        bool isHovered,
        bool isHeroic,
        HeroicCardCosmetic cosmetic)
    {
        if (isSelected)
        {
            return AstralPalette.AccentBrassBright;
        }

        if (isHeroic && cosmetic.HasStyle)
        {
            Color heroic = HeroicBorderAccent(cosmetic);
            return isHovered ? heroic.Lerp(AstralPalette.TextPrimary, 0.30f) : heroic;
        }

        return isHovered
            ? typeColor.Lerp(AstralPalette.TextPrimary, 0.35f)
            : isHeroic
                ? AstralPalette.AccentBrass.Darkened(0.15f)
                : AstralPalette.HairlineStrong;
    }

    private static Color HeroicBorderAccent(HeroicCardCosmetic cosmetic)
    {
        if (cosmetic.Frame is { } frame)
        {
            return CosmeticColor.Primary(frame).Lerp(CosmeticColor.Secondary(frame), 0.35f);
        }

        return CosmeticColor.ForSet(cosmetic.ActiveSet!.SetId);
    }
}
