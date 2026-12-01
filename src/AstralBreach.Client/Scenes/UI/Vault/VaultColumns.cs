using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Vault;

/// <summary>The vault's columns: the gear module, the relic and the salvage cache it offers, and a column holding none.</summary>
internal static class VaultColumns
{
    /// <summary>The column offering <paramref name="gear"/>, whose CLAIM GEAR button calls <paramref name="claim"/>.</summary>
    public static PanelContainer Gear(VaultGearModel gear, Action claim)
    {
        ArgumentNullException.ThrowIfNull(gear);
        Color rarityColor = AstralUiKit.ForItemRarity(gear.Heading.Rarity);
        PanelContainer card = VaultColumnShell.Create(rarityColor, disabled: false, out VBoxContainer content);

        GearCardHeading.Add(content, gear.Heading);
        VaultColumnBody.AddDescription(content, gear.Description);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM GEAR", minHeight: 42f, fontSize: 13);
        claimBtn.Pressed += claim;
        VaultColumnBody.AddFooterButton(content, claimBtn);
        return card;
    }

    /// <summary>The column offering <paramref name="relic"/>, whose CLAIM RELIC button calls <paramref name="claim"/>.</summary>
    public static PanelContainer Relic(VaultRelicModel relic, Action claim)
    {
        ArgumentNullException.ThrowIfNull(relic);
        Color rarityColor = RelicRarityColor.For(relic.Rarity);
        PanelContainer card = VaultColumnShell.Create(rarityColor, disabled: false, out VBoxContainer content);

        OfferHeading.AddTopRow(content, ArtRegistry.GetCardArt(relic.ArtKey), "ANCIENT RELIC", relic.RarityBadge, rarityColor);
        OfferHeading.AddName(content, relic.Name);
        VaultColumnBody.AddDescription(content, relic.Description);

        Button claimBtn = AstralUiKit.CreatePrimaryButton("CLAIM RELIC", minHeight: 42f, fontSize: 13);
        claimBtn.Pressed += claim;
        VaultColumnBody.AddFooterButton(content, claimBtn);
        return card;
    }

    /// <summary>
    /// The column offering <paramref name="cache"/> under <paramref name="eyebrow"/>, whose EXTRACT CACHE button calls
    /// <paramref name="extract"/>.
    /// </summary>
    public static PanelContainer Cache(string eyebrow, VaultCacheModel cache, Action extract)
    {
        ArgumentNullException.ThrowIfNull(cache);
        PanelContainer card = VaultColumnShell.Create(AstralPalette.ShieldCyan, disabled: false, out VBoxContainer content);

        OfferHeading.AddTopRow(content, ArtRegistry.GetMapIcon("map_icon_vault"), eyebrow, "CACHE", AstralPalette.ShieldCyan);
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
        PanelContainer card = VaultColumnShell.Create(AstralPalette.Hairline, disabled: true, out VBoxContainer content);

        OfferHeading.AddTopRowWithoutEmblem(content, closed.Eyebrow, closed.Badge, AstralPalette.TextDim);
        VaultColumnBody.AddTitle(content, closed.Title, AstralPalette.TextMuted);
        VaultColumnBody.AddDescription(content, closed.Description);

        Button btn = AstralUiKit.CreateSecondaryButton(closed.Button, minHeight: 42f, fontSize: 12);
        btn.Disabled = true;
        VaultColumnBody.AddFooterButton(content, btn);
        return card;
    }
}
