namespace AstralBreach.Domain.Content.Effects.Riders;

/// <summary>
/// Spends all the player's Embers before the step acts; amounts per Ember still count the Embers held at the
/// start.
/// </summary>
public sealed record SpendAllEmbersRider : StepRider;
