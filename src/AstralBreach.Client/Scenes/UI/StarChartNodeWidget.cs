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
    private readonly ArtLibrary _art;
    private readonly StarChartNodeView _node;
    private readonly ShaderMaterial _material;
    private readonly TextureRect _medallionRect;
    private float _hoverWeight;
    private bool _isHovered;
    private bool _spotlighted;

    public event Action<MapNodeId>? Clicked;
    public event Action<MapNodeId>? BossDossierPinned;
    public event Action<StarChartNodeView?>? HoveredChanged;

    public StarChartNodeWidget(ArtLibrary art, StarChartNodeView node)
    {
        _art = art;
        _node = node;
        float diameter = StarChartTheme.GetNodeDiameter(node.NodeType);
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

        _material = new ShaderMaterial { Shader = ClientShaders.MapMedallionClip };
        ConfigureMaterial(node);
        _medallionRect.Material = _material;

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
        _spotlighted = spotlighted;
        _material.SetShaderParameter("legend_dim", dimmed ? 1.0f : 0.0f);
        _material.SetShaderParameter("hover_boost", MathF.Max(_hoverWeight, _spotlighted ? 0.65f : 0.0f));

        Modulate = dimmed ? StarChartPalette.MedallionDimModulate : Colors.White;
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree())
        {
            return;
        }

        float target = _isHovered ? 1.0f : 0.0f;
        if (Mathf.IsEqualApprox(_hoverWeight, target))
        {
            return;
        }

        _hoverWeight = Mathf.Lerp(_hoverWeight, target, Math.Clamp((float)delta * 14f, 0f, 1f));
        if (Mathf.IsEqualApprox(_hoverWeight, target))
        {
            _hoverWeight = target;
        }

        float liftScale = _node.IsReachable ? 1.15f : 1.08f;
        float s = Mathf.Lerp(1.0f, liftScale, _hoverWeight);
        Scale = new Vector2(s, s);
        _material.SetShaderParameter("hover_boost", MathF.Max(_hoverWeight, _spotlighted ? 0.65f : 0.0f));
    }

    public override void _ExitTree()
    {
        MouseEntered -= OnMouseEntered;
        MouseExited -= OnMouseExited;
        GuiInput -= OnGuiInput;
        base._ExitTree();
    }

    private Texture2D ResolveTexture(StarChartNodeView node) =>
        node.NodeType == MapNodeType.Boss && node.BossUnitDefId.HasValue
            ? _art.GetUnitPortrait(node.BossUnitDefId.Value, node.PortraitStageOf(node.BossUnitDefId.Value))
            : _art.GetMapIcon(StarChartTheme.GetNodeIconKey(node.NodeType));

    private void ConfigureMaterial(StarChartNodeView node)
    {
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
            return StarChartPalette.MedallionVisitedRim;
        }

        return node.IsInLiveSubgraph
            ? typeColor.Lerp(StarChartPalette.MedallionLiveRimBlend, 0.35f)
            : StarChartPalette.MedallionDeadRim;
    }

    private void AttachMicroBadges(StarChartNodeView node, float diameter)
    {
        if (node.NodeType == MapNodeType.Boss && !string.IsNullOrWhiteSpace(node.BossDisplayName))
        {
            AttachBossNameplate(node.BossDisplayName, diameter);
        }

        if (node.Sector.IsApex && !node.IsVisited)
        {
            PanelContainer apexBadge = AstralUiKit.CreateBadge(SectorModifierInfo.For(node.Sector).ShortTag, AstralPalette.EnemyAccent, fontSize: 10);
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
        var cartouche = new PanelContainer { MouseFilter = MouseFilterEnum.Stop, MouseDefaultCursorShape = CursorShape.PointingHand };
        cartouche.GuiInput += OnBossNameplateInput;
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
        AstralUiKit.StyleMonoLabel(ey, 10, AstralPalette.EnemyAccent.Lerp(AstralPalette.AccentBrass, 0.35f), bold: true, letterSpacing: 1);
        col.AddChild(ey);

        var title = new Label { Text = bossDisplayName.ToUpperInvariant(), HorizontalAlignment = HorizontalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleDisplayLabel(title, 11, AstralPalette.TextPrimary, bold: true, letterSpacing: 1);
        col.AddChild(title);

        box.AddChild(cartouche);
        AddChild(box);
    }

    private static PanelContainer CreateWaxClearedPip(float diameter) =>
        CreateCornerPip("✓", StarChartPalette.MedallionWaxCheckInk, StarChartPalette.MedallionWaxSealBg, AstralPalette.AccentBrass, diameter);

    private static PanelContainer CreateCornerPip(string glyph, Color textCol, Color bgCol, Color borderCol, float diameter)
    {
        var pip = new PanelContainer
        {
            CustomMinimumSize = new Vector2(18f, 18f),
            Position = new Vector2(diameter - 14f, -3f),
            MouseFilter = MouseFilterEnum.Ignore
        };
        pip.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(bgCol, borderCol, cornerRadius: 6, borderWidth: 1, shadowSize: 4));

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
        if (@event is not InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
        {
            return;
        }

        if (_node.IsReachable)
        {
            Clicked?.Invoke(_node.Id);
            AcceptEvent();
        }
        else if (_node.NodeType == MapNodeType.Boss)
        {
            BossDossierPinned?.Invoke(_node.Id);
            AcceptEvent();
        }
    }

    private void OnBossNameplateInput(InputEvent @event)
    {
        if (@event is InputEventMouseButton { ButtonIndex: MouseButton.Left, Pressed: true })
        {
            BossDossierPinned?.Invoke(_node.Id);
            AcceptEvent();
        }
    }
}
