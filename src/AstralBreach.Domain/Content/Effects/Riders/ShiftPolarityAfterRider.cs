namespace AstralBreach.Domain.Content.Effects.Riders;

/// <summary>
/// Shifts the battle's polarity after the step has acted, with BonusConduit extra conduit.
/// </summary>
public sealed record ShiftPolarityAfterRider(int BonusConduit) : StepRider;
