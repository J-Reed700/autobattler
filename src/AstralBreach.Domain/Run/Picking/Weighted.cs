namespace AstralBreach.Domain.Run.Picking;

/// <summary>An item and its weight in a <see cref="WeightedDraw.PickByFraction{T}"/>.</summary>
internal readonly record struct Weighted<T>(T Item, double Weight);
