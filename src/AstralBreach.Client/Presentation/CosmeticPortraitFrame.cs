using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// Universal shared Commander portrait frame consuming equipped Frame + Crown + Aura + ActiveSet:
/// draws a dual-tone beveled border, subtle corner halo glow, top crown crest jewel, and Mythic/Set shimmer.
/// </summary>
public sealed partial class CosmeticPortraitFrame : Control
{
    private readonly PanelContainer _panel;
    private readonly StyleBoxFlat _baseStyle;
    private readonly TextureRect _portrait;
    private readonly ColorRect _shaderOverlay;

    public CosmeticPortraitFrame(
        float size,
        Color? defaultBorderColor = null,
        float margin = 1.0f,
        TextureRect.StretchModeEnum stretchMode = TextureRect.StretchModeEnum.KeepAspectCentered)
    {
        CustomMinimumSize = new Vector2(size, size);
        SizeFlagsVertical = SizeFlags.ShrinkCenter;
        MouseFilter = MouseFilterEnum.Ignore;

        _panel = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            ClipChildren = ClipChildrenMode.AndDraw
        };
        _panel.SetAnchorsPreset(LayoutPreset.FullRect);
        _baseStyle = AstralUiKit.MakeInsetTrayStyle(defaultBorderColor ?? AstralPalette.Hairline, cornerRadius: 2);
        _baseStyle.ContentMarginLeft = margin;
        _baseStyle.ContentMarginRight = margin;
        _baseStyle.ContentMarginTop = margin;
        _baseStyle.ContentMarginBottom = margin;
        _panel.AddThemeStyleboxOverride("panel", _baseStyle);
        AddChild(_panel);

        _portrait = new TextureRect
        {
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = stretchMode,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _panel.AddChild(_portrait);

        _shaderOverlay = new ColorRect
        {
            MouseFilter = MouseFilterEnum.Ignore,
            Color = Colors.White,
            Visible = false
        };
        _shaderOverlay.SetAnchorsPreset(LayoutPreset.FullRect);
        AddChild(_shaderOverlay);
    }

    public void SetPortrait(Texture2D texture)
    {
        ArgumentNullException.ThrowIfNull(texture);
        _portrait.Texture = texture;
    }

    public void SetDefaultBorder(Color borderColor) => _baseStyle.BorderColor = borderColor;

    public void ApplyCosmetics(CommanderCosmeticLook look)
    {
        ArgumentNullException.ThrowIfNull(look);
        bool active = look.Frame is not null || look.Aura is not null || look.Crown is not null || look.ActiveSet is { HasResonance: true };
        _shaderOverlay.Visible = active;
        if (!active)
        {
            return;
        }

        ShaderMaterial mat = EnsureMaterial();
        ApplyFrameUniforms(mat, look.Frame, look.ActiveSet);
        ApplyAuraUniforms(mat, look.Aura);
        ApplyCrownUniforms(mat, look.Crown);
        mat.SetShaderParameter("shimmer_strength", ComputeShimmer(look));
    }

    private ShaderMaterial EnsureMaterial()
    {
        if (_shaderOverlay.Material is ShaderMaterial existing)
        {
            return existing;
        }

        var created = new ShaderMaterial { Shader = ClientShaders.CosmeticPortraitFrame };
        _shaderOverlay.Material = created;
        return created;
    }

    private static void ApplyFrameUniforms(ShaderMaterial mat, HeroCosmeticDefinition? frame, Application.Snapshots.ActiveCosmeticSetSnapshot? activeSet)
    {
        if (frame is not null)
        {
            mat.SetShaderParameter("has_frame", 1.0f);
            mat.SetShaderParameter("frame_primary", CosmeticColor.Primary(frame));
            mat.SetShaderParameter("frame_secondary", CosmeticColor.Secondary(frame));
            mat.SetShaderParameter("frame_style", CosmeticColor.StyleVariant(frame.Look.Style));
        }
        else if (activeSet is { HasResonance: true })
        {
            Color setCol = CosmeticColor.ForSet(activeSet.SetId);
            mat.SetShaderParameter("has_frame", 1.0f);
            mat.SetShaderParameter("frame_primary", setCol);
            mat.SetShaderParameter("frame_secondary", setCol.Lightened(0.25f));
            mat.SetShaderParameter("frame_style", 0);
        }
        else
        {
            mat.SetShaderParameter("has_frame", 0.0f);
        }
    }

    private static void ApplyAuraUniforms(ShaderMaterial mat, HeroCosmeticDefinition? aura)
    {
        mat.SetShaderParameter("has_aura", aura is not null ? 1.0f : 0.0f);
        if (aura is not null)
        {
            mat.SetShaderParameter("aura_primary", CosmeticColor.Primary(aura));
            mat.SetShaderParameter("aura_secondary", CosmeticColor.Secondary(aura));
        }
    }

    private static void ApplyCrownUniforms(ShaderMaterial mat, HeroCosmeticDefinition? crown)
    {
        mat.SetShaderParameter("has_crown", crown is not null ? 1.0f : 0.0f);
        if (crown is not null)
        {
            mat.SetShaderParameter("crown_primary", CosmeticColor.Primary(crown));
            mat.SetShaderParameter("crown_secondary", CosmeticColor.Secondary(crown));
        }
    }

    private static float ComputeShimmer(CommanderCosmeticLook look)
    {
        if (look.ActiveSet is { IsComplete: true } || look.Frame?.Rarity == CosmeticRarity.Mythic || look.Crown?.Rarity == CosmeticRarity.Mythic)
        {
            return 0.90f;
        }

        if (look.ActiveSet is { HasResonance: true } || look.Frame?.Rarity == CosmeticRarity.Rare || look.Crown?.Rarity == CosmeticRarity.Rare)
        {
            return 0.50f;
        }

        return 0.0f;
    }
}
