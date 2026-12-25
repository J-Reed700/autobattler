using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top bar's encounter header stacked in two compact rows so boss titles and phase/doctrine/sector badges never
/// overflow the 1440px top bar: tier tag + encounter name above, doctrine/phase/sector badges below.
/// </summary>
internal sealed class EncounterReadout
{
    private readonly ScrollContainer _badgesScroll;
    private readonly HBoxContainer _badgesRow;
    private readonly PanelContainer _tierBadge;
    private readonly Label _tierLabel;
    private readonly Label _name;
    private readonly PanelContainer _doctrineBadge;
    private readonly Label _doctrineLabel;
    private PanelContainer? _phaseBadge;
    private Label? _phaseLabel;
    private readonly PanelContainer _sectorBadge;
    private readonly Label _sectorLabel;
    private EncounterBadge? _lastTier;
    private EncounterBadge? _lastDoctrine;
    private EncounterBadge? _lastPhase;
    private EncounterBadge? _lastSector;
    private bool _hasRendered;

    /// <summary>Builds the readout at the end of <paramref name="row"/>.</summary>
    public EncounterReadout(HBoxContainer row)
    {
        var stack = new VBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            SizeFlagsStretchRatio = 1.6f,
            CustomMinimumSize = new Vector2(180f, 0f)
        };
        stack.AddThemeConstantOverride("separation", 2);
        row.AddChild(stack);

        var titleRow = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        titleRow.AddThemeConstantOverride("separation", 6);
        stack.AddChild(titleRow);

        _tierBadge = AddBadge(titleRow, Control.MouseFilterEnum.Ignore, AstralPalette.EnemyAccent, 0.18f, new Vector2I(6, 1), "BOSS", out _tierLabel);
        _name = BuildNameLabel();
        titleRow.AddChild(_name);

        (_badgesScroll, _badgesRow) = BuildBadgesStrip(stack);
        _badgesScroll.Resized += SyncOverflowMode;
        _badgesRow.MinimumSizeChanged += SyncOverflowMode;
        _doctrineBadge = AddDoctrineBadge(_badgesRow, AstralPalette.EnemyAccent, out _doctrineLabel);
        _sectorBadge = AddBadge(_badgesRow, Control.MouseFilterEnum.Stop, AstralPalette.AccentBrass, 0.14f, new Vector2I(6, 1), "", out _sectorLabel);
    }

    private static (ScrollContainer Scroll, HBoxContainer Row) BuildBadgesStrip(VBoxContainer stack)
    {
        var scroll = new ScrollContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            VerticalScrollMode = ScrollContainer.ScrollMode.Disabled,
            HorizontalScrollMode = ScrollContainer.ScrollMode.ShowNever,
            MouseFilter = Control.MouseFilterEnum.Pass,
            Visible = false
        };
        stack.AddChild(scroll);

        var row = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        row.AddThemeConstantOverride("separation", 5);
        scroll.AddChild(row);
        return (scroll, row);
    }

    private static Label BuildNameLabel()
    {
        var name = new Label
        {
            Text = "Encounter",
            CustomMinimumSize = new Vector2(100f, 0f),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            MaxLinesVisible = 1,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(name, 14, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        return name;
    }

    /// <summary>Shows <paramref name="battle"/>'s encounter: its tier tag, its name with any doctrine, its phase, and its sector tag.</summary>
    public void Show(BattleSnapshot battle)
    {
        EncounterBadge? tier = EncounterBadges.TierOf(battle.Encounter);
        if (!_hasRendered || _lastTier != tier)
        {
            _lastTier = tier;
            Apply(_tierBadge, _tierLabel, tier);
        }

        if (_name.Text != battle.Encounter.Name)
        {
            _name.Text = battle.Encounter.Name;
        }

        EncounterBadge? doctrine = DoctrineBadges.Of(battle);
        if (!_hasRendered || _lastDoctrine != doctrine)
        {
            _lastDoctrine = doctrine;
            Apply(_doctrineBadge, _doctrineLabel, doctrine);
        }

        ShowPhase(BossPhaseBadges.Of(battle));

        EncounterBadge? sector = EncounterBadges.SectorOf(battle.Encounter);
        if (!_hasRendered || _lastSector != sector)
        {
            _lastSector = sector;
            Apply(_sectorBadge, _sectorLabel, sector);
        }

        _hasRendered = true;
        _badgesScroll.Visible = _doctrineBadge.Visible || (_phaseBadge is { Visible: true }) || _sectorBadge.Visible;
        SyncOverflowMode();
    }

    // Reserve scrollbar height only when the visible badges actually exceed the strip width, so normal battles keep
    // their compact two-row HUD height without silently hiding overflowing boss badges.
    private void SyncOverflowMode()
    {
        bool overflows = _badgesScroll.Visible
            && EncounterReadoutOverflow.Overflows(_badgesRow.GetCombinedMinimumSize().X, _badgesScroll.Size.X);
        ScrollContainer.ScrollMode desired = overflows
            ? ScrollContainer.ScrollMode.Auto
            : ScrollContainer.ScrollMode.ShowNever;
        if (_badgesScroll.HorizontalScrollMode != desired)
        {
            _badgesScroll.HorizontalScrollMode = desired;
        }
    }

    private void ShowPhase(EncounterBadge? phaseLook)
    {
        if (phaseLook is not null && _phaseBadge is null)
        {
            _phaseBadge = AddBadge(_badgesRow, Control.MouseFilterEnum.Stop, AstralPalette.AccentBrass, 0.16f, new Vector2I(6, 1), "", out _phaseLabel);
            _badgesRow.MoveChild(_phaseBadge, _doctrineBadge.GetIndex() + 1);
        }

        if (_phaseBadge is not null && (!_hasRendered || _lastPhase != phaseLook))
        {
            _lastPhase = phaseLook;
            Apply(_phaseBadge, _phaseLabel!, phaseLook);
        }
    }

    private static void Apply(PanelContainer badge, Label label, EncounterBadge? look)
    {
        if (look is null)
        {
            badge.Visible = false;
            badge.TooltipText = string.Empty;
            return;
        }

        Color accent = BattleScreenPalette.Of(look.Tone);
        badge.Visible = true;
        badge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, look.FillOpacity, 2));
        label.Text = look.Text;
        label.AddThemeColorOverride("font_color", accent);
        badge.TooltipText = look.Tooltip ?? string.Empty;
    }

    // The doctrine's tag, whose label sits in the panel without a margin: its tooltip is the whole of its reach.
    private static PanelContainer AddDoctrineBadge(HBoxContainer box, Color accent, out Label label)
    {
        var badge = new PanelContainer
        {
            Name = "DoctrineBadge",
            MouseFilter = Control.MouseFilterEnum.Stop,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        label = new Label { MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(label, 9, accent, bold: true, letterSpacing: 1);
        badge.AddChild(label);
        box.AddChild(badge);
        return badge;
    }

    // A hidden pill tag: the panel, a margin of <margin> (horizontal, vertical) and the mono label, its first look given
    // by accent, fill and text.
    private static PanelContainer AddBadge(
        HBoxContainer box, Control.MouseFilterEnum mouseFilter, Color accent, float fill, Vector2I margin, string text, out Label label)
    {
        var badge = new PanelContainer
        {
            MouseFilter = mouseFilter,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        badge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, fill, 2));
        box.AddChild(badge);

        var inset = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        inset.AddThemeConstantOverride("margin_left", margin.X);
        inset.AddThemeConstantOverride("margin_right", margin.X);
        inset.AddThemeConstantOverride("margin_top", margin.Y);
        inset.AddThemeConstantOverride("margin_bottom", margin.Y);
        badge.AddChild(inset);

        label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(label, 9, accent, bold: true, letterSpacing: 1);
        inset.AddChild(label);
        return badge;
    }
}
