using AstralBreach.Domain.Content.Traits;

namespace AstralBreach.Application.Rules;

/// <summary>The trait synergy figures the glossary words.</summary>
/// <param name="Player">The bonuses the player's squad earns at each tier.</param>
/// <param name="Tier1Threshold">The unique allied units that bring a trait to its first tier.</param>
/// <param name="Tier2Threshold">The unique allied units that bring a trait to its second tier.</param>
public sealed record TraitFigures(TraitBonusTable Player, int Tier1Threshold, int Tier2Threshold);
