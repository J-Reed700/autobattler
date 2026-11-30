using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The content a run draws from, taken once when the run starts or is restored: the definitions the run looks up, and
/// the pools it draws offers from. The pools are in <see cref="ContentOrder"/>, so a seed draws the same offers whatever
/// order the content was loaded in.
/// </summary>
internal sealed class RunContent
{
    private readonly IContentDefinitions _definitions;

    private RunContent(IContentDefinitions definitions)
    {
        _definitions = definitions;
        CardPool = ContentOrder.ById(definitions.Cards.Values, static card => card.Id.Value);
        RelicPool = ContentOrder.ById(definitions.Relics.Values, static relic => relic.Id.Value);
        ItemPool = ContentOrder.ById(definitions.Items.Values, static item => item.Id.Value);
        CosmeticPool = ContentOrder.ById(definitions.Cosmetics.Values, static cosmetic => cosmetic.Id.Value);
    }

    public ImmutableArray<CardDefinition> CardPool { get; }

    public ImmutableArray<RelicDefinition> RelicPool { get; }

    public ImmutableArray<ItemDefinition> ItemPool { get; }

    public ImmutableArray<HeroCosmeticDefinition> CosmeticPool { get; }

    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards => _definitions.Cards;

    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics => _definitions.Relics;

    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items => _definitions.Items;

    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments => _definitions.Enchantments;

    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters => _definitions.Encounters;

    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents => _definitions.AnomalyEvents;

    public static RunContent From(IContentDefinitions content) => new(content);

    /// <summary>The definitions of the relics the run owns, in the order it gained them.</summary>
    public IEnumerable<RelicDefinition> OwnedRelics(RunLoadout loadout) => loadout.Relics.Select(relicId => Relics[relicId]);
}
