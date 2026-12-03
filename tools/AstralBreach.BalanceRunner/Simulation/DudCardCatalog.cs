using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>
/// The shipped content plus one card of the runner's own: <see cref="Dud"/>, an order that costs more Energy than a
/// battle ever holds, so the bot never plays it. A deck that carries it deals like a deck that carries any other card
/// in its place, which is what lets an audit compare a deck with a card against a deck of the same size without it.
/// </summary>
internal sealed class DudCardCatalog : IContentCatalog
{
    /// <summary>More Energy than any battle holds, so no hand can pay for the card.</summary>
    private const int UnaffordableCost = 99;

    private readonly IContentCatalog _inner;

    public DudCardCatalog(IContentCatalog inner)
    {
        ArgumentNullException.ThrowIfNull(inner);
        if (inner.Cards.ContainsKey(Dud.Id))
        {
            throw new InvalidOperationException($"The content already has a card '{Dud.Id.Value}', which the audit's dud would replace.");
        }

        _inner = inner;
        Cards = new Dictionary<CardDefId, CardDefinition>(inner.Cards) { [Dud.Id] = Dud };
    }

    /// <summary>The card no hand can play: it is not in the shipped content.</summary>
    public static CardDefinition Dud { get; } = new(
        new CardDefId("balance_runner_dud"),
        "Dud",
        "Costs more Energy than a battle holds, so it is never played.",
        FactionTags.Neutral,
        new CardCost(UnaffordableCost),
        new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: []));

    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; }

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments => _inner.Augments;
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units => _inner.Units;
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics => _inner.Relics;
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters => _inner.Encounters;
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders => _inner.Commanders;
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments => _inner.Enchantments;
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents => _inner.AnomalyEvents;
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items => _inner.Items;
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics => _inner.Cosmetics;
    public IReadOnlyDictionary<DoctrineDefId, DoctrineDefinition> Doctrines => _inner.Doctrines;

    public AbilityDefinition GetAbility(AbilityDefId id) => _inner.GetAbility(id);

    public CardDefinition GetCard(CardDefId id) => id == Dud.Id ? Dud : _inner.GetCard(id);

    public UnitDefinition GetUnit(UnitDefId id) => _inner.GetUnit(id);
    public TriggerDefinition GetAugment(AugmentDefId id) => _inner.GetAugment(id);
    public RelicDefinition GetRelic(RelicDefId id) => _inner.GetRelic(id);
    public EncounterDefinition GetEncounter(EncounterDefId id) => _inner.GetEncounter(id);
    public CommanderDefinition GetCommander(CommanderDefId id) => _inner.GetCommander(id);
    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) => _inner.GetEnchantment(id);
    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) => _inner.GetAnomalyEvent(id);
    public ItemDefinition GetItem(ItemDefId id) => _inner.GetItem(id);
    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) => _inner.GetCosmetic(id);
    public DoctrineDefinition GetDoctrine(DoctrineDefId id) => _inner.GetDoctrine(id);
}
