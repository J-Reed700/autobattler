using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Forge;

/// <summary>
/// Maps the open Forge Camp's rolled Ascension tribute and player loadout into <see cref="ForgeAscensionModel"/>.
/// Every cost, eligible sacrifice list, and affordability verdict comes straight from <see cref="ForgeCampSnapshot"/>.
/// </summary>
internal static class ForgeAscendMapper
{
    public static ForgeAscensionModel Map(
        ForgeCampSnapshot forge,
        RunCommanderSnapshot commander,
        RunInventorySnapshot inventory,
        IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(forge);
        ArgumentNullException.ThrowIfNull(commander);
        ArgumentNullException.ThrowIfNull(inventory);
        ArgumentNullException.ThrowIfNull(catalog);

        Dictionary<RunCardId, RunCardSnapshot> deckById = inventory.Deck.ToDictionary(static card => card.RunCardId);
        List<ForgeAscendOfferModel> offers = forge.AscensionOffers
            .Select(offer => MapOffer(offer, deckById, commander, inventory.Salvage, catalog))
            .ToList();
        return new ForgeAscensionModel(
            offers,
            ForgeAscensionText.AscendTabTooltip(offers.Count),
            ForgeAscensionText.TributeStepHeader(offers.Count),
            ForgeAscensionText.ChooseTribute(offers.Count));
    }

    private static ForgeAscendOfferModel MapOffer(
        ForgeAscensionOfferSnapshot offer,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        RunCommanderSnapshot commander,
        int salvage,
        IContentCatalog catalog)
    {
        bool hasLedger = offer.Sacrifices.DestroysNothing;
        List<ForgeAscendTargetModel> targets = offer.AscensionOptions
            .Select(option => TargetRow(offer.Tribute, option, hasLedger, deckById, commander, salvage))
            .ToList();
        List<ForgeAscendSacrificeRowModel> shared = BuildSharedSacrifices(offer.Sacrifices, deckById, catalog);
        string? defaultLedger = hasLedger ? ForgeAscensionText.LedgerBeforePick(offer.Tribute, commander, salvage) : null;
        var choices = new ForgeAscendOfferChoices(targets, new ForgeAscendSharedSacrifices(shared, defaultLedger));

        return new ForgeAscendOfferModel(
            offer.Tribute,
            ForgeAscensionText.TributeTitle(offer.Tribute),
            ForgeAscensionText.VeteranOfferLine(offer),
            ForgeAscensionText.ApexOfferLine(offer),
            ForgeAscensionText.SacrificeStepHeader(offer.Tribute),
            offer.Sacrifices,
            choices);
    }

    private static ForgeAscendTargetModel TargetRow(
        ForgeAscensionTributeKind tribute,
        ForgeAscensionOptionSnapshot option,
        bool hasLedger,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        RunCommanderSnapshot commander,
        int salvage)
    {
        RunCardSnapshot card = deckById[option.TargetCardId];
        CardDefinition def = card.Definition;
        PromotionStage nextStage = PromotionTiers.StageOf(option.Price.TargetTier);
        var portrait = new CardArtSubject(def.Play.CardType, def.Play.DeployUnitDefId, def.Name, def.Description, nextStage);
        var cardModel = new ForgeCardModel(
            card.RunCardId,
            def.Play.CardType,
            BadgeText.For(def.Play.CardType),
            portrait,
            def.Description,
            EnchantmentBadgeText.ForCard(card));

        List<ForgeAscendSacrificeRowModel> cardSacrifices = option.EligibleSacrificeCardIds
            .Select(id => CardSacrificeRow(deckById[id]))
            .ToList();
        string? ledgerNote = hasLedger ? ForgeAscensionText.LedgerNote(tribute, option.Price, commander, salvage) : null;
        string costSummary = ForgeAscensionText.TierCost(tribute, option.Price);

        return new ForgeAscendTargetModel(
            cardModel,
            CardNameText.WithUpgrade(def.Name, card.Loadout.UpgradeLevel),
            CardStartingTierText.Jump(card.Loadout.StartingTier, option.Price.TargetTier),
            option.Price.TargetTier,
            costSummary,
            option.CanAscendNow,
            new ForgeAscendTargetOptions(cardSacrifices, ledgerNote));
    }

    private static ForgeAscendSacrificeRowModel CardSacrificeRow(RunCardSnapshot card)
    {
        CardDefinition def = card.Definition;
        string typeBadge = BadgeText.For(def.Play.CardType);
        string badge = CardStartingTierText.WithBadge(typeBadge, card.Loadout.StartingTier);
        string note = ForgeAscensionText.CardSacrificeNote(card);
        var portrait = new CardArtSubject(
            def.Play.CardType, def.Play.DeployUnitDefId, def.Name, def.Description, card.Loadout.StartingStage);
        return new ForgeAscendSacrificeRowModel(
            ForgeSacrifice.OfCard(card.RunCardId),
            CostedCardNameText.For(card),
            badge,
            note,
            portrait);
    }

    private static List<ForgeAscendSacrificeRowModel> BuildSharedSacrifices(
        ForgeAscensionSacrificesSnapshot sacrifices,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        IContentCatalog catalog)
    {
        return sacrifices.Required switch
        {
            ForgeSacrificeKind.Gear => sacrifices.EligibleGear.Select(target => GearSacrificeRow(target, deckById, catalog)).ToList(),
            ForgeSacrificeKind.Relic => sacrifices.EligibleRelics.Select(relicId => RelicSacrificeRow(relicId, catalog)).ToList(),
            ForgeSacrificeKind.None or ForgeSacrificeKind.Card => [],
            _ => throw new ArgumentOutOfRangeException(nameof(sacrifices), sacrifices.Required, "Unknown sacrifice kind.")
        };
    }

    private static ForgeAscendSacrificeRowModel GearSacrificeRow(
        GearSacrificeTarget target,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        IContentCatalog catalog)
    {
        ItemDefinition item = catalog.GetItem(target.ItemId);
        // The holder is named with its stars, so gear on an ascended copy of a unit reads apart from gear on a base one.
        string? holderName = target.CardId is { } cardId ? HolderName(deckById[cardId]) : null;
        return new ForgeAscendSacrificeRowModel(
            ForgeSacrifice.OfGear(target),
            item.Name,
            ForgeAscensionText.GearLocation(target.Source, holderName),
            item.Description,
            Portrait: null);
    }

    private static string HolderName(RunCardSnapshot holder) =>
        CardStartingTierText.WithBadge(holder.Definition.Name, holder.Loadout.StartingTier);

    private static ForgeAscendSacrificeRowModel RelicSacrificeRow(RelicDefId relicId, IContentCatalog catalog)
    {
        RelicDefinition relic = catalog.GetRelic(relicId);
        return new ForgeAscendSacrificeRowModel(
            ForgeSacrifice.OfRelic(relicId),
            relic.Name,
            BadgeText.For(relic.Rarity),
            relic.Description,
            Portrait: null);
    }
}
