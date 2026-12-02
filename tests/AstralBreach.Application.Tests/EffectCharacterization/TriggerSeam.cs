using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The only harness code that reads how content defines triggers: the event each one waits for, whose acts it
/// answers, and the relics, units, items and doctrines that carry it. With <see cref="EffectSeam"/>, it is all a rewrite of
/// the effect and trigger model adapts; the arena, the plays and the golden stay as they are.
/// </summary>
internal static class TriggerSeam
{
    public static TriggerShape ShapeOf(IContentCatalog content, AugmentDefId trigger)
    {
        ArgumentNullException.ThrowIfNull(content);
        TriggerDefinition definition = content.GetAugment(trigger);
        return new TriggerShape(EventOf(definition), FilterOf(definition));
    }

    /// <summary>Every relic that carries a trigger, with that trigger, in relic id order.</summary>
    public static IEnumerable<(AugmentDefId Trigger, RelicDefId Relic)> RelicTriggers(IContentCatalog content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Relics.Values
            .OrderBy(relic => relic.Id.Value, StringComparer.Ordinal)
            .Where(relic => relic.Trigger is not null)
            .Select(relic => (relic.Trigger!.Id, relic.Id));
    }

    /// <summary>Every unit's innate triggers, with the unit, in unit id order.</summary>
    public static IEnumerable<(AugmentDefId Trigger, UnitDefId Unit)> InnateTriggers(IContentCatalog content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Units.Values
            .OrderBy(unit => unit.Id.Value, StringComparer.Ordinal)
            .SelectMany(unit => unit.Kit.InnateTriggers.Select(innate => (innate.Id, unit.Id)));
    }

    /// <summary>The triggers that items grant to the commander who carries them.</summary>
    public static IEnumerable<AugmentDefId> ItemTriggers(IContentCatalog content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Items.Values.Select(item => item.Opening.GrantedAugmentId).OfType<AugmentDefId>();
    }

    /// <summary>The triggers that doctrines attach to the enemy that bears them.</summary>
    public static IEnumerable<AugmentDefId> DoctrineTriggers(IContentCatalog content)
    {
        ArgumentNullException.ThrowIfNull(content);
        return content.Doctrines.Values.SelectMany(doctrine => doctrine.Triggers).Select(trigger => trigger.Id);
    }

    // A passive trigger names no event. Content names events as the battle's events do, in any case.
    private static TriggerEvent EventOf(TriggerDefinition definition)
    {
        if (definition.Reaction.EventKind.Length == 0)
        {
            return TriggerEvent.None;
        }

        return Enum.TryParse(definition.Reaction.EventKind, ignoreCase: true, out TriggerEvent kind) && Enum.IsDefined(kind)
            ? kind
            : throw new HarnessFaultException($"Trigger {definition.Id} waits for {definition.Reaction.EventKind}, which the harness cannot raise.");
    }

    private static TriggerFilter FilterOf(TriggerDefinition definition) =>
        definition.Reaction.OwnerOnly ? TriggerFilter.Owner
        : definition.Reaction.AlliedOnly ? TriggerFilter.Allies
        : TriggerFilter.Anyone;
}
