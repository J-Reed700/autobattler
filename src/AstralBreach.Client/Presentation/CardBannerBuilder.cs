using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Shared tactical artwork helpers for full-bleed card banners, shader-clipped medallion badges,
/// and glowing Hull HP bars across cards, shops, rewards, vaults, and room headers.
/// </summary>
public static class CardBannerBuilder
{
    private const string BannerShaderPath = "res://Shaders/card_art_banner.gdshader";
    private const string MedallionShaderPath = "res://Shaders/map_medallion_clip.gdshader";

    public static PanelContainer CreateArtBanner(
        Texture2D? texture,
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

        Texture2D? art = texture is null ? null : ArtRegistry.WideVariant(texture);
        var rect = new TextureRect
        {
            Texture = art,
            Visible = art is not null,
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
        Texture2D? texture,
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

        if (ArtRegistry.LoadShaderSafe(MedallionShaderPath) is { } shader)
        {
            var mat = new ShaderMaterial { Shader = shader };
            mat.SetShaderParameter("rim_color", rimColor);
            mat.SetShaderParameter("glow_color", rimColor);
            mat.SetShaderParameter("rim_width", 0.085f);
            mat.SetShaderParameter("is_octagon", octagon ? 1.0f : 0.0f);
            rect.Material = mat;
        }

        return rect;
    }

    public static void ApplyBannerShader(
        TextureRect rect,
        Color accentColor,
        bool dimmed,
        Color fadeColor)
    {
        ArgumentNullException.ThrowIfNull(rect);
        if (ArtRegistry.LoadShaderSafe(BannerShaderPath) is not { } shader)
        {
            return;
        }

        var mat = rect.Material as ShaderMaterial ?? new ShaderMaterial { Shader = shader };
        mat.Shader = shader;
        mat.SetShaderParameter("accent_color", accentColor);
        mat.SetShaderParameter("fade_color", fadeColor);
        mat.SetShaderParameter("desaturate", dimmed ? 0.72f : 0.0f);
        rect.Material = mat;
    }

    public static Control CreateHullBar(int currentHp, int maxHp, float width = 92.0f, float height = 5.0f)
    {
        float ratio = maxHp > 0 ? Mathf.Clamp(currentHp / (float)maxHp, 0.0f, 1.0f) : 0.0f;
        Color fillCol = ratio <= 0.35f ? AstralPalette.HpRed : AstralPalette.HpGreen;

        var track = new PanelContainer
        {
            CustomMinimumSize = new Vector2(width, height),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        StyleBoxFlat trackStyle = AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceInset, AstralPalette.Hairline, cornerRadius: 2, borderWidth: 1, shadowSize: 0);
        trackStyle.ContentMarginLeft = 1f;
        trackStyle.ContentMarginRight = 1f;
        trackStyle.ContentMarginTop = 1f;
        trackStyle.ContentMarginBottom = 1f;
        track.AddThemeStyleboxOverride("panel", trackStyle);

        var fillHost = new Control { MouseFilter = Control.MouseFilterEnum.Ignore };
        fillHost.SetAnchorsPreset(Control.LayoutPreset.FullRect);
        track.AddChild(fillHost);

        var fill = new ColorRect { Color = fillCol, MouseFilter = Control.MouseFilterEnum.Ignore };
        fill.SetAnchorsPreset(Control.LayoutPreset.LeftWide);
        fill.AnchorRight = ratio;
        fillHost.AddChild(fill);
        return track;
    }
}
