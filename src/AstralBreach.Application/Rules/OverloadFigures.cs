namespace AstralBreach.Application.Rules;

/// <summary>What Overload does.</summary>
/// <param name="DamageMultiplier">What the non-True damage the afflicted unit takes is multiplied by.</param>
/// <param name="ArcDamagePerStack">The Flux damage each stack arcs when an ability hit consumes them.</param>
/// <param name="MaxArcTargets">The most enemies the arc reaches.</param>
public sealed record OverloadFigures(double DamageMultiplier, int ArcDamagePerStack, int MaxArcTargets);
