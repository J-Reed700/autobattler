using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// Enforces global Act-level density budgets for special nodes and Apex Elites across the 12-floor map.
/// </summary>
public sealed class ActDensityBudgetRule : IActMapRule
{
    public const int MinVoidMarkets = 2;
    public const int MaxVoidMarkets = 4;
    public const int MinForgeCamps = 2;
    public const int MaxForgeCamps = 4;
    public const int MinElites = 4;
    public const int MaxElites = 8;
    public const int MinAnomalyShrines = 3;
    public const int MaxAnomalyShrines = 6;
    public const int MinArmoryRelays = 2;
    public const int MaxArmoryRelays = 4;
    public const int MinApexElites = 1;

    public string Name => "ActDensityBudget";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        if (RunActs.IsMythicBreach(map.ActNumber) || RunActs.IsVoidDimension(map.ActNumber))
        {
            if (ApexEliteCount(map) < MinApexElites)
            {
                violations.Add(new ActMapRuleViolation(Name, $"Act must contain at least {MinApexElites} Overclocked Apex Elite."));
            }

            return;
        }

        ValidateBudget(violations, "VoidMarket", Count(map, MapNodeType.VoidMarket), MinVoidMarkets, MaxVoidMarkets);
        ValidateBudget(violations, "Non-PreBoss ForgeCamp", Count(map, MapNodeType.ForgeCamp), MinForgeCamps, MaxForgeCamps);
        ValidateBudget(violations, "Elite", Count(map, MapNodeType.Elite), MinElites, MaxElites);
        ValidateBudget(violations, "AnomalyShrine", Count(map, MapNodeType.AnomalyShrine), MinAnomalyShrines, MaxAnomalyShrines);
        ValidateBudget(violations, "ArmoryRelay", Count(map, MapNodeType.ArmoryRelay), MinArmoryRelays, MaxArmoryRelays);

        if (ApexEliteCount(map) < MinApexElites)
        {
            violations.Add(new ActMapRuleViolation(Name, $"Act must contain at least {MinApexElites} Overclocked Apex Elite."));
        }
    }

    /// <summary>The boss floor's node is no budgeted room, and neither are the pre-boss floor's forges, which every path passes.</summary>
    private static IEnumerable<MapNode> BudgetedNodes(ActMap map)
    {
        if (RunActs.IsMythicBreach(map.ActNumber))
        {
            return map.Nodes.Where(static node => node.Placement.Floor != ActMapLayout.MythicBossFloor);
        }

        if (RunActs.IsVoidDimension(map.ActNumber))
        {
            return map.Nodes.Where(static node => node.Placement.Floor != ActMapLayout.VoidBossFloor);
        }

        return map.Nodes.Where(static node => node.Placement.Floor != ActMapLayout.BossFloor
            && !(node.NodeType == MapNodeType.ForgeCamp && node.Placement.Floor == ActMapLayout.PreBossForgeFloor));
    }

    private static int Count(ActMap map, MapNodeType type) => BudgetedNodes(map).Count(node => node.NodeType == type);

    private static int ApexEliteCount(ActMap map) => BudgetedNodes(map).Count(static node => node.NodeType == MapNodeType.Elite && node.IsApex);

    private void ValidateBudget(
        List<ActMapRuleViolation> violations,
        string label,
        int actual,
        int min,
        int max)
    {
        if (actual < min || actual > max)
        {
            violations.Add(new ActMapRuleViolation(
                Name,
                $"{label} count must be in [{min}..{max}], found {actual}."));
        }
    }
}
