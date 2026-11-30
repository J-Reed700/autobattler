using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Statistics;

/// <summary>The unit a row of the unit report measures, with its faction, class and the energy cost of the card that deploys it.</summary>
internal sealed record UnitIdentity(string UnitDefId, string Faction, UnitClass Class, int Cost);
