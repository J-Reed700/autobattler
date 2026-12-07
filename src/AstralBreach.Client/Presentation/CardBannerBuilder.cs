using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Shared tactical artwork helpers for full-bleed card banners, shader-clipped medallion badges,
/// and glowing Hull HP bars across cards, shops, rewards, vaults, and room headers.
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
        mat.SetShaderParameter("desaturate", brightness == BannerBrightness.Dimmed ? 0.72f : 0.0f);
        mat.SetShaderParameter("foil_strength", 0.0f);
        rect.Material = mat;
    }

    public static void ApplyHeroicFoil(
        TextureRect rect,
        HeroCosmeticDefinition? frame,
        ActiveCosmeticSetSnapshot? activeSet)
    {
        ArgumentNullException.ThrowIfNull(rect);
        if (rect.Material is not ShaderMaterial mat)
        {
            return;
        }

        if (frame is null && activeSet is not { HasResonance: true })
        {
            mat.SetShaderParameter("foil_strength", 0.0f);
            return;
        }

        Color primary = frame is not null ? CosmeticColor.Primary(frame) : CosmeticColor.ForSet(activeSet!.SetId);
        Color secondary = frame is not null ? CosmeticColor.Secondary(frame) : primary.Lightened(0.28f);
        float strength = activeSet is { IsComplete: true } || frame?.Rarity == CosmeticRarity.Mythic
            ? 0.90f
            : activeSet is { HasResonance: true } || frame?.Rarity == CosmeticRarity.Rare
                ? 0.68f
                : 0.52f;
        mat.SetShaderParameter("foil_primary", primary);
        mat.SetShaderParameter("foil_secondary", secondary);
        mat.SetShaderParameter("foil_strength", strength);
    }
}
