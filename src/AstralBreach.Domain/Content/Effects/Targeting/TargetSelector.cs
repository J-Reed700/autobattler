using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// Chooses the units a targeted step acts on, in the order it acts on them. Only living units are chosen.
/// </summary>
public abstract record TargetSelector : EffectPart;
