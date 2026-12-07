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
        return new ForgeAscensionModel(offers);
    }

    private static ForgeAscendOfferModel MapOffer(
        ForgeAscensionOfferSnapshot offer,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        RunCommanderSnapshot commander,
        int salvage,
        IContentCatalog catalog)
    {
        bool requiresPick = offer.Sacrifices.RequiresCard || offer.Sacrifices.RequiresGear || offer.Sacrifices.RequiresRelic;
        List<ForgeAscendTargetModel> targets = offer.AscensionOptions
            .Select(option => TargetRow(offer.Tribute, option, deckById, commander, salvage, catalog))
            .ToList();
        List<ForgeAscendSacrificeRowModel> shared = BuildSharedSacrifices(offer.Sacrifices, deckById, catalog);
        string defaultLedger = ForgeAscensionText.LedgerNote(offer.Tribute, selectedPrice: null, commander, salvage);
        var choices = new ForgeAscendOfferChoices(targets, new ForgeAscendSharedSacrifices(shared, defaultLedger));

        return new ForgeAscendOfferModel(
            offer.Tribute,
            ForgeAscensionText.TributeTitle(offer.Tribute),
            ForgeAscensionText.VeteranOfferLine(offer),
            ForgeAscensionText.ApexOfferLine(offer),
            ForgeAscensionText.SacrificeStepHeader(offer.Tribute),
            requiresPick,
            choices);
    }

    private static ForgeAscendTargetModel TargetRow(
        ForgeAscensionTributeKind tribute,
        ForgeAscensionOptionSnapshot option,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        RunCommanderSnapshot commander,
        int salvage,
        IContentCatalog catalog)
    {
        RunCardSnapshot card = deckById[option.TargetCardId];
        CardDefinition def = card.Definition;
        PromotionStage nextStage = PromotionTiers.StageOf(option.NextTier);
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
        string ledgerNote = ForgeAscensionText.LedgerNote(tribute, option.Price, commander, salvage);
        string costSummary = ForgeAscensionText.TierCost(tribute, option.Price);

        return new ForgeAscendTargetModel(
            cardModel,
            CardNameText.WithUpgrade(def.Name, card.Loadout.UpgradeLevel),
            CardStartingTierText.Jump(card.Loadout.StartingTier, option.NextTier),
            option.NextTier,
            costSummary,
            option.CanAscendNow,
            new ForgeAscendTargetOptions(cardSacrifices, ledgerNote));
    }

    private static ForgeAscendSacrificeRowModel CardSacrificeRow(RunCardSnapshot card)
    {
        CardDefinition def = card.Definition;
        string typeBadge = BadgeText.For(def.Play.CardType);
        string badge = CardStartingTierText.PromotedBadge(card.Loadout.StartingTier) is { } stars
            ? $"{typeBadge} · {stars}"
            : typeBadge;
        string note = card.Loadout.Gear.EquippedItemIds.Count > 0
            ? $"{def.Description}\n(Equipped gear returns to your Armory Stash.)"
            : def.Description;
        var portrait = new CardArtSubject(
            def.Play.CardType, def.Play.DeployUnitDefId, def.Name, def.Description, card.Loadout.StartingStage);
        return new ForgeAscendSacrificeRowModel(
            ForgeAscendSacrificeKey.ForCard(card.RunCardId),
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
        if (sacrifices.RequiresGear)
        {
            return sacrifices.EligibleGear.Select(target => GearSacrificeRow(target, deckById, catalog)).ToList();
        }

        if (sacrifices.RequiresRelic)
        {
            return sacrifices.EligibleRelics.Select(relicId => RelicSacrificeRow(relicId, catalog)).ToList();
        }

        return [];
    }

    private static ForgeAscendSacrificeRowModel GearSacrificeRow(
        GearSacrificeTarget target,
        Dictionary<RunCardId, RunCardSnapshot> deckById,
        IContentCatalog catalog)
    {
        ItemDefinition item = catalog.GetItem(target.ItemId);
        string location = target.Source switch
        {
            GearSacrificeSource.Stash => "STASH",
            GearSacrificeSource.Commander => "COMMANDER",
            GearSacrificeSource.DeckCard => target.CardId is { } cardId
                ? $"ON: {deckById[cardId].Definition.Name.ToUpperInvariant()}"
                : throw new InvalidOperationException("DeckCard gear sacrifice target is missing its CardId."),
            _ => throw new ArgumentOutOfRangeException(nameof(target), target.Source, "Unknown gear sacrifice source.")
        };
        return new ForgeAscendSacrificeRowModel(
            ForgeAscendSacrificeKey.ForGear(target),
            item.Name,
            location,
            item.Description,
            Portrait: null);
    }

    private static ForgeAscendSacrificeRowModel RelicSacrificeRow(RelicDefId relicId, IContentCatalog catalog)
    {
        RelicDefinition relic = catalog.GetRelic(relicId);
        return new ForgeAscendSacrificeRowModel(
            ForgeAscendSacrificeKey.ForRelic(relicId),
            relic.Name,
            BadgeText.For(relic.Rarity),
            relic.Description,
            Portrait: null);
    }
}
