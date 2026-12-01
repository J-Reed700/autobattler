using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top bar's conditional tactical resource pills, Stars for Forge and Polarity and Conduit for Eclipse, behind a
/// vertical rule. The rule and the pills' row show only while a pill does.
/// </summary>
internal sealed class ResourcePills
{
    private readonly ColorRect _rule;
    private readonly HBoxContainer _row;
    private readonly ResourcePill _stars;
    private readonly ResourcePill _polarity;

    /// <summary>Builds the hidden pills at the end of <paramref name="topRow"/>.</summary>
    public ResourcePills(HBoxContainer topRow, BattleScreenState state)
    {
        _rule = AstralUiKit.CreateVerticalRule(26f);
        _rule.Visible = false;
        topRow.AddChild(_rule);

        _row = new HBoxContainer
        {
            MouseFilter = Control.MouseFilterEnum.Pass,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            Visible = false
        };
        _row.AddThemeConstantOverride("separation", 6);
        topRow.AddChild(_row);

        _stars = new ResourcePill("★ 0 STARS", AstralPalette.ForgeMoltenGold, "stars", state);
        _row.AddChild(_stars.Panel);

        _polarity = new ResourcePill("☀ SOLAR · CONDUIT +0", AstralPalette.SolarAmber, "polarity", state);
        _row.AddChild(_polarity.Panel);
    }

    public void Show(ResourceReadings readings)
    {
        _stars.Show(readings.Stars);
        _polarity.Show(readings.Polarity);
        _rule.Visible = readings.AnyShown;
        _row.Visible = readings.AnyShown;
    }
}
