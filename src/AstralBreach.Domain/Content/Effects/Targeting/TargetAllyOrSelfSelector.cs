namespace AstralBreach.Domain.Content.Effects.Targeting;

/// <summary>
/// The primary target when it is an ally, else the source unit when that is an ally.
/// </summary>
public sealed record TargetAllyOrSelfSelector : TargetSelector;
