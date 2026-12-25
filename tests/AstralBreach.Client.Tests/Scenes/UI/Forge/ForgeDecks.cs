using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Forge;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Forge;

/// <summary>The real content's cards the forge tests deal from, and the forge a deck of them makes.</summary>
internal sealed class ForgeDecks
{
    /// <summary>A rest whose figures the rules don't have, so nothing can be repeating the rule's own.</summary>
    public static readonly ForgeRestSnapshot Rest = new(MaxHpPercent: 40, Heal: 21, HpAfter: 83, ActualGain: 21);

    public ForgeDecks(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        Catalog = catalog;
    }

    public IContentCatalog Catalog { get; }

    /// <summary>A Starter unit, costing 3.</summary>
    public CardDefinition Unit => Catalog.GetCard(new CardDefId("card_railgunner"));

    /// <summary>A Common banner, costing 1.</summary>
    public CardDefinition Banner => Catalog.GetCard(new CardDefId("card_mana_relay"));

    /// <summary>A Common order, costing 1.</summary>
    public CardDefinition Order => Catalog.GetCard(new CardDefId("card_siphon_surge"));

    /// <summary>A Common augment, costing 2.</summary>
    public CardDefinition Augment => Catalog.GetCard(new CardDefId("card_shield_reflect"));

    public CardEnchantmentDefinition Bastion => Catalog.GetEnchantment(new EnchantmentDefId("ench_bastion"));

    /// <summary>The Salvage the fixture's Astral Bullion tribute asks, which no rule asks.</summary>
    public const int BullionSalvage = 77;

    /// <summary>The forge for a commander at <paramref name="hull"/> of 88 with <paramref name="salvage"/> and <paramref name="deck"/>.</summary>
    public ForgeCampModel Forge(int hull, int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        ForgeCampMapper.Map(Commander(hull), Inventory(salvage, deck), Catalog, ActiveForge(deck, salvage));

    /// <summary>
    /// The open forge camp's snapshot for <paramref name="deck"/>: an Astral Bullion tribute every ascendable unit can pay
    /// and a Unit Cannibalize tribute each pays with another unit of the deck, when there is one.
    /// </summary>
    public static ForgeCampSnapshot ActiveForge(IReadOnlyList<RunCardSnapshot> deck, int salvage)
    {
        List<RunCardSnapshot> ascendable = [.. deck.Where(static card => card.Forge.CanAscend)];
        var bullionPrice = new ForgeAscensionTierPriceSnapshot(
            PromotionTiers.Veteran, BullionSalvage, HullHpCost: 0, MaxHpCost: 0, CanAffordResources: true,
            new ForgeAscensionResourcesSnapshot(salvage - BullionSalvage, HullHp: 62, MaxHp: 88));
        ForgeAscensionTierPriceSnapshot apexPrice = bullionPrice with { TargetTier = PromotionTiers.Apex };
        var none = new ForgeAscensionSacrificesSnapshot(ForgeSacrificeKind.None, DestroysNothing: true, [], []);
        var card = new ForgeAscensionSacrificesSnapshot(ForgeSacrificeKind.Card, DestroysNothing: false, [], []);
        return new ForgeCampSnapshot(
        [
            new ForgeAscensionOfferSnapshot(
                ForgeAscensionTributeKind.AstralBullion,
                bullionPrice,
                apexPrice,
                [.. ascendable.Select(unit => new ForgeAscensionOptionSnapshot(unit.RunCardId, bullionPrice, [], CanAscendNow: true))],
                none),
            new ForgeAscensionOfferSnapshot(
                ForgeAscensionTributeKind.UnitCannibalize,
                bullionPrice,
                apexPrice,
                [.. ascendable.Select(unit => CannibalizeOption(unit, ascendable, bullionPrice))],
                card)
        ]);
    }

    /// <summary>The forge for a commander at 62 of 88 with 80 Salvage and <paramref name="deck"/>.</summary>
    public ForgeCampModel Forge(IReadOnlyList<RunCardSnapshot> deck) => Forge(hull: 62, salvage: 80, deck);

    public RunCommanderSnapshot Commander(int hull) =>
        RunSnapshots.Commander(Catalog.GetCommander(new CommanderDefId("vaelis")), hull, maxHp: 88) with { ForgeRest = Rest };

    private static ForgeAscensionOptionSnapshot CannibalizeOption(
        RunCardSnapshot unit, IReadOnlyList<RunCardSnapshot> units, ForgeAscensionTierPriceSnapshot price)
    {
        List<RunCardId> others = [.. units.Where(other => other.RunCardId != unit.RunCardId).Select(static other => other.RunCardId)];
        return new ForgeAscensionOptionSnapshot(unit.RunCardId, price, others, CanAscendNow: others.Count > 0);
    }

    private static RunInventorySnapshot Inventory(int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        RunSnapshots.Inventory(salvage, deck, relics: [], stash: [], minimumDeckSize: 10);
}
