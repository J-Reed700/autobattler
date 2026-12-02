using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// One step of an effect. An effect's steps run in order, each seeing what the previous ones did.
/// </summary>
public abstract record EffectStep : EffectPart;
