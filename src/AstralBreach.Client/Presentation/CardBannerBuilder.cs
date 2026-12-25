using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Shared tactical artwork helpers for full-bleed card banners and shader-clipped medallion badges
/// across cards, shops, rewards, vaults, and room headers.
/// </summary>
public static class CardBannerBuilder
{
    public static PanelContainer CreateArtBanner(
        Texture2D texture,
        Color accentColor,
        float height,
        BannerBrightness brightness,
        Color fadeColor)
    {
        var frame = new PanelContainer
        {
            CustomMinimumSize = new Vector2(0f, height),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            ClipChildren = CanvasItem.ClipChildrenMode.AndDraw,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleBoxFlat frameStyle = AstralUiKit.MakeInsetTrayStyle(AstralPalette.Hairline, cornerRadius: 2);
        frameStyle.ContentMarginLeft = 0f;
        frameStyle.ContentMarginRight = 0f;
        frameStyle.ContentMarginTop = 0f;
        frameStyle.ContentMarginBottom = 0f;
        frame.AddThemeStyleboxOverride("panel", frameStyle);

        var rect = new TextureRect
        {
            Texture = ArtLibrary.WideVariant(texture),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        rect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        ApplyBannerShader(rect, accentColor, brightness, fadeColor);
        frame.AddChild(rect);
        return frame;
    }

    public static TextureRect CreateEmblemBadge(
        Texture2D texture,
        Color rimColor,
        float size = 40.0f)
    {
        var rect = new TextureRect
        {
            Texture = texture,
            CustomMinimumSize = new Vector2(size, size),
            Size = new Vector2(size, size),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        var mat = new ShaderMaterial { Shader = ClientShaders.MapMedallionClip };
        mat.SetShaderParameter("rim_color", rimColor);
        mat.SetShaderParameter("glow_color", rimColor);
        mat.SetShaderParameter("rim_width", 0.085f);
        rect.Material = mat;
        return rect;
    }

    public static void ApplyBannerShader(
        TextureRect rect,
        Color accentColor,
        BannerBrightness brightness,
        Color fadeColor)
    {
        ArgumentNullException.ThrowIfNull(rect);
        var mat = rect.Material as ShaderMaterial ?? new ShaderMaterial();
        mat.Shader = ClientShaders.CardArtBanner;
        mat.SetShaderParameter("accent_color", accentColor);
        mat.SetShaderParameter("fade_color", fadeColor);
        float desaturate = brightness switch
        {
            BannerBrightness.Lit => 0.0f,
            BannerBrightness.Dimmed => 0.72f,
            _ => throw new ArgumentOutOfRangeException(nameof(brightness), brightness, "Unsupported banner brightness.")
        };
        mat.SetShaderParameter("desaturate", desaturate);
        mat.SetShaderParameter("foil_strength", 0.0f);
        rect.Material = mat;
    }

    /// <summary>
    /// Tints the foil of the banner <paramref name="rect"/> by the worn <paramref name="frame"/>, or by the resonant
    /// <paramref name="activeSet"/> when no frame is worn, and clears it when neither is. The rect's banner shader must
    /// already be applied.
    /// </summary>
    /// <exception cref="InvalidOperationException">The rect has no banner shader.</exception>
    public static void ApplyHeroicFoil(
        TextureRect rect,
        HeroCosmeticDefinition? frame,
        ActiveCosmeticSetSnapshot? activeSet)
    {
        ArgumentNullException.ThrowIfNull(rect);
        if (rect.Material is not ShaderMaterial mat)
        {
            throw new InvalidOperationException("The banner has no shader to carry a foil; apply the banner shader first.");
        }

        if (frame is null && activeSet is null)
        {
            mat.SetShaderParameter("foil_strength", 0.0f);
            return;
        }

        if (frame is not null)
        {
            CosmeticStyles.RequireSlot(frame.Look.Style, CosmeticSlot.Frame);
        }

        Color primary = frame is not null ? CosmeticColor.Primary(frame) : CosmeticColor.ForSet(activeSet!.SetId);
        Color secondary = frame is not null ? CosmeticColor.Secondary(frame) : primary.Lightened(0.28f);
        mat.SetShaderParameter("foil_primary", primary);
        mat.SetShaderParameter("foil_secondary", secondary);
        mat.SetShaderParameter("foil_strength", CosmeticSheen.FoilStrength(CosmeticSheen.GradeOf(activeSet, frame)));
    }
}
