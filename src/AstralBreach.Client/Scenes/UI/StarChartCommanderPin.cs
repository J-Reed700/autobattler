using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Live Commander portrait marker perched above the player's current sector node (or launch bay)
/// with a gentle floating beacon motion, cosmetic medallion rim/glow, and optional crown crest.
/// </summary>
internal sealed partial class StarChartCommanderPin : Control
{
    private const float PinSize = 42.0f;
    private const float CrestSize = 16.0f;

    private readonly ArtLibrary _art;
    private readonly TextureRect _portraitRect;
    private readonly ShaderMaterial _medallionMaterial;
    private readonly Control _crestHost;
    private readonly Label _chevron;
    private CosmeticDefId? _shownCrownId;
    private Vector2 _anchorCenter;
    private float _bobTime;

    public StarChartCommanderPin(ArtLibrary art)
    {
        _art = art;
        Size = new Vector2(PinSize, PinSize + 14f);
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 20;

        (_portraitRect, _medallionMaterial) = CreateMedallionPortrait(this);
        _crestHost = CreateCrestHost(this);
        _chevron = CreateChevron(this);
    }

    private static (TextureRect Portrait, ShaderMaterial Material) CreateMedallionPortrait(Control host)
    {
        var rect = new TextureRect
        {
            Size = new Vector2(PinSize, PinSize),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        var mat = new ShaderMaterial { Shader = ClientShaders.MapMedallionClip };
        mat.SetShaderParameter("rim_color", AstralPalette.AccentBrassBright);
        mat.SetShaderParameter("glow_color", AstralPalette.PlayerAccent);
        mat.SetShaderParameter("rim_width", 0.048f);
        mat.SetShaderParameter("is_octagon", 0.0f);
        rect.Material = mat;
        host.AddChild(rect);
        return (rect, mat);
    }

    private static Control CreateCrestHost(Control host)
    {
        var crestHost = new Control
        {
            Position = new Vector2((PinSize - CrestSize) * 0.5f, -7.0f),
            Size = new Vector2(CrestSize, CrestSize),
            MouseFilter = MouseFilterEnum.Ignore,
            Visible = false
        };
        host.AddChild(crestHost);
        return crestHost;
    }

    private static Label CreateChevron(Control host)
    {
        var chevron = new Label
        {
            Text = "▼",
            Position = new Vector2(0f, PinSize - 2f),
            CustomMinimumSize = new Vector2(PinSize, 14f),
            HorizontalAlignment = HorizontalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(chevron, 10, new Color(0.66f, 0.14f, 0.12f, 1.0f), bold: true);
        chevron.AddThemeColorOverride("font_shadow_color", new Color(0.95f, 0.89f, 0.74f, 0.90f));
        chevron.AddThemeConstantOverride("shadow_outline_size", 3);
        host.AddChild(chevron);
        return chevron;
    }

    public void UpdatePin(UnitDefId commanderUnitDefId, Vector2 anchorCenter) =>
        UpdatePin(commanderUnitDefId, anchorCenter, CommanderCosmeticLook.Empty);

    public void UpdatePin(UnitDefId commanderUnitDefId, Vector2 anchorCenter, CommanderCosmeticLook cosmetics)
    {
        ArgumentNullException.ThrowIfNull(cosmetics);
        _portraitRect.Texture = _art.GetUnitPortrait(commanderUnitDefId);
        ApplyCosmetics(cosmetics);
        _anchorCenter = anchorCenter;
        Visible = true;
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

    private void ApplyCosmetics(CommanderCosmeticLook cosmetics)
    {
        (Color rim, Color glow) = ResolveMedallionColors(cosmetics);
        _medallionMaterial.SetShaderParameter("rim_color", rim);
        _medallionMaterial.SetShaderParameter("glow_color", glow);

        if (cosmetics.Crown is { } crown)
        {
            if (_shownCrownId != crown.Id)
            {
                _shownCrownId = crown.Id;
                NodeChildren.Clear(_crestHost);
                _crestHost.AddChild(CosmeticVisualBadge.Build(crown, unlocked: true, worn: true, size: CrestSize));
            }

            _crestHost.Visible = true;
        }
        else if (_shownCrownId is not null || _crestHost.Visible)
        {
            _shownCrownId = null;
            NodeChildren.Clear(_crestHost);
            _crestHost.Visible = false;
        }
    }

    private static (Color Rim, Color Glow) ResolveMedallionColors(CommanderCosmeticLook cosmetics)
    {
        if (cosmetics.Frame is { } frame)
        {
            return (CosmeticColor.Primary(frame), CosmeticColor.Secondary(frame));
        }

        if (cosmetics.Crown is { } crown)
        {
            return (CosmeticColor.Primary(crown), CosmeticColor.Secondary(crown));
        }

        if (cosmetics.ActiveSet is { HasResonance: true } activeSet)
        {
            Color setCol = CosmeticColor.ForSet(activeSet.SetId);
            return (setCol, setCol.Lightened(0.25f));
        }

        return (AstralPalette.AccentBrassBright, AstralPalette.PlayerAccent);
    }

    private void ApplyBobPosition()
    {
        float bobY = Mathf.Sin(_bobTime * 3.0f) * 3.2f;
        Position = new Vector2(_anchorCenter.X - PinSize * 0.5f, _anchorCenter.Y - Size.Y + bobY);
    }
}
