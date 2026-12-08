using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>Shows a unit's dossier: its header and tags, its vitals and stat grid, then its kit, statuses and loadout.</summary>
internal static class UnitDossierView
{
    /// <summary>Adds <paramref name="dossier"/> to the end of the dossier's <paramref name="content"/>.</summary>
    public static void Show(ArtLibrary art, VBoxContainer content, UnitDossierModel dossier)
    {
        AddHeader(art, content, dossier.Header);

        // Micro-tags: Class / Hero / Archetype / Targeting / Traits / Special flags
        DossierTagRow.AddTo(content, dossier.Tags);
        if (dossier.Traits.Count > 0)
        {
            DossierFlow.AddTo(content, dossier.Traits);
        }

        content.AddChild(DossierLabels.Line(dossier.Targeting));
        content.AddChild(DossierLabels.HairlineRule());
        AddVitals(content, dossier.Vitals);
        UnitStatGrid.AddTo(content, dossier.Stats);
        AddSections(content, dossier.Sections);
    }

    // Header: Inset Portrait + Mono Eyebrow + Chakra Petch Name + Optional Commander Cosmetic Strip
    private static void AddHeader(ArtLibrary art, VBoxContainer content, UnitDossierHeaderModel header)
    {
        HBoxContainer titleRow = DossierTitle.Row(10);
        content.AddChild(titleRow);

        DossierPortrait.AddToTitleRow(titleRow, art.GetUnitPortrait(header.Portrait, header.Stage), header.Cosmetics);

        VBoxContainer headerCol = DossierTitle.Column(2);
        titleRow.AddChild(headerCol);
        headerCol.AddChild(DossierLabels.Eyebrow(header.Eyebrow, header.EyebrowInk));
        headerCol.AddChild(DossierLabels.Name(header.Name));

        CosmeticTrophyChips.AddStrip(content, header.Cosmetics);
    }

    // Vitals: restrained sage HP, frosted steel Shield, slate cobalt Mana
    private static void AddVitals(VBoxContainer content, UnitVitalsModel vitals)
    {
        content.AddChild(VitalBar.Create(vitals.Hp));
        if (vitals.Shield is VitalBarModel shield)
        {
            content.AddChild(VitalBar.Create(shield));
        }

        content.AddChild(vitals.Mana is VitalBarModel mana
            ? VitalBar.Create(mana)
            : DossierLabels.Line(UnitDossierText.PassiveMana));
    }

    private static void AddSections(VBoxContainer content, UnitDossierSectionsModel sections)
    {
        // Unit Ascension Status (Tier 2+ unlocked bonus or next Tier preview)
        AddCard(content, sections.Ascension);

        // Active Ability
        AddCard(content, sections.Active);

        // Innate Triggers
        foreach (DossierSubCardModel innate in sections.Innates)
        {
            content.AddChild(DossierSubCard.Create(innate));
        }

        // Boss Phases
        foreach (DossierSubCardModel phase in sections.BossPhases)
        {
            content.AddChild(DossierSubCard.Create(phase));
        }

        // Active Statuses
        if (sections.Statuses is { } statuses)
        {
            content.AddChild(DossierLabels.SectionHeader(UnitDossierText.StatusesHeader));
            DossierFlow.AddTo(content, statuses);
        }

        // Attached Armaments & Augments
        AddArmaments(content, sections.Armaments);

        // Equipped Cybernetic Gear
        DossierGear.AddTo(content, sections.Gear);
    }

    private static void AddCard(VBoxContainer content, DossierSubCardModel? card)
    {
        if (card is not null)
        {
            content.AddChild(DossierSubCard.Create(card));
        }
    }

    private static void AddArmaments(VBoxContainer content, IReadOnlyList<ArmamentCardModel> armaments)
    {
        if (armaments.Count == 0)
        {
            return;
        }

        content.AddChild(DossierLabels.SectionHeader(UnitDossierText.ArmamentsHeader));
        foreach (ArmamentCardModel armament in armaments)
        {
            content.AddChild(ArmamentSubCard.Create(armament));
        }
    }
}
