using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs.Effects;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps augments.json to the catalog's augments: the triggers that augment cards, units, relics and equipment carry.</summary>
internal static class AugmentMapper
{
    private const string Section = nameof(IContentDefinitions.Augments);

    public static Dictionary<AugmentDefId, TriggerDefinition> Map(ContentLoad load) =>
        load.Entries<AugmentDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields, load.Effects))
            .ToDictionary(augment => augment.Id);

    private static TriggerDefinition ToDefinition(AugmentDto augment, EntryFields fields, EffectJsonReader effects) =>
        new(
            Id: new AugmentDefId(augment.Id),
            Name: fields.StatedText(nameof(augment.Name), augment.Name),
            Description: fields.StatedText(nameof(augment.Description), augment.Description),
            // Empty for an augment that only grants stats, which listens for no event.
            EventKind: fields.StatedText(nameof(augment.EventKind), augment.EventKind),
            Priority: fields.Stated(nameof(augment.Priority), augment.Priority),
            OwnerOnly: augment.OwnerOnly,
            AlliedOnly: augment.AlliedOnly,
            Effects: effects.ReadSteps(augment.Effects, fields.At(nameof(augment.Effects)), minCount: 0),
            SlotCategory: fields.OptionalText(nameof(augment.SlotCategory), augment.SlotCategory) ?? TriggerDefinition.DefaultSlotCategory,
            BonusMaxHp: augment.BonusMaxHp,
            BonusAttack: augment.BonusAttack,
            BonusFlux: augment.BonusFlux,
            BonusArmor: augment.BonusArmor,
            BonusHaste: augment.BonusHaste,
            BonusLeech: augment.BonusLeech,
            BonusRange: augment.BonusRange,
            BonusThorns: augment.BonusThorns,
            GrantShieldOnAttach: augment.GrantShieldOnAttach,
            PromotesTargetOnAttach: augment.PromotesTargetOnAttach);

    private sealed class AugmentDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public string? EventKind { get; init; }
        public TriggerPriority? Priority { get; init; }
        public bool OwnerOnly { get; init; }
        public bool AlliedOnly { get; init; }

        [JsonConverter(typeof(EffectJsonConverter))]
        public JsonElement Effects { get; init; }

        public string? SlotCategory { get; init; }
        public int BonusMaxHp { get; init; }
        public int BonusAttack { get; init; }
        public int BonusFlux { get; init; }
        public int BonusArmor { get; init; }
        public double BonusHaste { get; init; }
        public double BonusLeech { get; init; }
        public int BonusRange { get; init; }
        public int BonusThorns { get; init; }
        public int GrantShieldOnAttach { get; init; }
        public bool PromotesTargetOnAttach { get; init; }
    }
}
