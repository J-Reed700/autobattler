using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Services;

/// <summary>The choices that define a new run: who leads it, how battles play, its seed and its Breach Depth.</summary>
public sealed record NewRunRequest(CommanderDefId CommanderId, BattleModeKind Mode, ulong Seed, int BreachDepth);
