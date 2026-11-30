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

    public string Name => "ActDensityBudget";

    public void Validate(ActMap map, List<ActMapRuleViolation> violations)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(violations);

        int marketCount = 0;
        int forgeCount = 0;
        int eliteCount = 0;
        int shrineCount = 0;
        int armoryCount = 0;
        int apexEliteCount = 0;

        for (int i = 0; i < map.Nodes.Count; i++)
        {
            MapNode node = map.Nodes[i];
            if (node.Floor == ActMapGenerator.BossFloor)
            {
                continue;
            }

            switch (node.NodeType)
            {
                case MapNodeType.VoidMarket:
                    marketCount++;
                    break;
                case MapNodeType.ForgeCamp when node.Floor != ActMapGenerator.PreBossForgeFloor:
                    forgeCount++;
                    break;
                case MapNodeType.Elite:
                    eliteCount++;
                    if (node.Modifier == SectorModifier.Overclocked)
                    {
                        apexEliteCount++;
                    }
                    break;
                case MapNodeType.AnomalyShrine:
                    shrineCount++;
                    break;
                case MapNodeType.ArmoryRelay:
                    armoryCount++;
                    break;
            }
        }

        ValidateBudget(violations, "VoidMarket", marketCount, MinVoidMarkets, MaxVoidMarkets);
        ValidateBudget(violations, "Non-PreBoss ForgeCamp", forgeCount, MinForgeCamps, MaxForgeCamps);
        ValidateBudget(violations, "Elite", eliteCount, MinElites, MaxElites);
        ValidateBudget(violations, "AnomalyShrine", shrineCount, MinAnomalyShrines, MaxAnomalyShrines);
        ValidateBudget(violations, "ArmoryRelay", armoryCount, MinArmoryRelays, MaxArmoryRelays);

        if (apexEliteCount < 1)
        {
            violations.Add(new ActMapRuleViolation(Name, "Act must contain at least 1 Overclocked Apex Elite."));
        }
    }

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
