using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Services;

/// <summary>
/// Projects the open Astral Forge Camp's offered Ascension tributes into a <see cref="ForgeCampSnapshot"/>, carrying
/// every Domain cost, eligible sacrifice list, and affordability verdict so the Client never re-derives a rule.
/// </summary>
internal static class ForgeCampSnapshotMapper
{
    public static ForgeCampSnapshot ToSnapshot(ForgeCampState forge, RunAggregate run, IContentCatalog catalog)
    {
        var resources = new RunResources(run.CurrentHp, run.MaxHp, run.Salvage);
        IReadOnlyList<GearSacrificeTarget> eligibleGear = ForgeAscensionRules.EligibleGearTargets(
            run.Deck, run.ItemStash, run.CommanderEquippedItemIds);
        IReadOnlyList<RelicDefId> eligibleRelics = ForgeAscensionRules.EligibleRelics(run.Relics);

        var offers = new List<ForgeAscensionOfferSnapshot>(forge.AscensionTributes.Count);
        foreach (ForgeAscensionTributeKind tribute in forge.AscensionTributes)
        {
            offers.Add(BuildOffer(tribute, run, resources, eligibleGear, eligibleRelics, catalog));
        }

        return new ForgeCampSnapshot(offers);
    }

    private static ForgeAscensionOfferSnapshot BuildOffer(
        ForgeAscensionTributeKind tribute,
        RunAggregate run,
        RunResources resources,
        IReadOnlyList<GearSacrificeTarget> eligibleGear,
        IReadOnlyList<RelicDefId> eligibleRelics,
        IContentCatalog catalog)
    {
        ForgeAscensionTierPriceSnapshot veteranPrice = TierPrice(tribute, PromotionTiers.Veteran, resources);
        ForgeAscensionTierPriceSnapshot apexPrice = TierPrice(tribute, PromotionTiers.Apex, resources);
        var sacrifices = new ForgeAscensionSacrificesSnapshot(
            RequiresCard: ForgeAscensionRules.RequiresCardSacrifice(tribute),
            RequiresGear: ForgeAscensionRules.RequiresGearSacrifice(tribute),
            RequiresRelic: ForgeAscensionRules.RequiresRelicSacrifice(tribute),
            DeckCanLoseCard: run.DeckCanLoseCard,
            EligibleGear: eligibleGear,
            EligibleRelics: eligibleRelics);
        IReadOnlyList<ForgeAscensionOptionSnapshot> options = BuildOptions(
            tribute, run.Deck, veteranPrice, apexPrice, sacrifices, catalog);
        return new ForgeAscensionOfferSnapshot(tribute, veteranPrice, apexPrice, options, sacrifices);
    }

    private static ForgeAscensionTierPriceSnapshot TierPrice(
        ForgeAscensionTributeKind tribute, int targetTier, RunResources resources)
    {
        int salvage = ForgeAscensionRules.SalvageCost(tribute, targetTier);
        int hull = ForgeAscensionRules.HullHpCost(tribute, targetTier);
        int maxHp = ForgeAscensionRules.MaxHpCost(tribute, targetTier);
        bool canAfford = resources.CanAfford(salvage) && ForgeAscensionRules.CanPayHealth(resources, hull, maxHp);
        return new ForgeAscensionTierPriceSnapshot(targetTier, salvage, hull, maxHp, canAfford);
    }

    private static List<ForgeAscensionOptionSnapshot> BuildOptions(
        ForgeAscensionTributeKind tribute,
        IReadOnlyList<RunCardEntry> deck,
        ForgeAscensionTierPriceSnapshot veteranPrice,
        ForgeAscensionTierPriceSnapshot apexPrice,
        ForgeAscensionSacrificesSnapshot sacrifices,
        IContentCatalog catalog)
    {
        var options = new List<ForgeAscensionOptionSnapshot>();
        foreach (RunCardEntry target in deck)
        {
            CardDefinition def = catalog.GetCard(target.CardDefId);
            if (!target.CanAscend(def))
            {
                continue;
            }

            int nextTier = target.StartingTier + 1;
            ForgeAscensionTierPriceSnapshot price = nextTier == PromotionTiers.Apex ? apexPrice : veteranPrice;
            IReadOnlyList<RunCardId> cardSacrifices = sacrifices.RequiresCard
                ? EligibleCardSacrifices(tribute, target, deck, catalog)
                : [];
            bool hasSacrifice = HasRequiredSacrifice(sacrifices, cardSacrifices);
            options.Add(new ForgeAscensionOptionSnapshot(
                target.RunCardId,
                nextTier,
                price,
                cardSacrifices,
                CanAscendNow: price.CanAffordResources && hasSacrifice));
        }

        return options;
    }

    private static List<RunCardId> EligibleCardSacrifices(
        ForgeAscensionTributeKind tribute,
        RunCardEntry target,
        IReadOnlyList<RunCardEntry> deck,
        IContentCatalog catalog)
    {
        var ids = new List<RunCardId>();
        foreach (RunCardEntry candidate in deck)
        {
            if (ForgeAscensionRules.IsEligibleCardSacrifice(tribute, target, candidate, catalog.GetCard(candidate.CardDefId)))
            {
                ids.Add(candidate.RunCardId);
            }
        }

        return ids;
    }

    private static bool HasRequiredSacrifice(ForgeAscensionSacrificesSnapshot sacrifices, IReadOnlyList<RunCardId> cardSacrifices)
    {
        if (sacrifices.RequiresCard)
        {
            return sacrifices.DeckCanLoseCard && cardSacrifices.Count > 0;
        }

        if (sacrifices.RequiresGear)
        {
            return sacrifices.EligibleGear.Count > 0;
        }

        if (sacrifices.RequiresRelic)
        {
            return sacrifices.EligibleRelics.Count > 0;
        }

        return true;
    }
}
