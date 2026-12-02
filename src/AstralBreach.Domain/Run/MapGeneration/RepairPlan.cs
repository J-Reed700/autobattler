using System.Collections.Immutable;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>A budget <see cref="BudgetRepair"/> brings up to its minimum, and the floors it promotes on, the spans tried in turn.</summary>
internal sealed record RepairPlan(MapNodeType Type, ImmutableArray<FloorSpan> Spans);
