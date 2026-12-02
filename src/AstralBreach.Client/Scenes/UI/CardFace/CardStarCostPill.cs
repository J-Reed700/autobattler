using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The golden ★N pill of a card that costs Stars, on the hand card and in the unit inspector alike.</summary>
internal static class CardStarCostPill
{
    /// <summary>Styles <paramref name="pill"/> and its <paramref name="label"/> to show <paramref name="starCost"/>.</summary>
    public static void Show(PanelContainer pill, Label label, CardStarCost starCost)
    {
        StyleBoxFlat starStyle = AstralUiKit.MakeTacticalPanel(
            starCost.Fill,
            starCost.Accent,
            cornerRadius: 2,
            borderWidth: 1,
            shadowSize: 0);
        starStyle.ContentMarginLeft = 4.0f;
        starStyle.ContentMarginRight = 4.0f;
        starStyle.ContentMarginTop = 0.0f;
        starStyle.ContentMarginBottom = 0.0f;
        pill.AddThemeStyleboxOverride("panel", starStyle);

        AstralUiKit.StyleMonoLabel(label, 11, starCost.Accent, bold: true);
        label.Text = starCost.Text;
    }
}
