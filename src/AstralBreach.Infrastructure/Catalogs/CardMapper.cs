using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs.Effects;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps cards.json to the catalog's cards.</summary>
internal static class CardMapper
{
    private const string Section = nameof(IContentDefinitions.Cards);

    public static Dictionary<CardDefId, CardDefinition> Map(ContentLoad load) =>
        load.Entries<CardDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields, load.Effects))
            .ToDictionary(card => card.Id);

    private static CardDefinition ToDefinition(CardDto card, EntryFields fields, EffectJsonReader effects) => new(
        Id: new CardDefId(card.Id),
        Name: fields.StatedText(nameof(card.Name), card.Name),
        Description: fields.StatedText(nameof(card.Description), card.Description),
        CardType: fields.Stated(nameof(card.CardType), card.CardType),
        EnergyCost: fields.Stated(nameof(card.EnergyCost), card.EnergyCost),
        TargetRule: fields.Stated(nameof(card.TargetRule), card.TargetRule),
        DeployUnitDefId: fields.OptionalId(
            nameof(card.DeployUnitDefId),
            fields.StatedOrNull(nameof(card.DeployUnitDefId), card.DeployUnitDefIdStated, card.DeployUnitDefId),
            id => new UnitDefId(id)),
        AugmentDefId: fields.OptionalId(
            nameof(card.AugmentDefId),
            fields.StatedOrNull(nameof(card.AugmentDefId), card.AugmentDefIdStated, card.AugmentDefId),
            id => new AugmentDefId(id)),
        OrderEffects: effects.ReadOptionalSteps(card.OrderEffects, fields.At(nameof(card.OrderEffects)), minCount: 1),
        FactionTag: fields.NonBlankText(nameof(card.FactionTag), card.FactionTag),
        Rarity: fields.Stated(nameof(card.Rarity), card.Rarity),
        IsXCost: card.IsXCost,
        ExhaustsOnPlay: card.ExhaustsOnPlay,
        StarCost: card.StarCost,
        StarsGranted: card.StarsGranted);

    private sealed class CardDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public CardType? CardType { get; init; }
        public int? EnergyCost { get; init; }
        public CardTargetRule? TargetRule { get; init; }

        // Stated on every card, as null for one that deploys no unit or attaches no augment. The serializer sets
        // each only for a card that states it, so a left-out or misspelled key is told apart from none.
        public string? DeployUnitDefId
        {
            get;
            init
            {
                field = value;
                DeployUnitDefIdStated = true;
            }
        }

        public string? AugmentDefId
        {
            get;
            init
            {
                field = value;
                AugmentDefIdStated = true;
            }
        }

        [JsonIgnore]
        public bool DeployUnitDefIdStated { get; private init; }

        [JsonIgnore]
        public bool AugmentDefIdStated { get; private init; }

        [JsonConverter(typeof(EffectJsonConverter))]
        public JsonElement OrderEffects { get; init; }

        public string? FactionTag { get; init; }
        public CardRarity? Rarity { get; init; }
        public bool IsXCost { get; init; }
        public bool ExhaustsOnPlay { get; init; }
        public int StarCost { get; init; }
        public int StarsGranted { get; init; }
    }
}
