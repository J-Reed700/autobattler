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
        float height = 74.0f,
        bool dimmed = false,
        Color? fadeColor = null)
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
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        rect.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        ApplyBannerShader(rect, accentColor, dimmed, fadeColor ?? AstralPalette.SurfaceBase);
        frame.AddChild(rect);
        return frame;
    }

    public static TextureRect CreateEmblemBadge(
        Texture2D texture,
        Color rimColor,
        float size = 40.0f,
        bool octagon = false)
    {
        var rect = new TextureRect
        {
            Texture = texture,
            CustomMinimumSize = new Vector2(size, size),
            Size = new Vector2(size, size),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            TextureFilter = CanvasItem.TextureFilterEnum.Nearest,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

        var mat = new ShaderMaterial { Shader = ClientShaders.MapMedallionClip };
        mat.SetShaderParameter("rim_color", rimColor);
        mat.SetShaderParameter("glow_color", rimColor);
        mat.SetShaderParameter("rim_width", 0.085f);
        mat.SetShaderParameter("is_octagon", octagon ? 1.0f : 0.0f);
        rect.Material = mat;
        return rect;
    }

    public static void ApplyBannerShader(
        TextureRect rect,
        Color accentColor,
        bool dimmed,
        Color fadeColor)
    {
        ArgumentNullException.ThrowIfNull(rect);
        var mat = rect.Material as ShaderMaterial ?? new ShaderMaterial();
        mat.Shader = ClientShaders.CardArtBanner;
        mat.SetShaderParameter("accent_color", accentColor);
        mat.SetShaderParameter("fade_color", fadeColor);
        mat.SetShaderParameter("desaturate", dimmed ? 0.72f : 0.0f);
        rect.Material = mat;
    }
}
