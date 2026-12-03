namespace AstralBreach.Application.Rules;

/// <summary>What a promotion gives a unit beyond its Veteran and Apex bonuses.</summary>
/// <param name="MaxHpMultiplier">What the unit's Max HP is multiplied by.</param>
/// <param name="OffenseMultiplier">What the unit's attack and Flux is multiplied by.</param>
/// <param name="HasteMultiplier">What the unit's Haste is multiplied by.</param>
/// <param name="Armor">The armor the unit gains.</param>
public sealed record PromotionFigures(double MaxHpMultiplier, double OffenseMultiplier, double HasteMultiplier, int Armor);
