using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>A card's Energy cost in a small square, at the start of its tile's top row.</summary>
public static class CostSquare
{
    private const float Side = 32f;
    private const float UpgradeHorizontalPadding = 8f;
    private const int FontSize = 13;

    /// <summary>The square showing <paramref name="cost"/> as the bare figure, e.g. "2" or "X", inked for <paramref name="tone"/>.</summary>
    public static PanelContainer Create(EnergyCostSnapshot cost, CostTone tone) =>
        Build(CardCostText.For(cost), InkOf(tone), AstralUiKit.MakeInsetTrayStyle(InkOf(tone), 2));

    /// <summary>The badge showing a card's cost <paramref name="now"/> and <paramref name="after"/> its upgrade, e.g. "2 → 1".</summary>
    public static PanelContainer Upgrade(EnergyCostSnapshot now, EnergyCostSnapshot after)
    {
        StyleBoxFlat style = AstralUiKit.MakeInsetTrayStyle(AstralPalette.AccentBrass, 2);
        style.ContentMarginLeft = UpgradeHorizontalPadding;
        style.ContentMarginRight = UpgradeHorizontalPadding;
        return Build($"{CardCostText.For(now)} → {CardCostText.For(after)}", AstralPalette.AccentBrass, style);
    }

    private static PanelContainer Build(string costText, Color ink, StyleBoxFlat panelStyle)
    {
        var square = new PanelContainer
        {
            CustomMinimumSize = new Vector2(Side, Side),
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        square.AddThemeStyleboxOverride("panel", panelStyle);

        var label = new Label
        {
            Text = costText,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleMonoLabel(label, FontSize, ink, bold: true);
        square.AddChild(label);
        return square;
    }

    private static Color InkOf(CostTone tone) => tone switch
    {
        CostTone.Printed => AstralPalette.ShieldCyan,
        CostTone.Reduced => AstralPalette.HpGreen,
        _ => throw new ArgumentOutOfRangeException(nameof(tone), tone, "Not a cost tone.")
    };
}
