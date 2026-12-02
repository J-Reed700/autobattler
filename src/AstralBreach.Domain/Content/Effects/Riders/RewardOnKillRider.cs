namespace AstralBreach.Domain.Content.Effects.Riders;

/// <summary>
/// When a hit of the step killed a unit, a player effect gains Energy energy and draws Cards cards.
/// </summary>
public sealed record RewardOnKillRider(int Energy, int Cards) : StepRider;
