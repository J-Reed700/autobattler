using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>A commander entering the draft campaign: its place in the roster, which seeds its runs, and the cards it can draft.</summary>
internal sealed record DraftEntrant(CommanderDefinition Commander, int RosterIndex, ImmutableArray<CardDefId> DraftPool);
