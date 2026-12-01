using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.CardFace;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>
/// Shows a card's dossier: its costs and name, its deployed unit's portrait, its tags, its text, its loadout and the
/// keywords its text names.
/// </summary>
internal static class CardDossierView
{
    /// <summary>Adds <paramref name="dossier"/> to the end of the dossier's <paramref name="content"/>.</summary>
    public static void Show(ArtLibrary art, VBoxContainer content, CardDossierModel dossier)
    {
        AddHeader(content, dossier.Header);
        AddPortrait(art, content, dossier.Header.Portrait);

        // Micro-tags
        DossierTagRow.AddTo(content, dossier.Tags);
        if (dossier.Traits.Count > 0)
        {
            DossierFlow.AddTo(content, dossier.Traits);
        }

        if (dossier.Enchantment is not null)
        {
            content.AddChild(DossierSubCard.Create(dossier.Enchantment));
        }

        content.AddChild(DossierLabels.HairlineRule());

        // Card Description (clickable glossary links)
        content.AddChild(DossierLabels.Glossary(dossier.Description, 12));

        // Equipped Cybernetic Gear
        DossierGear.AddTo(content, dossier.Gear);

        // Understated Clickable Keyword Micro-Tags
        AddKeywords(content, dossier.Keywords);
    }

    // Header: Cost square + optional ★ Star cost + Mono eyebrow + Chakra Petch name
    private static void AddHeader(VBoxContainer content, CardDossierHeaderModel header)
    {
        HBoxContainer titleRow = DossierTitle.Row(6);
        content.AddChild(titleRow);

        AddCostSquare(titleRow, header.Cost);
        if (header.StarCost is CardStarCost starCost)
        {
            AddStarCost(titleRow, starCost);
        }

        VBoxContainer titleCol = DossierTitle.Column(1);
        titleRow.AddChild(titleCol);
        titleCol.AddChild(DossierLabels.Eyebrow(header.Eyebrow, header.EyebrowInk));
        titleCol.AddChild(DossierLabels.Name(header.Name));
    }

    private static void AddCostSquare(HBoxContainer titleRow, string cost)
    {
        PanelContainer costPanel = Badge(new Vector2(26, 26));
        StyleBoxFlat costStyle = AstralUiKit.MakeTacticalPanel(
            AstralPalette.AccentBrass,
            AstralPalette.AccentBrass,
            cornerRadius: 2,
            borderWidth: 0,
            shadowSize: 0);
        costStyle.ContentMarginLeft = 4.0f;
        costStyle.ContentMarginRight = 4.0f;
        costStyle.ContentMarginTop = 0.0f;
        costStyle.ContentMarginBottom = 0.0f;
        costPanel.AddThemeStyleboxOverride("panel", costStyle);
        titleRow.AddChild(costPanel);

        costPanel.AddChild(Centered(DossierLabels.Mono(cost, 13, AstralPalette.TextOnBrass, bold: true, letterSpacing: 0)));
    }

    private static void AddStarCost(HBoxContainer titleRow, CardStarCost starCost)
    {
        PanelContainer starPanel = Badge(new Vector2(30, 26));
        Label starLabel = Centered(new Label { MouseFilter = Control.MouseFilterEnum.Ignore });
        CardStarCostPill.Show(starPanel, starLabel, starCost);
        titleRow.AddChild(starPanel);
        starPanel.AddChild(starLabel);
    }

    private static PanelContainer Badge(Vector2 minimumSize) => new()
    {
        CustomMinimumSize = minimumSize,
        SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
        MouseFilter = Control.MouseFilterEnum.Ignore
    };

    private static Label Centered(Label label)
    {
        label.HorizontalAlignment = HorizontalAlignment.Center;
        label.VerticalAlignment = VerticalAlignment.Center;
        return label;
    }

    private static void AddPortrait(ArtLibrary art, VBoxContainer content, UnitDefId? deployedUnitId)
    {
        if (deployedUnitId is not UnitDefId unitId)
        {
            return;
        }

        Texture2D? portrait = art.GetUnitPortrait(unitId);
        if (portrait is not null)
        {
            DossierPortrait.AddToColumn(content, portrait);
        }
    }

    private static void AddKeywords(VBoxContainer content, IReadOnlyList<DossierBadgeModel>? keywords)
    {
        if (keywords is null)
        {
            return;
        }

        content.AddChild(DossierLabels.HairlineRule());
        content.AddChild(DossierLabels.SectionHeader(DossierText.KeywordsHeader));
        DossierFlow.AddTo(content, keywords);
    }
}
