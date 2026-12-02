using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>What the dossier shows while nothing is hovered: its title over a hint on what to hover.</summary>
internal static class DossierPlaceholder
{
    /// <summary>Adds the placeholder to the end of the dossier's <paramref name="content"/>.</summary>
    public static void Show(VBoxContainer content)
    {
        content.AddChild(DossierLabels.Mono(DossierText.PlaceholderTitle, 10, AstralPalette.TextDim, bold: true, letterSpacing: 2));
        var hint = new Label
        {
            Text = DossierText.PlaceholderHint,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        AstralUiKit.StyleBodyLabel(hint, 11, AstralPalette.TextSecondary, semiBold: false);
        hint.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        content.AddChild(hint);
    }
}
