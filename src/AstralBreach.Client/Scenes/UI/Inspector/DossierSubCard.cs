using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A small dossier card: a muted title over a body whose keywords open the Codex.</summary>
internal static class DossierSubCard
{
    /// <summary>The panel of <paramref name="card"/>.</summary>
    public static PanelContainer Create(DossierSubCardModel card)
    {
        (PanelContainer panel, VBoxContainer column) = DossierCardShell.Create(DossierPalette.SubCardEdge(card.Accent), separation: 2);

        Label titleLabel = DossierLabels.Mono(card.Title, 10, DossierPalette.SubCardTitle(card.Accent), bold: true, letterSpacing: 0);
        titleLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        column.AddChild(titleLabel);

        column.AddChild(DossierLabels.Glossary(card.Body, 11));
        return panel;
    }
}
