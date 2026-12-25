using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The vault's columns: the gear module, the relic and the salvage cache it offers, and a column holding none.</summary>
internal static class VaultColumns
{
    /// <summary>The column offering <paramref name="gear"/>, whose CLAIM GEAR button calls <paramref name="claim"/>.</summary>
    public static PanelContainer Gear(ArtLibrary art, VaultGearModel gear, Action claim)
    {
        ArgumentNullException.ThrowIfNull(gear);
        Color rarityColor = AstralUiKit.ForItemRarity(gear.Heading.Rarity);
        PanelContainer card = VaultCard(rarityColor, CardShellState.Open, out VBoxContainer content);

        GearCardHeading.Add(art, content, gear.Heading);
        VaultColumnBody.AddDescription(content, gear.Description);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM GEAR", minHeight: 42f, fontSize: 13);
        claimBtn.Pressed += claim;
        VaultColumnBody.AddFooterButton(content, claimBtn);
        return card;
    }

    /// <summary>The column offering <paramref name="relic"/>, whose CLAIM RELIC button calls <paramref name="claim"/>.</summary>
    public static PanelContainer Relic(ArtLibrary art, VaultRelicModel relic, Action claim)
    {
        ArgumentNullException.ThrowIfNull(relic);
        Color rarityColor = RelicRarityColor.For(relic.Rarity);
        PanelContainer card = VaultCard(rarityColor, CardShellState.Open, out VBoxContainer content);

        OfferHeading.AddTopRow(content, art.GetCardArt(relic.ArtKind), "ANCIENT RELIC", relic.RarityBadge, rarityColor);
        OfferHeading.AddName(content, relic.Name);
        VaultColumnBody.AddDescription(content, relic.Description);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM RELIC", minHeight: 42f, fontSize: 13);
        claimBtn.Pressed += claim;
        VaultColumnBody.AddFooterButton(content, claimBtn);
        return card;
    }

    /// <summary>The column offering <paramref name="cache"/>, whose EXTRACT CACHE button calls <paramref name="extract"/>.</summary>
    public static PanelContainer Cache(ArtLibrary art, VaultCacheModel cache, Action extract)
    {
        ArgumentNullException.ThrowIfNull(cache);
        PanelContainer card = VaultCard(AstralPalette.ShieldCyan, CardShellState.Open, out VBoxContainer content);

        OfferHeading.AddTopRow(content, art.GetMapIcon("map_icon_vault"), cache.Eyebrow, "CACHE", AstralPalette.ShieldCyan);
        VaultColumnBody.AddTitle(content, cache.Headline, AstralPalette.AccentBrassBright);
        VaultColumnBody.AddDescription(content, cache.Description);

        Button extractBtn = AstralUiKit.CreateSecondaryButton("EXTRACT CACHE", minHeight: 42f, fontSize: 13);
        extractBtn.Pressed += extract;
        VaultColumnBody.AddFooterButton(content, extractBtn);
        return card;
    }

    /// <summary>A greyed-out column reading <paramref name="closed"/>, whose button is disabled.</summary>
    public static PanelContainer Closed(VaultClosedColumnModel closed)
    {
        ArgumentNullException.ThrowIfNull(closed);
        PanelContainer card = VaultCard(AstralPalette.Hairline, CardShellState.Closed, out VBoxContainer content);

        OfferHeading.AddTopRowWithoutEmblem(content, closed.Eyebrow, closed.Badge, AstralPalette.TextDim);
        VaultColumnBody.AddTitle(content, closed.Title, AstralPalette.TextMuted);
        VaultColumnBody.AddDescription(content, closed.Description);

        Button btn = AstralUiKit.CreateSecondaryButton(closed.Button, minHeight: 42f, fontSize: 12);
        btn.Disabled = true;
        VaultColumnBody.AddFooterButton(content, btn);
        return card;
    }

    private static PanelContainer VaultCard(Color accent, CardShellState state, out VBoxContainer content) => CardShell.Create(
        new CardShellModel(accent, new Vector2(0f, 330f), CardShellWidth.Fill, CardShellPadding.Roomy, state),
        out content);
}
