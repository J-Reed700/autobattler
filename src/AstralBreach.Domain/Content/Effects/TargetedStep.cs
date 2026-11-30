using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Parts;
using AstralBreach.Domain.Content.Effects.Riders;
using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// Chooses units with Targets and applies every action, in order, to each unit in turn; Riders apply to the
/// step as a whole.
/// </summary>
public sealed record TargetedStep(
    TargetSelector Targets,
    IReadOnlyList<UnitAction> Actions,
    IReadOnlyList<StepRider> Riders) : EffectStep
{
    public override IEnumerable<NamedPart> Parts =>
    [
        new(nameof(Targets), Targets),
        .. NamedPart.Each(nameof(Actions), Actions),
        .. NamedPart.Each(nameof(Riders), Riders)
    ];
}
