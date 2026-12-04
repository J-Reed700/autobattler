using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Armory;

/// <summary>A gear module's card on the DRAFT GEAR tab: its rarity, name, stats and description, and CLAIM MODULE.</summary>
internal static class ArmoryGearCard
{
    /// <summary>Builds <paramref name="gear"/>'s card, whose CLAIM MODULE button calls <paramref name="claim"/>.</summary>
    public static PanelContainer Build(ArtLibrary art, ArmoryGearModel gear, Action claim)
    {
        ArgumentNullException.ThrowIfNull(gear);
        ArgumentNullException.ThrowIfNull(claim);
        Color rarityColor = AstralUiKit.ForItemRarity(gear.Heading.Rarity);

        PanelContainer card = CardShell.Create(
            new CardShellModel(rarityColor, new Vector2(390f, 300f), CardShellWidth.Centered, CardShellPadding.Snug, CardShellState.Open),
            out VBoxContainer content);

        GearCardHeading.Add(art, content, gear.Heading);

        var descRich = new GlossaryRichText
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ExpandFill
        };
        descRich.SetGlossaryText(gear.Description, fontSize: 13, baseColor: AstralPalette.TextSecondary);
        content.AddChild(descRich);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM MODULE", minHeight: 40f, fontSize: 13);
        claimBtn.SizeFlagsHorizontal = Control.SizeFlags.ExpandFill;
        claimBtn.Pressed += claim;
        content.AddChild(claimBtn);

        return card;
    }
}
