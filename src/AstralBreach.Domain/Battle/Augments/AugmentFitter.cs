using AstralBreach.Domain.Battle.Triggers;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Battle.Augments;

/// <summary>Fits an augment to a unit: the unit carries it and takes its stats, and an augment that acts on events is put into play.</summary>
internal sealed class AugmentFitter(IBattleTriggers triggers)
{
    public void Fit(Unit unit, TriggerDefinition augment)
    {
        unit.AttachAugment(augment);
        unit.ApplyEquipmentTriggerStats(augment);
        if (!string.IsNullOrWhiteSpace(augment.EventKind) && augment.Effects.Count > 0)
        {
            triggers.Register(augment, unit.Id, unit.Faction);
        }
    }
}
