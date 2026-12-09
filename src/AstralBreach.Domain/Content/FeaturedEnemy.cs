using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Content;

/// <summary>The enemy an encounter features, and how far promoted its art shows it.</summary>
/// <param name="DefId">The featured enemy's unit.</param>
/// <param name="Stage">The stage its art shows.</param>
public sealed record FeaturedEnemy(UnitDefId DefId, PromotionStage Stage);
