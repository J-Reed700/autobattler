using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// What a targeted step does to each unit it targets. An action is skipped for a target that has died earlier
/// in the step.
/// </summary>
public abstract record UnitAction : EffectPart;
