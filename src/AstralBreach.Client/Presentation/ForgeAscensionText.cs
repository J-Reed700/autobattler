using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// All player-facing wording for the Astral Forge Camp's randomized permanent Unit Ascension tributes, built directly
/// from the Domain snapshot's prices so numbers never drift.
/// </summary>
public static class ForgeAscensionText
{
    public const string AscendTabLabel = "ASCEND UNIT";
    public const string AscendTabTooltip = "Permanently promote a Unit card's deployment tier by picking 1 of 3 Forge tributes";
    public const string AscendButtonLabel = "ASCEND UNIT";

    public static string TributeTitle(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.UnitCannibalize => "CHASSIS CANNIBALIZATION",
        ForgeAscensionTributeKind.BloodTithe => "BLOOD REACTOR TITHE",
        ForgeAscensionTributeKind.AstralBullion => "ASTRAL BULLION VAULT",
        ForgeAscensionTributeKind.GearSmelt => "CYBERNETIC SMELTING",
        ForgeAscensionTributeKind.RelicOffering => "RELIC DISASSEMBLY",
        ForgeAscensionTributeKind.OverclockedPurge => "OVERCLOCKED PURGE",
        ForgeAscensionTributeKind.TacticalLiquidation => "TACTICAL LIQUIDATION",
        _ => throw UnknownTribute(kind)
    };

    public static string VeteranOfferLine(ForgeAscensionOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"★→★★: {TierCost(offer.Tribute, offer.VeteranPrice)}");
    }

    public static string ApexOfferLine(ForgeAscensionOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"★★→★★★: {TierCost(offer.Tribute, offer.ApexPrice)}");
    }

    public static string TributeSummary(ForgeAscensionOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        string veteran = TierCost(offer.Tribute, offer.VeteranPrice);
        string apex = TierCost(offer.Tribute, offer.ApexPrice);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"★ → ★★ Veteran: {veteran}   |   ★★ → ★★★ Apex: {apex}");
    }

    public static string TierCost(ForgeAscensionTributeKind kind, ForgeAscensionTierPriceSnapshot price)
    {
        ArgumentNullException.ThrowIfNull(price);
        string baseAsset = kind switch
        {
            ForgeAscensionTributeKind.UnitCannibalize => "Destroy 1 other Unit card",
            ForgeAscensionTributeKind.BloodTithe => string.Create(
                CultureInfo.InvariantCulture, $"Lose {price.HullHpCost} Hull HP & -{price.MaxHpCost} Max HP"),
            ForgeAscensionTributeKind.AstralBullion => string.Create(
                CultureInfo.InvariantCulture, $"{price.SalvageCost} Salvage"),
            ForgeAscensionTributeKind.GearSmelt => "Smelt 1 Cybernetic Gear",
            ForgeAscensionTributeKind.RelicOffering => "Dismantle 1 non-starter Relic",
            ForgeAscensionTributeKind.OverclockedPurge => "Destroy 1 other +1 card",
            ForgeAscensionTributeKind.TacticalLiquidation => "Destroy 1 Order/Augment/Banner",
            _ => throw UnknownTribute(kind)
        };

        if (kind == ForgeAscensionTributeKind.AstralBullion || price.SalvageCost <= 0)
        {
            return baseAsset;
        }

        return string.Create(CultureInfo.InvariantCulture, $"{baseAsset} + {price.SalvageCost} Salvage");
    }

    public static string SacrificeStepHeader(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.UnitCannibalize => "STEP 3: SACRIFICE ANOTHER UNIT CARD",
        ForgeAscensionTributeKind.GearSmelt => "STEP 3: SMELT A CYBERNETIC GEAR ITEM",
        ForgeAscensionTributeKind.RelicOffering => "STEP 3: DISMANTLE A NON-STARTER RELIC",
        ForgeAscensionTributeKind.OverclockedPurge => "STEP 3: BURN ANOTHER +1 UPGRADED CARD",
        ForgeAscensionTributeKind.TacticalLiquidation => "STEP 3: BURN AN ORDER, AUGMENT OR BANNER",
        ForgeAscensionTributeKind.AstralBullion => "TRIBUTE LEDGER · SALVAGE COST",
        ForgeAscensionTributeKind.BloodTithe => "TRIBUTE LEDGER · HULL & SALVAGE",
        _ => throw UnknownTribute(kind)
    };

    public static string Waiting(ForgeAscensionTributeKind kind, bool targetPicked)
    {
        if (!targetPicked)
        {
            return "Pick a Unit card in Step 2 to permanently ascend its starting deployment tier.";
        }

        return kind switch
        {
            ForgeAscensionTributeKind.UnitCannibalize => "Select another Unit card in Step 3 to destroy as tribute.",
            ForgeAscensionTributeKind.GearSmelt => "Select a Cybernetic Gear item in Step 3 to permanently smelt.",
            ForgeAscensionTributeKind.RelicOffering => "Select a non-starter Relic in Step 3 to permanently dismantle.",
            ForgeAscensionTributeKind.OverclockedPurge => "Select another +1 Upgraded card in Step 3 to burn as tribute.",
            ForgeAscensionTributeKind.TacticalLiquidation => "Select an Order, Augment, or Banner card in Step 3 to burn as tribute.",
            ForgeAscensionTributeKind.AstralBullion => CannotAfford(kind),
            ForgeAscensionTributeKind.BloodTithe => CannotAfford(kind),
            _ => throw UnknownTribute(kind)
        };
    }

    public static string CannotAfford(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.AstralBullion => "Not enough Salvage to pay this Astral Bullion Vault fee.",
        ForgeAscensionTributeKind.BloodTithe => "Not enough Hull HP or Salvage to pay this Blood Reactor Tithe.",
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.GearSmelt
            or ForgeAscensionTributeKind.RelicOffering
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => "Not enough Salvage or eligible sacrifice to pay this tribute.",
        _ => throw UnknownTribute(kind)
    };

    public static string ReadySummary(string unitName, int nextTier, string costSummary, string? sacrificeLabel) =>
        sacrificeLabel is null
            ? $"Ready: Ascend [{unitName}] to {CardStartingTierText.NamedTier(nextTier)} ({costSummary})."
            : $"Ready: Ascend [{unitName}] to {CardStartingTierText.NamedTier(nextTier)} — Sacrifice [{sacrificeLabel}] ({costSummary}).";

    public static string LedgerNote(
        ForgeAscensionTributeKind kind,
        ForgeAscensionTierPriceSnapshot? selectedPrice,
        RunCommanderSnapshot commander,
        int salvage)
    {
        ArgumentNullException.ThrowIfNull(commander);
        if (selectedPrice is null)
        {
            return kind switch
            {
                ForgeAscensionTributeKind.AstralBullion => string.Create(
                    CultureInfo.InvariantCulture,
                    $"Current Salvage: {salvage}\nPick a Unit card in Step 2 to inspect its exact Vault fee."),
                ForgeAscensionTributeKind.BloodTithe => string.Create(
                    CultureInfo.InvariantCulture,
                    $"Current Hull: {commander.CurrentHp}/{commander.MaxHp}  ·  Salvage: {salvage}\nPick a Unit card in Step 2 to inspect its exact Blood Tithe."),
                _ => string.Empty
            };
        }

        return kind switch
        {
            ForgeAscensionTributeKind.AstralBullion => string.Create(
                CultureInfo.InvariantCulture,
                $"Vault Fee: -{selectedPrice.SalvageCost} Salvage\nProjected Salvage: {salvage} → {salvage - selectedPrice.SalvageCost}"),
            ForgeAscensionTributeKind.BloodTithe => BloodTitheLedger(commander, selectedPrice, salvage),
            _ => string.Empty
        };
    }

    private static string BloodTitheLedger(RunCommanderSnapshot commander, ForgeAscensionTierPriceSnapshot price, int salvage)
    {
        int nextMax = commander.MaxHp - price.MaxHpCost;
        int nextHp = Math.Min(nextMax, commander.CurrentHp - price.HullHpCost);
        int nextSalvage = salvage - price.SalvageCost;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Blood Tithe: -{price.HullHpCost} Hull HP, -{price.MaxHpCost} Max HP (permanent) + {price.SalvageCost} Salvage\nProjected Hull: {commander.CurrentHp}/{commander.MaxHp} → {nextHp}/{nextMax}  ·  Salvage: {salvage} → {nextSalvage}");
    }

    private static ArgumentOutOfRangeException UnknownTribute(ForgeAscensionTributeKind kind) =>
        new(nameof(kind), kind, "Unknown Forge Ascension tribute kind.");
}
