namespace AstralBreach.Application.Rules;

/// <summary>What Stasis does.</summary>
/// <param name="SlowPerStack">The share of Haste and mana regeneration each stack takes off.</param>
/// <param name="MaxSlow">The most the stacks take off together, as a share.</param>
/// <param name="FreezeStacks">The stacks that freeze the unit.</param>
/// <param name="FreezeSeconds">How long the freeze lasts.</param>
public sealed record StasisFigures(double SlowPerStack, double MaxSlow, int FreezeStacks, double FreezeSeconds);
