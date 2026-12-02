using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Scenarios;

/// <summary>What a commander's deck and relics gain when the trials fight in the second and third acts.</summary>
internal sealed record CommanderProgressionAdditions(
    ImmutableArray<CardDefId> Act2Cards,
    RelicDefId Act2RareRelic,
    ImmutableArray<CardDefId> Act3Cards);
