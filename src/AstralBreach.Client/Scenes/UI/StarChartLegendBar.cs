using System.Collections.Immutable;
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
    private static readonly ImmutableArray<Color> SwatchColors =
    [
        new(0.76f, 0.20f, 0.20f, 1.0f),
        new(0.84f, 0.62f, 0.20f, 1.0f),
        new(0.26f, 0.48f, 0.78f, 1.0f)
    ];

    private readonly ArtLibrary _art;
    private readonly List<(PanelContainer Pill, MapNodeType? Type, bool Hazard)> _pills = [];
    private readonly List<Button> _swatchButtons = [];
    private Button? _sketchToggle;
    private Button? _undoButton;
    private Button? _clearButton;

    private MapNodeType? _pinnedType;
    private bool _pinnedHazard;
    private MapNodeType? _hoveredType;
    private bool _hoveredHazard;
    private int _activeColorIndex;
    private bool _sketchMode;

    public event Action<MapNodeType?, bool>? FilterChanged;
    public event Action<bool>? SketchModeToggled;
    public event Action<int>? InkColorSelected;
    public event Action? UndoSketchRequested;
    public event Action? ClearSketchRequested;

    public StarChartLegendBar(ArtLibrary art)
    {
        _art = art;
        MouseFilter = MouseFilterEnum.Stop;
        AddThemeStyleboxOverride(
            "panel",
            AstralUiKit.MakeTacticalPanel(
                new Color(0.065f, 0.055f, 0.050f, 0.94f),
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
        AddSketchControls(row);
        RefreshAllStyles();
    }

    public void UpdateStrokeCount(int count)
    {
        if (_undoButton is not null)
        {
            _undoButton.Disabled = count <= 0;
        }

        if (_clearButton is not null)
        {
            _clearButton.Disabled = count <= 0;
        }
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
                MouseFilter = MouseFilterEnum.Ignore
            });
        }

        var lbl = new Label { Text = labelText, VerticalAlignment = VerticalAlignment.Center, MouseFilter = MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(lbl, 9, hazard ? AstralPalette.AccentBrass : AstralPalette.TextSecondary, bold: hazard, letterSpacing: 1);
        cell.AddChild(lbl);
        return inner;
    }

    private void AddSketchControls(HBoxContainer row)
    {
        _sketchToggle = AstralUiKit.CreateGhostButton("✎ SKETCH", minHeight: 24f, fontSize: 9);
        _sketchToggle.TooltipText = "Toggle Left-Click Sketch Pen (or Right-Click Drag anytime on the map)";
        _sketchToggle.Pressed += OnToggleSketchMode;
        row.AddChild(_sketchToggle);

        for (int i = 0; i < SwatchColors.Length; i++)
        {
            int idx = i;
            var swatch = new Button
            {
                CustomMinimumSize = new Vector2(18f, 18f),
                SizeFlagsVertical = SizeFlags.ShrinkCenter,
                FocusMode = FocusModeEnum.None,
                MouseDefaultCursorShape = CursorShape.PointingHand,
                TooltipText = "Select cartographer ink color"
            };
            swatch.Pressed += () => SelectInkColor(idx);
            _swatchButtons.Add(swatch);
            row.AddChild(swatch);
        }

        _undoButton = AstralUiKit.CreateGhostButton("↶", minHeight: 24f, fontSize: 11);
        _undoButton.CustomMinimumSize = new Vector2(24f, 24f);
        _undoButton.TooltipText = "Undo last map stroke";
        _undoButton.Disabled = true;
        _undoButton.Pressed += () => UndoSketchRequested?.Invoke();
        row.AddChild(_undoButton);

        _clearButton = AstralUiKit.CreateGhostButton("✕", minHeight: 24f, fontSize: 10);
        _clearButton.CustomMinimumSize = new Vector2(24f, 24f);
        _clearButton.TooltipText = "Clear map sketches";
        _clearButton.Disabled = true;
        _clearButton.Pressed += () => ClearSketchRequested?.Invoke();
        row.AddChild(_clearButton);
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

    private void SelectInkColor(int idx)
    {
        _activeColorIndex = idx;
        InkColorSelected?.Invoke(idx);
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

        if (_sketchToggle is not null)
        {
            AstralUiKit.ApplySegmentedState(_sketchToggle, _sketchMode, AstralPalette.AccentBrass);
        }

        for (int i = 0; i < _swatchButtons.Count; i++)
        {
            Color border = i == _activeColorIndex ? AstralPalette.TextPrimary : new Color(0.20f, 0.20f, 0.22f, 0.9f);
            StyleBoxFlat box = AstralUiKit.MakeTacticalPanel(SwatchColors[i], border, cornerRadius: 9, borderWidth: i == _activeColorIndex ? 2 : 1, shadowSize: 0);
            _swatchButtons[i].AddThemeStyleboxOverride("normal", box);
            _swatchButtons[i].AddThemeStyleboxOverride("hover", box);
            _swatchButtons[i].AddThemeStyleboxOverride("pressed", box);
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
            Color bg = pinned ? new Color(0.24f, 0.18f, 0.10f, 0.96f) : hovered ? new Color(0.16f, 0.14f, 0.12f, 0.92f) : Colors.Transparent;
            Color border = pinned ? AstralPalette.AccentBrassBright : hovered ? AstralPalette.AccentBrass : Colors.Transparent;
            pill.AddThemeStyleboxOverride("panel", AstralUiKit.MakeTacticalPanel(bg, border, cornerRadius: 3, borderWidth: 1, shadowSize: 0));
        }
    }
}
