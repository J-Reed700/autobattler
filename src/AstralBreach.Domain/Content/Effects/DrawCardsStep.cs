namespace AstralBreach.Domain.Content.Effects;

/// <summary>
/// A player effect draws Cards cards.
/// </summary>
public sealed record DrawCardsStep(int Cards) : EffectStep;
