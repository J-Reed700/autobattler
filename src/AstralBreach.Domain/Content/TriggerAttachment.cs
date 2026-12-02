using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Domain.Content;

/// <summary>What attaching a trigger to a unit, as an augment or an armament, gives that unit.</summary>
/// <param name="Slot">The slot the trigger fills on the unit.</param>
/// <param name="StatBonuses">The stats the trigger adds to the unit's.</param>
/// <param name="Thorns">The Thorns the trigger adds to the unit's.</param>
/// <param name="Shield">The Shield the unit gains when the trigger is attached.</param>
/// <param name="PromotesTarget">Whether attaching the trigger promotes the unit.</param>
/// <param name="Unlock">The promotion unlock the trigger is, or none for a trigger that is not one.</param>
public sealed record TriggerAttachment(
    ArmamentSlot Slot = ArmamentSlot.Augment,
    StatModifier StatBonuses = default,
    int Thorns = 0,
    int Shield = 0,
    bool PromotesTarget = false,
    TierUnlock? Unlock = null);
