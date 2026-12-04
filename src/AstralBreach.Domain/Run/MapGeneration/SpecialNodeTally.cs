using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// How many rooms of each special type the rolls have placed, against the act's budget for that type in
/// <see cref="ActDensityBudgetRule"/>. Skirmishes have no budget.
/// </summary>
internal sealed class SpecialNodeTally
{
    private readonly Dictionary<MapNodeType, int> _counts =
        Enum.GetValues<MapNodeType>().Where(ActMapNodeClassification.IsSpecial).ToDictionary(static type => type, static _ => 0);

    public int Of(MapNodeType type) => _counts[type];

    public bool HasRoomFor(MapNodeType type) => Of(type) < Budget(type).Max;

    public bool IsShortOf(MapNodeType type) => Of(type) < Budget(type).Min;

    public void Add(MapNodeType type)
    {
        if (type == MapNodeType.Skirmish)
        {
            return;
        }

        if (!ActMapNodeClassification.IsSpecial(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), type, "Only rolled rooms are tallied.");
        }

        _counts[type]++;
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
