namespace AstralBreach.Domain.Run;

/// <summary>An inclusive range of floors making up one named sector span on an act's star-chart.</summary>
public readonly record struct ActMapSectorSpan(int StartFloor, int EndFloor);
