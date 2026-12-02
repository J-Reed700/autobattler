using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>The relics a boss can reward: the boss relics come first, and the rare relics take their place once a run owns every boss relic.</summary>
internal sealed record RewardRelicPools(ImmutableArray<RelicDefId> Boss, ImmutableArray<RelicDefId> Rare);
