using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Hits the target for DamagePerStack per Blight stack it carries and consumes half of them, rounded up.
/// </summary>
public sealed record BurstBlightAction(int DamagePerStack, DamageType DamageType) : UnitAction;
