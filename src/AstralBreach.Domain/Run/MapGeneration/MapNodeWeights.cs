using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// Each type's weight in a rolled floor's draw: from <see cref="RolledFloors.FirstLate"/>, skirmishes give way to
/// elites.
/// </summary>
internal static class MapNodeWeights
{
    public static double For(MapNodeType type, int floor) => (type, RolledFloors.IsLate(floor)) switch
    {
        (MapNodeType.Skirmish, false) => 40.0,
        (MapNodeType.Skirmish, true) => 34.0,
        (MapNodeType.Elite, false) => 18.0,
        (MapNodeType.Elite, true) => 24.0,
        (MapNodeType.AnomalyShrine, _) => 18.0,
        (MapNodeType.VoidMarket, _) => 11.0,
        (MapNodeType.ForgeCamp, _) => 11.0,
        (MapNodeType.ArmoryRelay, _) => 12.0,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Only rolled rooms have a weight.")
    };
}
