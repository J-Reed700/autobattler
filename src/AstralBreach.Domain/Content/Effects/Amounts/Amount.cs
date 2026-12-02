using AstralBreach.Domain.Content.Effects.Parts;

namespace AstralBreach.Domain.Content.Effects.Amounts;

/// <summary>
/// A number an action computes when it acts on a target. Amounts that scale with stars or conduit use the
/// values the step started with; the source's flux and tier are read when the amount is computed.
/// </summary>
public abstract record Amount : EffectPart;
