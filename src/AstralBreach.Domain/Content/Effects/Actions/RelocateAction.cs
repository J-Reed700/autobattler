using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Relocates the target unit (including multi-hex immovable units) to a valid anchor hex chosen by
/// <paramref name="Strategy"/>, displacing any single-hex occupants to their nearest open hexes.
/// </summary>
public sealed record RelocateAction(RelocateStrategy Strategy, HexPoint? Destination = null) : UnitAction;
