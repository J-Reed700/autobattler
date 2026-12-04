using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI;

/// <summary>
/// Interactive bottom-left Cartographer's Key &amp; Sketch Toolbar:
/// hover or click any node type to spotlight matching sectors across the Act,
/// or toggle Sketch Mode / ink swatches to draw routes directly onto the chart.
/// </summary>
internal sealed partial class StarChartLegendBar : PanelContainer
{
    private readonly ArtLibrary _art;
    private readonly List<(PanelContainer Pill, MapNodeType? Type, bool Hazard)> _pills = [];
    private readonly List<(SketchInk Ink, Button Button)> _swatchButtons = [];
    private readonly Button _undoButton;
    private readonly Button _clearButton;
    private readonly Button _sketchToggle;

    private MapNodeType? _pinnedType;
    private bool _pinnedHazard;
    private MapNodeType? _hoveredType;
    private bool _hoveredHazard;
    private SketchInk _activeInk = SketchInk.CrimsonWax;
    private bool _sketchMode;

    public event Action<MapNodeType?, bool>? FilterChanged;
    public event Action<bool>? SketchModeToggled;
    public event Action<SketchInk>? InkColorSelected;
    public event Action? UndoSketchRequested;
    public event Action? ClearSketchRequested;

    public StarChartLegendBar(ArtLibrary art)
    {
        _art = art;
        MouseFilter = MouseFilterEnum.Stop;
        AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                StarChartTheme.LegendPanelBg,
                AstralPalette.AccentBrass.Darkened(0.25f),
                cornerRadius: 4,
                borderWidth: 1,
                shadowSize: 12));

        var margin = new MarginContainer { MouseFilter = MouseFilterEnum.Pass };
        margin.AddThemeConstantOverride("margin_left", 8);
        margin.AddThemeConstantOverride("margin_right", 8);
        margin.AddThemeConstantOverride("margin_top", 5);
        margin.AddThemeConstantOverride("margin_bottom", 5);
        AddChild(margin);

        var row = new HBoxContainer { MouseFilter = MouseFilterEnum.Pass };
        row.AddThemeConstantOverride("separation", 4);
        margin.AddChild(row);

        AddLegendEntries(row);
        row.AddChild(AstralUiKit.CreateVerticalRule(18f, AstralPalette.HairlineStrong));
        _sketchToggle = AddSketchControls(row);
        _undoButton = AddStrokeButton(row, "↶", fontSize: 11, "Undo last map stroke", () => UndoSketchRequested?.Invoke());
        _clearButton = AddStrokeButton(row, "✕", fontSize: 10, "Clear map sketches", () => ClearSketchRequested?.Invoke());
        RefreshAllStyles();
    }

    public void UpdateStrokeCount(int count)
    {
        _undoButton.Disabled = count <= 0;
        _clearButton.Disabled = count <= 0;
    }

    private void AddLegendEntries(HBoxContainer row)
    {
        AddPill(row, MapNodeType.Skirmish, false, StarChartTheme.FormatNodeType(MapNodeType.Skirmish), "Hover or click to highlight Skirmish sectors.");
        AddPill(row, MapNodeType.Elite, false, StarChartTheme.FormatNodeType(MapNodeType.Elite), "Hover or click to highlight Elite sectors.");
        AddPill(row, MapNodeType.ForgeCamp, false, StarChartTheme.FormatNodeType(MapNodeType.ForgeCamp), "Hover or click to highlight Forge Campfires.");
        AddPill(row, MapNodeType.VoidMarket, false, StarChartTheme.FormatNodeType(MapNodeType.VoidMarket), "Hover or click to highlight Void Markets.");
        AddPill(row, MapNodeType.AnomalyShrine, false, StarChartTheme.FormatNodeType(MapNodeType.AnomalyShrine), "Hover or click to highlight Anomaly Shrines.");
        AddPill(row, MapNodeType.TreasureVault, false, StarChartTheme.FormatNodeType(MapNodeType.TreasureVault), "Hover or click to highlight Treasure Vaults.");
        AddPill(row, MapNodeType.ArmoryRelay, false, StarChartTheme.FormatNodeType(MapNodeType.ArmoryRelay), "Hover or click to highlight Armory Relays.");
        AddPill(row, MapNodeType.Boss, false, StarChartTheme.FormatNodeType(MapNodeType.Boss), "Hover or click to highlight the Act Boss.");
        AddPill(row, null, true, "◆ HAZARD", "Hover or click to highlight Sector Hazard nodes.");
    }

    private void AddPill(HBoxContainer row, MapNodeType? type, bool hazard, string labelText, string tip)
    {
        var pill = new PanelContainer
        {
            MouseFilter = MouseFilterEnum.Stop,
            MouseDefaultCursorShape = CursorShape.PointingHand,
            TooltipText = tip
        };

        pill.AddChild(CreatePillContent(type, hazard, labelText));
        pill.MouseEntered += () => OnPillHover(type, hazard, entering: true);
        pill.MouseExited += () => OnPillHover(type, hazard, entering: false);
        pill.GuiInput += ev => OnPillClick(ev, type, hazard);

        _pills.Add((pill, type, hazard));
        row.AddChild(pill);
    }

    private MarginContainer CreatePillContent(MapNodeType? type, bool hazard, string labelText)
    {
        var inner = new MarginContainer { MouseFilter = MouseFilterEnum.Ignore };
        inner.AddThemeConstantOverride("margin_left", 5);
        inner.AddThemeConstantOverride("margin_right", 5);
        inner.AddThemeConstantOverride("margin_top", 2);
        inner.AddThemeConstantOverride("margin_bottom", 2);

        var cell = new HBoxContainer { MouseFilter = MouseFilterEnum.Ignore };
        cell.AddThemeConstantOverride("separation", 4);
        inner.AddChild(cell);

        if (type.HasValue)
        {
            cell.AddChild(new TextureRect
            {
                Texture = _art.GetMapIcon(StarChartTheme.GetNodeIconKey(type.Value)),
                CustomMinimumSize = new Vector2(14f, 14f),
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                TextureFilter = TextureFilterEnum.LinearWithMipmaps,
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var lbl = new Label { Text = labelText, VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(lbl, 9, hazard ? AstralPalette.AccentBrass : AstralPalette.TextSecondary, bold: hazard, letterSpacing: 1);
        cell.AddChild(lbl);
        return inner;
    }

    // The sketch toggle, then the ink swatches; returns the toggle.
    private Button AddSketchControls(HBoxContainer row)
    {
        Button toggle = AstralUiKit.CreateGhostButton("✎ SKETCH", minHeight: 24f, fontSize: 9);
        toggle.TooltipText = "Toggle Left-Click Sketch Pen (or Right-Click Drag anytime on the map)";
        toggle.Pressed += OnToggleSketchMode;
        row.AddChild(toggle);

        foreach (SketchInk ink in Enum.GetValues<SketchInk>())
        {
            var swatch = new Button
            {
                CustomMinimumSize = new Vector2(18f, 18f),
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
                FocusMode = FocusModeEnum.None,
                MouseDefaultCursorShape = CursorShape.PointingHand,
                TooltipText = "Select cartographer ink color"
            };
            swatch.Pressed += () => SelectInkColor(ink);
            _swatchButtons.Add((ink, swatch));
            row.AddChild(swatch);
        }

        return toggle;
    }

    // A small button, disabled until there is a stroke for it to act on.
    private static Button AddStrokeButton(HBoxContainer row, string glyph, int fontSize, string tooltip, Action pressed)
    {
        Button button = AstralUiKit.CreateGhostButton(glyph, minHeight: 24f, fontSize: fontSize);
        button.CustomMinimumSize = new Vector2(24f, 24f);
        button.TooltipText = tooltip;
        button.Disabled = true;
        button.Pressed += pressed;
        row.AddChild(button);
        return button;
    }

    private void OnPillHover(MapNodeType? type, bool hazard, bool entering)
    {
        _hoveredType = entering ? type : null;
        _hoveredHazard = entering && hazard;
        EmitFilterAndRefresh();
    }

    private void OnPillClick(InputEvent @event, MapNodeType? type, bool hazard)
    {
        if (@event is not InputEventMouseButton mb || mb.ButtonIndex != MouseButton.Left || !mb.Pressed)
        {
            return;
        }

        bool same = _pinnedType == type && _pinnedHazard == hazard;
        _pinnedType = same ? null : type;
        _pinnedHazard = !same && hazard;
        EmitFilterAndRefresh();
        AcceptEvent();
    }

    private void OnToggleSketchMode()
    {
        _sketchMode = !_sketchMode;
        SketchModeToggled?.Invoke(_sketchMode);
        RefreshAllStyles();
    }

    private void SelectInkColor(SketchInk ink)
    {
        _activeInk = ink;
        InkColorSelected?.Invoke(ink);
        RefreshAllStyles();
    }

    private void EmitFilterAndRefresh()
    {
        MapNodeType? effectiveType = _hoveredType ?? _pinnedType;
        bool effectiveHazard = _hoveredType.HasValue || _hoveredHazard ? _hoveredHazard : _pinnedHazard;
        FilterChanged?.Invoke(effectiveType, effectiveHazard);
        RefreshAllStyles();
    }

    private void RefreshAllStyles()
    {
        RefreshPillStyles();

        AstralUiKit.ApplySegmentedState(_sketchToggle, _sketchMode, AstralPalette.AccentBrass);

        for (int i = 0; i < _swatchButtons.Count; i++)
        {
            (SketchInk ink, Button button) = _swatchButtons[i];
            bool selected = ink == _activeInk;
            Color border = selected ? AstralPalette.TextPrimary : StarChartTheme.LegendSwatchInactiveBorder;
            StyleBoxFlat box = AstralUiKit.MakeTacticalPanel(
                StarChartTheme.GetSketchSwatchColor(ink),
                border,
                cornerRadius: 9,
                borderWidth: selected ? 2 : 1,
                shadowSize: 0);
            button.AddThemeStyleboxOverride("normal", box);
            button.AddThemeStyleboxOverride("hover", box);
            button.AddThemeStyleboxOverride("pressed", box);
        }
    }

    private void RefreshPillStyles()
    {
        for (int i = 0; i < _pills.Count; i++)
        {
            (PanelContainer pill, MapNodeType? type, bool hazard) = _pills[i];
            bool hasKey = type.HasValue || hazard;
            bool pinned = hasKey && _pinnedType == type && _pinnedHazard == hazard;
            bool hovered = hasKey && _hoveredType == type && _hoveredHazard == hazard;
            Color bg = pinned ? StarChartTheme.LegendPillPinnedBg : hovered ? StarChartTheme.LegendPillHoveredBg : Colors.Transparent;
            Color border = pinned ? AstralPalette.AccentBrassBright : hovered ? AstralPalette.AccentBrass : Colors.Transparent;
            pill.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(bg, border, cornerRadius: 3, borderWidth: 1, shadowSize: 0));
        }
    }
}
