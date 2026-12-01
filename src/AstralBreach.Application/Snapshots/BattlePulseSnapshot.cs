namespace AstralBreach.Application.Snapshots;

/// <summary>What the battle says about its clash pulse: the pulse it has reached, the ticks left in it, and whether one would start now.</summary>
/// <param name="Number">The pulse the battle has reached.</param>
/// <param name="TicksRemaining">The ticks left in the running clash pulse.</param>
/// <param name="CanStart">Whether a clash pulse would start now, as the battle's mode judges it.</param>
public sealed record BattlePulseSnapshot(int Number, int TicksRemaining, bool CanStart);
