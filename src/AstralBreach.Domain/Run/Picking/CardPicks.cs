using System.Collections.Immutable;
using AstralBreach.Domain.Content;

namespace AstralBreach.Domain.Run.Picking;

/// <summary>The cards an offer picked, and the offer history once they are recorded in it.</summary>
internal sealed record CardPicks(ImmutableArray<CardDefinition> Cards, CardOfferHistory History);
