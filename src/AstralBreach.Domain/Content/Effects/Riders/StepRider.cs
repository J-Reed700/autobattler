using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Riders;

/// <summary>
/// A rule attached to a targeted step as a whole: a condition for running it, something done before or after
/// its targets, or something every hit of the step also does.
/// </summary>
public abstract record StepRider : EffectPart;
