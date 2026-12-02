using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top bar's encounter title with its subtle BOSS/ELITE micro-tag before it and its sector tag after it. A tag that
/// is hidden keeps its last look until it shows again.
/// </summary>
internal sealed class EncounterReadout
{
    private readonly PanelContainer _tierBadge;
    private readonly Label _tierLabel;
    private readonly Label _name;
    private readonly PanelContainer _sectorBadge;
    private readonly Label _sectorLabel;

    /// <summary>Builds the readout at the end of <paramref name="row"/>.</summary>
    public EncounterReadout(HBoxContainer row)
    {
        var box = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Ignore,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter
        };
        box.AddThemeConstantOverride("separation", 7);
        row.AddChild(box);

        _tierBadge = AddBadge(box, Control.MouseFilterEnum.Ignore, AstralPalette.EnemyAccent, 0.18f, verticalMargin: 1, "BOSS", out _tierLabel);

        _name = new Label
        {
            Text = "Encounter",
            CustomMinimumSize = new Vector2(100f, 0f),
            MaxLinesVisible = 1,
            TextOverrunBehavior = TextServer.OverrunBehavior.TrimEllipsis,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleDisplayLabel(_name, 14, AstralPalette.TextPrimary, bold: false, letterSpacing: 0);
        box.AddChild(_name);

        _sectorBadge = AddBadge(box, Control.MouseFilterEnum.Stop, AstralPalette.AccentBrass, 0.14f, verticalMargin: 2, "", out _sectorLabel);
    }

    /// <summary>Shows <paramref name="battle"/>'s encounter: its tier tag, its name with any doctrine, and its sector tag.</summary>
    public void Show(BattleSnapshot battle)
    {
        Apply(_tierBadge, _tierLabel, EncounterBadges.TierOf(battle.Encounter));
        DoctrineBadge.ShowEncounter(_name, battle);
        Apply(_sectorBadge, _sectorLabel, EncounterBadges.SectorOf(battle.Encounter));
    }

    private static void Apply(PanelContainer badge, Label label, EncounterBadge? look)
    {
        if (look is null)
        {
            badge.Visible = false;
            return;
        }

        Color accent = BattleScreenPalette.Of(look.Tone);
        badge.Visible = true;
        badge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, look.FillOpacity, 2));
        label.Text = look.Text;
        label.AddThemeColorOverride("font_color", accent);
        if (look.Tooltip is { } tooltip)
        {
            badge.TooltipText = tooltip;
        }
    }

    // A hidden pill tag: the panel, a margin and the mono label, its first look given by accent and fill.
    private static PanelContainer AddBadge(
        HBoxContainer box, Control.MouseFilterEnum mouseFilter, Color accent, float fill, int verticalMargin, string text, out Label label)
    {
        var badge = new PanelContainer
        {
            MouseFilter = mouseFilter,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        badge.AddThemeStyleboxOverride("panel", AstralUiKit.MakePillStyle(accent, fill, 2));
        box.AddChild(badge);

        var margin = new MarginContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        margin.AddThemeConstantOverride("margin_left", 6);
        margin.AddThemeConstantOverride("margin_right", 6);
        margin.AddThemeConstantOverride("margin_top", verticalMargin);
        margin.AddThemeConstantOverride("margin_bottom", verticalMargin);
        badge.AddChild(margin);

        label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
        AstralUiKit.StyleMonoLabel(label, 9, accent, bold: true, letterSpacing: 1);
        margin.AddChild(label);
        return badge;
    }
}
