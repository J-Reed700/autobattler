using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>An attached augment's card: its slot badge beside its name, then the bonuses it adds and its description.</summary>
internal static class ArmamentSubCard
{
    /// <summary>The panel of <paramref name="card"/>.</summary>
    public static PanelContainer Create(ArmamentCardModel card)
    {
        (PanelContainer panel, VBoxContainer column) = DossierCardShell.Create(DossierPalette.ArmamentEdge(card.Accent), separation: 3);

        var headerRow = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        headerRow.AddThemeConstantOverride("separation", 5);
        column.AddChild(headerRow);

        headerRow.AddChild(DossierBadge.Create(card.Slot));

        Label titleLabel = DossierLabels.Mono(card.Title, 10, DossierPalette.AccentInk(card.Accent), bold: true, letterSpacing: 0);
        titleLabel.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        titleLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        headerRow.AddChild(titleLabel);

        if (card.Bonuses is string bonuses)
        {
            Label bonusLabel = DossierLabels.Mono(bonuses, 9, AstralPalette.ForgeMoltenGold, bold: true, letterSpacing: 0);
            bonusLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            column.AddChild(bonusLabel);
        }

        if (card.Description is string description)
        {
            column.AddChild(DossierLabels.Glossary(description, 11));
        }

        return panel;
    }
}
