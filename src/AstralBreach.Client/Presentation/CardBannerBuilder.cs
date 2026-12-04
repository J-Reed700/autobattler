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
            TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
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
            TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps,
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
        rect.Material = mat;
    }
}
