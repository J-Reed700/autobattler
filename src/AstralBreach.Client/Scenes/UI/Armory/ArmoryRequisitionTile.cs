using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// A schematic's tile on the REQUISITION CARD tab: its cost, badges, art, name and description, and DRAFT SCHEMATIC.
/// </summary>
internal static class ArmoryRequisitionTile
{
    /// <summary>Builds <paramref name="offer"/>'s tile, whose DRAFT SCHEMATIC button calls <paramref name="draft"/>.</summary>
    public static PanelContainer Build(ArtLibrary art, ArmoryRequisitionModel offer, Action draft)
    {
        ArgumentNullException.ThrowIfNull(offer);
        ArgumentNullException.ThrowIfNull(draft);
        ArmoryCardFaceModel face = offer.Face;
        Color typeColor = AstralPalette.ForCardType(face.Type);

        PanelContainer card = CardShell.Create(
            new CardShellModel(typeColor, new Vector2(292f, 330f), CardShellWidth.Centered, CardShellPadding.Snug, CardShellState.Open),
            out VBoxContainer content);

        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        content.AddChild(topRow);

        topRow.AddChild(CostSquare.Create(face.Cost, CostTone.Printed));
        AddBadges(topRow, face, typeColor, offer.UpgradedBadge);

        CardArtSubject subject = offer.Art;
        Texture2D cardArt = art.ResolveCardArtwork(subject.Type, subject.DeployUnit, null, subject.Name, subject.Description, subject.StartingStage);
        content.AddChild(CardBannerBuilder.CreateArtBanner(cardArt, typeColor, 60f, BannerBrightness.Lit, AstralPalette.SurfaceElevated));

        var nameLbl = new Label { Text = face.Name, AutowrapMode = TextServer.AutowrapMode.WordSmart };
        AstralUiKit.StyleDisplayLabel(nameLbl, 16, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        var descRich = new GlossaryRichText { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, SizeFlagsVertical = Control.SizeFlags.ExpandFill };
        descRich.SetGlossaryText(face.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button draftBtn = AstralUiKit.CreatePrimaryButton("DRAFT SCHEMATIC", minHeight: 38f, fontSize: 12);
        draftBtn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        draftBtn.Pressed += draft;
        content.AddChild(draftBtn);

        return card;
    }

    // The type and rarity badges side by side, with the upgrade's badge under them when the schematic has one.
    private static void AddBadges(HBoxContainer topRow, ArmoryCardFaceModel face, Color typeColor, string? upgradedBadge)
    {
        var badgeCol = new VBoxContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        badgeCol.AddThemeConstantOverride("separation", 4);
        topRow.AddChild(badgeCol);

        var typeRow = new HBoxContainer();
        typeRow.AddThemeConstantOverride("separation", 6);
        badgeCol.AddChild(typeRow);

        typeRow.AddChild(AstralUiKit.CreateBadge(face.TypeBadge, typeColor, 9));
        if (face.RarityBadge is not null)
        {
            typeRow.AddChild(AstralUiKit.CreateBadge(face.RarityBadge, AstralUiKit.ForCardRarity(face.Rarity), 9));
        }

        if (upgradedBadge is not null)
        {
            var upgradeRow = new HBoxContainer();
            badgeCol.AddChild(upgradeRow);
            upgradeRow.AddChild(AstralUiKit.CreateBadge(upgradedBadge, AstralPalette.AccentBrass, 9));
        }
    }
}
