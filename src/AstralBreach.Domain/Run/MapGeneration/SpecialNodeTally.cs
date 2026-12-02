using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// How many rooms of each special type the rolls have placed, against the act's budget for that type in
/// <see cref="ActDensityBudgetRule"/>. Skirmishes have no budget.
/// </summary>
internal sealed class SpecialNodeTally
{
    private readonly Dictionary<MapNodeType, int> _counts = new()
    {
        [MapNodeType.VoidMarket] = 0,
        [MapNodeType.ForgeCamp] = 0,
        [MapNodeType.Elite] = 0,
        [MapNodeType.AnomalyShrine] = 0,
        [MapNodeType.ArmoryRelay] = 0
    };

    public int Of(MapNodeType type) => _counts[type];

    public bool HasRoomFor(MapNodeType type) => Of(type) < Budget(type).Max;

    public bool IsShortOf(MapNodeType type) => Of(type) < Budget(type).Min;

    public void Add(MapNodeType type)
    {
        switch (type)
        {
            case MapNodeType.Skirmish:
                break;
            case MapNodeType.VoidMarket or MapNodeType.ForgeCamp or MapNodeType.Elite or MapNodeType.AnomalyShrine or MapNodeType.ArmoryRelay:
                _counts[type]++;
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(type), type, "Only rolled rooms are tallied.");
        }
    }

    private static (int Min, int Max) Budget(MapNodeType type) => type switch
    {
        MapNodeType.VoidMarket => (ActDensityBudgetRule.MinVoidMarkets, ActDensityBudgetRule.MaxVoidMarkets),
        MapNodeType.ForgeCamp => (ActDensityBudgetRule.MinForgeCamps, ActDensityBudgetRule.MaxForgeCamps),
        MapNodeType.Elite => (ActDensityBudgetRule.MinElites, ActDensityBudgetRule.MaxElites),
        MapNodeType.AnomalyShrine => (ActDensityBudgetRule.MinAnomalyShrines, ActDensityBudgetRule.MaxAnomalyShrines),
        MapNodeType.ArmoryRelay => (ActDensityBudgetRule.MinArmoryRelays, ActDensityBudgetRule.MaxArmoryRelays),
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, "Only special rooms have a budget.")
    };
}
