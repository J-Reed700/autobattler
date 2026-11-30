using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content.Effects.Actions;

/// <summary>
/// Consumes all the target's Blight and hits it for DamagePerStack per stack consumed. With a SplashRadius of 1
/// or more, the other living enemies within that radius of the target take half that damage (at least 1).
/// </summary>
public sealed record DetonateBlightAction(int DamagePerStack, DamageType DamageType, int SplashRadius) : UnitAction;
