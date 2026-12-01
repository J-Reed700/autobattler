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
    public static readonly ForgeRestSnapshot Rest = new(MaxHpPercent: 30, Heal: 26, HpAfter: 88);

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

    /// <summary>The forge for a commander at <paramref name="hull"/> of 88 with <paramref name="salvage"/> and <paramref name="deck"/>.</summary>
    public ForgeCampModel Forge(int hull, int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        ForgeCampMapper.Map(Commander(hull), Inventory(salvage, deck), Catalog);

    /// <summary>The forge for a commander at 62 of 88 with 80 Salvage and <paramref name="deck"/>.</summary>
    public ForgeCampModel Forge(IReadOnlyList<RunCardSnapshot> deck) => Forge(hull: 62, salvage: 80, deck);

    public RunCommanderSnapshot Commander(int hull) =>
        new(Catalog.GetCommander(new CommanderDefId("vaelis")), hull, MaxHp: 88, EquippedItemIds: [], Rest);

    private static RunInventorySnapshot Inventory(int salvage, IReadOnlyList<RunCardSnapshot> deck) =>
        new(salvage, deck, Relics: [], ItemStash: [], MinimumDeckSize: 10, MaxItemsPerUnit: 2);
}
