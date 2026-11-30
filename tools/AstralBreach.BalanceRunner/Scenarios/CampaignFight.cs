using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Scenarios;

/// <summary>One fight of the draft campaign: the act and tier it draws its encounter from, and the map floor it is fought on.</summary>
internal readonly record struct CampaignFight(int Act, EncounterTier Tier, int FloorIndex);
