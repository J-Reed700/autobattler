namespace AstralBreach.Application.Rules;

/// <summary>What Plasma Burn does.</summary>
/// <param name="DamagePerStack">The Flux damage each stack deals.</param>
/// <param name="TickSeconds">The seconds between one tick of damage and the next.</param>
/// <param name="StacksShedPerTick">The stacks each tick sheds.</param>
public sealed record PlasmaBurnFigures(int DamagePerStack, double TickSeconds, int StacksShedPerTick);
