using AstralBreach.Domain.Content.Effects.Targeting;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Pulls the target up to Distance hexes toward Toward.
/// </summary>
public sealed record PullAction(HexPoint Toward, int Distance) : UnitAction;
