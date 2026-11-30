namespace AstralBreach.Domain.Run;

/// <summary>
/// How far <see cref="MapGeneration.ActMapGenerator"/> strays a node's drawn position, either way, so the map doesn't read as a grid;
/// the boss never strays.
/// </summary>
internal static class MapNodeJitter
{
    /// <summary>The most a node strays from its lane.</summary>
    public const double MaxX = 0.22;

    /// <summary>The most a node strays from its floor.</summary>
    public const double MaxY = 0.24;
}
