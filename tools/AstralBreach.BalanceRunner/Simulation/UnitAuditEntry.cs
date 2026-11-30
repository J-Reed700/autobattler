using System.Collections.Immutable;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>A unit card to audit, the commander that plays it, and the cards that commander can draw around it.</summary>
internal sealed record UnitAuditEntry(CardDefinition Card, CommanderDefinition Commander, ImmutableArray<CardDefId> DraftPool);
