using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

public sealed record TriggerDefinition(
    AugmentDefId Id,
    string Name,
    string Description,
    string EventKind,         // e.g. "AbilityCast", "ShieldGained", "UnitDied", "AttackExecuted", "PulseStarted"
    TriggerPriority Priority,
    bool OwnerOnly,           // True if only fires when event actor == owner unit
    bool AlliedOnly,          // True if fires for any allied unit
    IReadOnlyList<EffectStep> Effects,
    string SlotCategory = TriggerDefinition.DefaultSlotCategory,
    int BonusMaxHp = 0,
    int BonusAttack = 0,
    int BonusFlux = 0,
    int BonusArmor = 0,
    double BonusHaste = 0.0,
    double BonusLeech = 0.0,
    int BonusRange = 0,
    int BonusThorns = 0,
    int GrantShieldOnAttach = 0,
    bool PromotesTargetOnAttach = false)
{
    /// <summary>The slot category of an augment that names none.</summary>
    public const string DefaultSlotCategory = "Augment";
}
