using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// All player-facing wording for the Astral Foundry's permanent Unit Ascension tributes, built directly from the
/// Domain snapshot's prices and offer count so numbers never drift.
/// </summary>
public static class ForgeAscensionText
{
    public const string AscendTabLabel = "ASCEND UNIT";
    public const string AscendButtonLabel = "ASCEND UNIT";
    public const string TargetStepHeader = "STEP 2: PICK A UNIT CARD TO ASCEND";
    public const string DefaultSacrificeStepHeader = "STEP 3: CHOOSE TRIBUTE SACRIFICE";
    public const string PickUnitToAscend = "Pick a Unit card in Step 2 to ascend.";
    public const string PickUnitForSacrifices = "Pick a Unit card in Step 2 to see sacrifices.";
    public const string NoEligibleSacrifice = "No eligible sacrifice for this tribute.";

    /// <summary>What the target list says when every Unit card already sits at the top starting tier.</summary>
    public static string NoUnitToAscend => $"All Unit cards are already at {PromotionStageText.Named(PromotionTiers.Apex)}.";

    private const string StashGearLocation = "STASH";
    private const string CommanderGearLocation = "COMMANDER";

    /// <summary>The tab's tooltip, for a foundry that offers <paramref name="offerCount"/> tributes.</summary>
    public static string AscendTabTooltip(int offerCount) => string.Create(
        CultureInfo.InvariantCulture,
        $"Raise a Unit card's starting tier using 1 of {offerCount} tributes");

    /// <summary>The header over the tribute cards, for a foundry that offers <paramref name="offerCount"/> tributes.</summary>
    public static string TributeStepHeader(int offerCount) => string.Create(
        CultureInfo.InvariantCulture, $"STEP 1: PICK 1 OF {offerCount} TRIBUTES");

    /// <summary>What the confirm bar asks before a tribute is picked, for a foundry that offers <paramref name="offerCount"/> tributes.</summary>
    public static string ChooseTribute(int offerCount) => string.Create(
        CultureInfo.InvariantCulture, $"Pick 1 of the {offerCount} tributes above.");

    public static string OptionEyebrow(int optionNumber) => string.Create(CultureInfo.InvariantCulture, $"OPTION {optionNumber}");

    /// <summary>Where a gear item sits: <paramref name="holderName"/> is the deck card's name, needed only for a deck card's gear.</summary>
    public static string GearLocation(GearSacrificeSource source, string? holderName) => source switch
    {
        GearSacrificeSource.Stash => StashGearLocation,
        GearSacrificeSource.Commander => CommanderGearLocation,
        GearSacrificeSource.DeckCard => $"ON: {(holderName ?? throw new ArgumentException("A deck card's gear needs its card's name.", nameof(holderName))).ToUpperInvariant()}",
        _ => throw new ArgumentOutOfRangeException(nameof(source), source, "Unknown gear sacrifice source.")
    };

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
            $"{CardStartingTierText.Jump(PromotionTiers.Base, PromotionTiers.Veteran)}: {TierCost(offer.Tribute, offer.VeteranPrice)}");
    }

    public static string ApexOfferLine(ForgeAscensionOfferSnapshot offer)
    {
        ArgumentNullException.ThrowIfNull(offer);
        return string.Create(
            CultureInfo.InvariantCulture,
            $"{CardStartingTierText.Jump(PromotionTiers.Veteran, PromotionTiers.Apex)}: {TierCost(offer.Tribute, offer.ApexPrice)}");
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

    /// <summary>What the confirm bar asks of a tribute that destroys an asset, once a unit is picked.</summary>
    public static string WaitingForSacrifice(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.UnitCannibalize => "Pick another Unit card in Step 3 to destroy.",
        ForgeAscensionTributeKind.GearSmelt => "Pick a Gear item in Step 3 to smelt.",
        ForgeAscensionTributeKind.RelicOffering => "Pick a non-starter Relic in Step 3 to dismantle.",
        ForgeAscensionTributeKind.OverclockedPurge => "Pick another +1 card in Step 3 to burn.",
        ForgeAscensionTributeKind.TacticalLiquidation => "Pick an Order, Augment, or Banner in Step 3 to burn.",
        ForgeAscensionTributeKind.AstralBullion
            or ForgeAscensionTributeKind.BloodTithe => throw new ArgumentOutOfRangeException(
                nameof(kind), kind, "This tribute waits for no sacrifice pick."),
        _ => throw UnknownTribute(kind)
    };

    public static string CannotAfford(ForgeAscensionTributeKind kind) => kind switch
    {
        ForgeAscensionTributeKind.AstralBullion => "Not enough Salvage.",
        ForgeAscensionTributeKind.BloodTithe => "Not enough Hull HP or Salvage.",
        ForgeAscensionTributeKind.UnitCannibalize
            or ForgeAscensionTributeKind.GearSmelt
            or ForgeAscensionTributeKind.RelicOffering
            or ForgeAscensionTributeKind.OverclockedPurge
            or ForgeAscensionTributeKind.TacticalLiquidation => "Not enough Salvage or eligible sacrifice.",
        _ => throw UnknownTribute(kind)
    };

    /// <summary>What the confirm bar says of a tribute that destroys no asset.</summary>
    public static string ReadySummary(string unitName, int nextTier, string costSummary) =>
        $"Ready: Ascend [{unitName}] to {PromotionStageText.Named(nextTier)} ({costSummary}).";

    /// <summary>What the confirm bar says of a tribute that destroys <paramref name="sacrificeLabel"/>.</summary>
    public static string ReadySummaryWithSacrifice(string unitName, int nextTier, string costSummary, string sacrificeLabel) =>
        $"Ready: Ascend [{unitName}] to {PromotionStageText.Named(nextTier)} — Sacrifice [{sacrificeLabel}] ({costSummary}).";

    /// <summary>
    /// The note under <paramref name="card"/> when it is offered as a sacrifice: its description, and, while it holds gear,
    /// that the gear is not destroyed with it.
    /// </summary>
    public static string CardSacrificeNote(RunCardSnapshot card)
    {
        ArgumentNullException.ThrowIfNull(card);
        string description = card.Definition.Description;
        return card.Loadout.Gear.EquippedItemIds.Count > 0
            ? $"{description}\n(Equipped gear returns to Stash.)"
            : description;
    }

    /// <summary>The ledger a resource-only tribute shows while no unit is picked: its current figures.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> destroys an asset, so it shows a sacrifice list, not a ledger.</exception>
    public static string LedgerBeforePick(ForgeAscensionTributeKind kind, RunCommanderSnapshot commander, int salvage)
    {
        ArgumentNullException.ThrowIfNull(commander);
        return kind switch
        {
            ForgeAscensionTributeKind.AstralBullion => string.Create(
                CultureInfo.InvariantCulture,
                $"Salvage: {salvage}\nPick a Unit card in Step 2 to see its cost."),
            ForgeAscensionTributeKind.BloodTithe => string.Create(
                CultureInfo.InvariantCulture,
                $"Hull: {commander.CurrentHp}/{commander.MaxHp}  ·  Salvage: {salvage}\nPick a Unit card in Step 2 to see its cost."),
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge
                or ForgeAscensionTributeKind.TacticalLiquidation => throw NoLedger(kind),
            _ => throw UnknownTribute(kind)
        };
    }

    /// <summary>The ledger a resource-only tribute shows for a picked unit: what paying <paramref name="price"/> leaves.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> destroys an asset, so it shows a sacrifice list, not a ledger.</exception>
    public static string LedgerNote(ForgeAscensionTributeKind kind, ForgeAscensionTierPriceSnapshot price, RunCommanderSnapshot commander, int salvage)
    {
        ArgumentNullException.ThrowIfNull(price);
        ArgumentNullException.ThrowIfNull(commander);
        return kind switch
        {
            ForgeAscensionTributeKind.AstralBullion => string.Create(
                CultureInfo.InvariantCulture,
                $"Cost: -{price.SalvageCost} Salvage\nSalvage: {salvage} → {price.ResourcesAfter.Salvage}"),
            ForgeAscensionTributeKind.BloodTithe => BloodTitheLedger(commander, price, salvage),
            ForgeAscensionTributeKind.UnitCannibalize
                or ForgeAscensionTributeKind.GearSmelt
                or ForgeAscensionTributeKind.RelicOffering
                or ForgeAscensionTributeKind.OverclockedPurge
                or ForgeAscensionTributeKind.TacticalLiquidation => throw NoLedger(kind),
            _ => throw UnknownTribute(kind)
        };
    }

    private static ArgumentOutOfRangeException NoLedger(ForgeAscensionTributeKind kind) =>
        new(nameof(kind), kind, "This tribute destroys an asset, so it shows no resource ledger.");

    private static string BloodTitheLedger(RunCommanderSnapshot commander, ForgeAscensionTierPriceSnapshot price, int salvage)
    {
        ForgeAscensionResourcesSnapshot after = price.ResourcesAfter;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"Cost: -{price.HullHpCost} HP, -{price.MaxHpCost} Max HP (permanent) + {price.SalvageCost} Salvage\nHull: {commander.CurrentHp}/{commander.MaxHp} → {after.HullHp}/{after.MaxHp}  ·  Salvage: {salvage} → {after.Salvage}");
    }

    private static ArgumentOutOfRangeException UnknownTribute(ForgeAscensionTributeKind kind) =>
        new(nameof(kind), kind, "Unknown Forge Ascension tribute kind.");
}
