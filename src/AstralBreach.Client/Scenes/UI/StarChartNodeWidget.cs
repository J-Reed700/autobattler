using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Interactive beveled medallion Control representing one node on the Expedition Atlas,
/// displaying bespoke emblem artwork (or the actual Boss Portrait on Floor 11), shader-clipped rims,
/// crimson wax cleared seals, micro status pips, and smooth hover lift animation.
/// </summary>
internal sealed partial class StarChartNodeWidget : Control
{
    private const string MedallionShaderPath = "res://Shaders/map_medallion_clip.gdshader";

    private readonly StarChartNodeView _node;
    private readonly ShaderMaterial? _material;
    private readonly TextureRect _medallionRect;
    private float _hoverWeight;
    private bool _isHovered;

    public event Action<MapNodeId>? Clicked;
    public event Action<StarChartNodeView?>? HoveredChanged;

    public StarChartNodeWidget(StarChartNodeView node)
    {
        _node = node;
        float diameter = GetDiameter(node.NodeType);
        Size = new Vector2(diameter, diameter);
        PivotOffset = Size * 0.5f;
        MouseFilter = MouseFilterEnum.Stop;
        MouseDefaultCursorShape = node.IsReachable ? CursorShape.PointingHand : CursorShape.Arrow;

        _medallionRect = new TextureRect
        {
            Texture = ResolveTexture(node),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        _medallionRect.SetAnchorsPreset(LayoutPreset.FullRect);

        Shader? shader = ArtRegistry.LoadShaderSafe(MedallionShaderPath);
        if (shader is not null)
        {
            _material = new ShaderMaterial { Shader = shader };
            ConfigureMaterial(node);
            _medallionRect.Material = _material;
        }

        AddChild(_medallionRect);
        AttachMicroBadges(node, diameter);

        MouseEntered += OnMouseEntered;
        MouseExited += OnMouseExited;
        GuiInput += OnGuiInput;
    }

    public MapNodeId NodeId => _node.Id;
    public StarChartNodeView NodeView => _node;

    public void SetCenterPosition(Vector2 center)
    {
        Position = center - Size * 0.5f;
    }

    public void SetVisualFocus(bool dimmed, bool spotlighted)
    {
        if (_material is not null)
        {
            _material.SetShaderParameter("legend_dim", dimmed ? 1.0f : 0.0f);
            _material.SetShaderParameter("hover_boost", spotlighted ? 0.65f : _isHovered ? 1.0f : 0.0f);
        }

        Modulate = dimmed ? new Color(1f, 1f, 1f, 0.62f) : Colors.White;
    }

    public override void _Process(double delta)
    {
        float target = _isHovered ? 1.0f : 0.0f;
        if (Mathf.IsEqualApprox(_hoverWeight, target) && !_isHovered)
        {
            return;
        }

        _hoverWeight = Mathf.Lerp(_hoverWeight, target, Math.Clamp((float)delta * 14f, 0f, 1f));
        float liftScale = _node.IsReachable ? 1.15f : 1.08f;
        float s = Mathf.Lerp(1.0f, liftScale, _hoverWeight);
        Scale = new Vector2(s, s);
        _material?.SetShaderParameter("hover_boost", _hoverWeight);
    }

    private static float GetDiameter(MapNodeType type) => type switch
    {
        MapNodeType.Boss => 114f,
        MapNodeType.Elite => 64f,
        _ => 54f
    };

    private static Texture2D? ResolveTexture(StarChartNodeView node)
    {
        if (node.NodeType == MapNodeType.Boss && node.BossUnitDefId.HasValue)
        {
            Texture2D? bossPortrait = ArtRegistry.GetUnitPortrait(node.BossUnitDefId.Value);
            if (bossPortrait is not null)
            {
                return bossPortrait;
            }
        }

        return ArtRegistry.GetMapIcon(StarChartTheme.GetNodeIconKey(node.NodeType));
    }

    private void ConfigureMaterial(StarChartNodeView node)
    {
        if (_material is null)
        {
            return;
        }

        Color typeColor = StarChartTheme.GetNodeColor(node.NodeType);
        bool isActive = node.IsInLiveSubgraph || node.IsCurrent;
        bool isCompleted = node.IsVisited && !node.IsCurrent;

        _material.SetShaderParameter("rim_color", ResolveRimColor(node, typeColor));
        _material.SetShaderParameter("glow_color", typeColor);
        _material.SetShaderParameter("rim_width", node.NodeType == MapNodeType.Boss ? 0.032f : 0.038f);
        _material.SetShaderParameter("is_octagon", node.NodeType is MapNodeType.Boss or MapNodeType.Elite ? 1.0f : 0.0f);
        _material.SetShaderParameter("desaturate", isCompleted ? 0.45f : isActive ? 0.0f : 0.60f);
        _material.SetShaderParameter("visited_sepia", isCompleted ? 0.42f : isActive ? 0.0f : 0.55f);
        _material.SetShaderParameter("brightness_scale", isCompleted ? 0.76f : isActive ? 1.12f : 0.68f);
        _material.SetShaderParameter("legend_dim", 0.0f);
    }

    private static Color ResolveRimColor(StarChartNodeView node, Color typeColor)
    {
        if (node.IsReachable || node.IsCurrent)
        {
            return AstralPalette.AccentBrassBright;
        }

        if (node.IsVisited)
        {
            return new Color(0.62f, 0.24f, 0.22f, 0.90f);
        }

        return node.IsInLiveSubgraph
            ? typeColor.Lerp(new Color(0.24f, 0.18f, 0.12f), 0.35f)
            : new Color(0.36f, 0.30f, 0.24f, 0.55f);
    }

    private void AttachMicroBadges(StarChartNodeView node, float diameter)
    {
        if (node.NodeType == MapNodeType.Boss && !string.IsNullOrWhiteSpace(node.BossDisplayName))
        {
            AttachBossNameplate(node.BossDisplayName, diameter);
        }

        if (node.Modifier == SectorModifier.Overclocked && !node.IsVisited)
        {
            PanelContainer apexBadge = AstralUiKit.CreateBadge("APEX", AstralPalette.EnemyAccent, fontSize: 8);
            apexBadge.MouseFilter = MouseFilterEnum.Ignore;
            apexBadge.Position = new Vector2((diameter - 42f) * 0.5f, -15f);
            AddChild(apexBadge);
        }

        if (node.IsVisited && !node.IsCurrent)
        {
            AddChild(CreateWaxClearedPip(diameter));
        }
        else if (node.Modifier != SectorModifier.None && node.IsInLiveSubgraph)
        {
            Color modColor = StarChartTheme.GetModifierColor(node.Modifier);
            AddChild(CreateCornerPip("◆", modColor, AstralPalette.SurfaceBase, modColor, diameter));
        }
    }

    private void AttachBossNameplate(string bossDisplayName, float diameter)
    {
        var box = new CenterContainer
        {
            MouseFilter = MouseFilterEnum.Ignore,
            CustomMinimumSize = new Vector2(210f, 0f),
            Position = new Vector2((diameter - 210f) * 0.5f, diameter + 8f)
        };
        var cartouche = new PanelContainer { MouseFilter = MouseFilterEnum.Ignore };
        cartouche.AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(AstralPalette.SurfaceBase, AstralPalette.AccentBrass, cornerRadius: 3, borderWidth: 1, shadowSize: 8));
        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 10);
        margin.AddThemeConstantOverride("margin_right", 10);
        margin.AddThemeConstantOverride("margin_top", 4);
        margin.AddThemeConstantOverride("margin_bottom", 4);
        cartouche.AddChild(margin);

        var col = new VBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        col.AddThemeConstantOverride("separation", 0);
        margin.AddChild(col);

        var ey = new Label { Text = "SANCTUM BOSS", HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(ey, 8, AstralPalette.EnemyAccent.Lerp(AstralPalette.AccentBrass, 0.35f), bold: true, letterSpacing: 1);
        col.AddChild(ey);

        var title = new Label { Text = bossDisplayName.ToUpperInvariant(), HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(title, 11, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        col.AddChild(title);

        box.AddChild(cartouche);
        AddChild(box);
    }

    private static PanelContainer CreateWaxClearedPip(float diameter) =>
        CreateCornerPip("✓", new Color(0.96f, 0.91f, 0.83f, 1.0f), new Color(0.54f, 0.14f, 0.14f, 0.98f), AstralPalette.AccentBrass, diameter);

    private static PanelContainer CreateCornerPip(string glyph, Color textCol, Color bgCol, Color borderCol, float diameter)
    {
        var pip = new PanelContainer
        {
            CustomMinimumSize = new Vector2(18f, 18f),
            Position = new Vector2(diameter - 14f, -3f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        pip.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(bgCol, borderCol, cornerRadius: 8, borderWidth: 1, shadowSize: 4));

        var label = new Label
        {
            Text = glyph,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(label, 9, textCol, bold: true);
        pip.AddChild(label);
        return pip;
    }

    private void OnMouseEntered()
    {
        _isHovered = true;
        ZIndex = 10;
        HoveredChanged?.Invoke(_node);
    }

    private void OnMouseExited()
    {
        _isHovered = false;
        ZIndex = 0;
        HoveredChanged?.Invoke(null);
    }

    private void OnGuiInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton mb && mb.ButtonIndex == MouseButton.Left && mb.Pressed && _node.IsReachable)
        {
            Clicked?.Invoke(_node.Id);
            AcceptEvent();
        }
    }
}
