namespace AstralBreach.Domain.Content.Effects.Riders;

/// <summary>
/// Spends all the player's Stars before the step acts; amounts per star still count the Stars held at the
/// start.
/// </summary>
public sealed record SpendAllStarsRider : StepRider;
