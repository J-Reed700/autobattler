using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Live Commander portrait marker perched above the player's current sector node (or launch bay)
/// with a gentle floating beacon motion.
/// </summary>
internal sealed partial class StarChartCommanderPin : Control
{
    private const string MedallionShaderPath = "res://Shaders/map_medallion_clip.gdshader";
    private const float PinSize = 42.0f;

    private readonly TextureRect _portraitRect;
    private readonly Label _chevron;
    private Vector2 _anchorCenter;
    private float _bobTime;

    public StarChartCommanderPin()
    {
        Size = new Vector2(PinSize, PinSize + 14f);
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 20;

        _portraitRect = new TextureRect
        {
            Size = new Vector2(PinSize, PinSize),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore
        };

        Shader? shader = ArtRegistry.LoadShaderSafe(MedallionShaderPath);
        if (shader is not null)
        {
            var mat = new ShaderMaterial { Shader = shader };
            mat.SetShaderParameter("rim_color", AstralPalette.AccentBrassBright);
            mat.SetShaderParameter("glow_color", AstralPalette.PlayerAccent);
            mat.SetShaderParameter("rim_width", 0.048f);
            mat.SetShaderParameter("is_octagon", 0.0f);
            _portraitRect.Material = mat;
        }

        AddChild(_portraitRect);

        _chevron = new Label
        {
            Text = "▼",
            Position = new Vector2(0f, PinSize - 2f),
            CustomMinimumSize = new Vector2(PinSize, 14f),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(_chevron, 10, new Color(0.66f, 0.14f, 0.12f, 1.0f), bold: true);
        _chevron.AddThemeColorOverride("font_shadow_color", new Color(0.95f, 0.89f, 0.74f, 0.90f));
        _chevron.AddThemeConstantOverride("shadow_outline_size", 3);
        AddChild(_chevron);
    }

    public void UpdatePin(UnitDefId commanderUnitDefId, Vector2 anchorCenter)
    {
        _portraitRect.Texture = ArtRegistry.GetUnitPortrait(commanderUnitDefId);
        _anchorCenter = anchorCenter;
        Visible = _portraitRect.Texture is not null;
        ApplyBobPosition();
    }

    public override void _Process(double delta)
    {
        if (!Visible)
        {
            return;
        }

        _bobTime += (float)delta;
        ApplyBobPosition();
    }

    private void ApplyBobPosition()
    {
        float bobY = Mathf.Sin(_bobTime * 3.0f) * 3.2f;
        Position = new Vector2(_anchorCenter.X - PinSize * 0.5f, _anchorCenter.Y - Size.Y + bobY);
    }
}
