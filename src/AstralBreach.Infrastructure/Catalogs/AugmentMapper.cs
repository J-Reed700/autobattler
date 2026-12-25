using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Stats;
using AstralBreach.Domain.Events;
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
            Name: fields.NonBlankText(nameof(augment.Name), augment.Name),
            Description: fields.NonBlankText(nameof(augment.Description), augment.Description),
            Reaction: Reaction(augment, fields, effects),
            Attachment: Attachment(augment, fields));

    // Equipment that only grants stats names no event kind, and states nothing a reaction would need.
    private static TriggerReaction? Reaction(AugmentDto augment, EntryFields fields, EffectJsonReader effects)
    {
        if (augment.EventKind is null)
        {
            ReportReactionWithoutEvent(augment, fields, effects);
            return null;
        }

        bool known = DomainEventKinds.TryParse(augment.EventKind, out DomainEventKind kind);
        if (!known)
        {
            fields.ReportAt(nameof(augment.EventKind), ContentProblemKind.UnknownEventKind, augment.EventKind);
        }

        TriggerPriority priority = fields.Stated(nameof(augment.Priority), augment.Priority);
        TriggerScope scope = fields.Stated(nameof(augment.Scope), augment.Scope);
        IReadOnlyList<EffectStep> steps = effects.ReadSteps(augment.Effects, fields.At(nameof(augment.Effects)), minCount: 1);

        return known
            ? new TriggerReaction(
                kind,
                priority,
                scope,
                steps,
                AfterActivations: augment.AfterActivations,
                FireOnce: augment.FireOnce)
            : null;
    }

    private static void ReportReactionWithoutEvent(AugmentDto augment, EntryFields fields, EffectJsonReader effects)
    {
        if (augment.Effects.ValueKind == JsonValueKind.Undefined &&
            augment.Priority is null &&
            augment.Scope is null &&
            !augment.AfterActivationsStated &&
            !augment.FireOnceStated)
        {
            return;
        }

        // A step the loader cannot read is reported with the rest of the effects, whether or not they can ever fire.
        effects.ReadSteps(augment.Effects, fields.At(nameof(augment.Effects)), minCount: 0);
        fields.ReportAt(nameof(augment.EventKind), ContentProblemKind.MissingEventKind, string.Empty);
    }

    private static TriggerAttachment Attachment(AugmentDto augment, EntryFields fields) => new(
        Slot: fields.Stated(nameof(augment.SlotCategory), augment.SlotCategory),
        StatBonuses: new StatModifier
        {
            MaxHp = augment.BonusMaxHp,
            Attack = augment.BonusAttack,
            Flux = augment.BonusFlux,
            Armor = augment.BonusArmor,
            Haste = augment.BonusHaste,
            Leech = augment.BonusLeech,
            Range = augment.BonusRange
        },
        Thorns: augment.BonusThorns,
        Shield: augment.GrantShieldOnAttach,
        PromotesTarget: augment.PromotesTargetOnAttach,
        Unlock: augment.Unlocks is { } unlock ? Unlock(unlock, fields.Child(nameof(augment.Unlocks), unlock)) : null);

    private static TierUnlock? Unlock(UnlockDto unlock, EntryFields fields)
    {
        if (!fields.TryStated(nameof(unlock.Tier), unlock.Tier, out int tier))
        {
            return null;
        }

        switch (tier)
        {
            case PromotionTiers.Apex:
                if (unlock.Archetype is not null)
                {
                    fields.ReportAt(nameof(unlock.Archetype), ContentProblemKind.UnknownField, "archetype");
                }

                return new ApexUnlock();
            case PromotionTiers.Veteran:
                return new ArchetypeUnlock(fields.Stated(nameof(unlock.Archetype), unlock.Archetype));
            default:
                fields.ReportAt(nameof(unlock.Tier), ContentProblemKind.ValueOutOfRange, tier.ToString(CultureInfo.InvariantCulture));
                return null;
        }
    }

    private sealed class AugmentDto : ContentEntry
    {
        public string? Name { get; init; }
        public string? Description { get; init; }
        public string? EventKind { get; init; }
        public TriggerPriority? Priority { get; init; }
        public TriggerScope? Scope { get; init; }

        public int AfterActivations
        {
            get;
            init
            {
                field = value;
                AfterActivationsStated = true;
            }
        } = 1;

        public bool FireOnce
        {
            get;
            init
            {
                field = value;
                FireOnceStated = true;
            }
        }

        [JsonIgnore]
        public bool AfterActivationsStated { get; private init; }

        [JsonIgnore]
        public bool FireOnceStated { get; private init; }

        [JsonConverter(typeof(EffectJsonConverter))]
        public JsonElement Effects { get; init; }

        public ArmamentSlot? SlotCategory { get; init; }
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
        public UnlockDto? Unlocks { get; init; }
    }

    private sealed class UnlockDto : KeyCheckedObject
    {
        public int? Tier { get; init; }
        public MovementArchetype? Archetype { get; init; }
    }
}
