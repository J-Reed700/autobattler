using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>
/// A deck card's tile on the REPLICATE CARD tab: its cost, badges, name, enchantment and description, and REPLICATE.
/// </summary>
internal static class ArmoryReplicateTile
{
    /// <summary>
    /// Builds <paramref name="card"/>'s tile, whose REPLICATE button calls <paramref name="replicate"/> and can be
    /// pressed only when <paramref name="enabled"/>.
    /// </summary>
    public static PanelContainer Build(ArmoryDeckCardModel card, bool enabled, Action replicate)
    {
        ArgumentNullException.ThrowIfNull(card);
        ArgumentNullException.ThrowIfNull(replicate);
        ArmoryCardFaceModel face = card.Face;
        Color typeColor = AstralPalette.ForCardType(face.Type);

        PanelContainer tile = CardShell.Create(
            new CardShellModel(typeColor, new Vector2(0f, 196f), CardShellWidth.Fill, CardShellPadding.Snug, CardShellState.Open),
            out VBoxContainer content);

        AddTopRow(content, face, typeColor);
        AddNameAndEnchantment(content, face.Name, card.EnchantmentBadge);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(face.Description, fontSize: 12, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button replicateBtn = AstralUiKit.CreateSecondaryButton("REPLICATE", minHeight: 34f, fontSize: 11);
        replicateBtn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        replicateBtn.Disabled = !enabled;
        replicateBtn.Pressed += replicate;
        content.AddChild(replicateBtn);

        return tile;
    }

    private static void AddNameAndEnchantment(VBoxContainer content, string name, string? enchantmentBadge)
    {
        var nameLbl = new Label
        {
            Text = name,
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleDisplayLabel(nameLbl, 14, AstralPalette.TextPrimary, bold: true);
        content.AddChild(nameLbl);

        if (enchantmentBadge is not null)
        {
            var enchRow = new HBoxContainer();
            content.AddChild(enchRow);
            enchRow.AddChild(AstralUiKit.CreateBadge(enchantmentBadge, AstralPalette.FluxViolet, 9));
        }
    }

    // The cost at the left, and the type and rarity badges pushed to the right.
    private static void AddTopRow(VBoxContainer content, ArmoryCardFaceModel face, Color typeColor)
    {
        var topRow = new HBoxContainer();
        topRow.AddThemeConstantOverride("separation", 6);
        content.AddChild(topRow);

        topRow.AddChild(CostSquare.Create(face.Cost, CostTone.Printed));

        var spacer = new Control { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill, MouseFilter = Control.MouseFilterEnum.Ignore };
        topRow.AddChild(spacer);

        topRow.AddChild(AstralUiKit.CreateBadge(face.TypeBadge, typeColor, 9));
        if (face.RarityBadge is not null)
        {
            topRow.AddChild(AstralUiKit.CreateBadge(face.RarityBadge, AstralUiKit.ForCardRarity(face.Rarity), 9));
        }
    }
}
