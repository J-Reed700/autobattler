namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>An item and its weight in a <see cref="WeightedRoll"/>.</summary>
internal readonly record struct Weighted<T>(T Item, double Weight);
