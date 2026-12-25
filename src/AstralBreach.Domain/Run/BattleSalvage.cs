using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The Salvage a won battle pays: a base for its kind that grows with each act, a bonus for battles deep in an act, and
/// the bonus of the node's sector modifier.
/// </summary>
public static class BattleSalvage
{
    public const int SkirmishReward = 35;
    public const int EliteReward = 70;
    public const int BossReward = 120;

    private const int SkirmishRisePerAct = 18;
    private const int EliteRisePerAct = 25;
    private const int BossRisePerAct = 45;

    /// <summary>Battles from this floor on pay a bonus for each floor past the one before it.</summary>
    private const int FirstBonusFloor = 3;

    private const int SkirmishBonusPerFloor = 3;
    private const int EliteBonusPerFloor = 4;

    /// <summary>The Salvage the boss won on <paramref name="boss"/> pays.</summary>
    /// <exception cref="ArgumentException"><paramref name="boss"/> is not a boss node.</exception>
    public static int ForBoss(MapNode boss, int actNumber)
    {
        ArgumentNullException.ThrowIfNull(boss);
        if (boss.NodeType != MapNodeType.Boss)
        {
            throw new ArgumentException($"Node {boss.Id} is a {boss.NodeType}, not a boss.", nameof(boss));
        }

        return SectorModifierRules.For(boss.Modifier).Salvage.Apply(BossReward + ((actNumber - 1) * BossRisePerAct));
    }

    /// <summary>The Salvage a skirmish or elite won on <paramref name="node"/> pays.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not a playable act, or <paramref name="node"/> is not a skirmish or elite node.</exception>
    public static int ForBattle(MapNode node, int actNumber)
    {
        ArgumentNullException.ThrowIfNull(node);
        if (!RunActs.IsAct(actNumber))
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {RunActs.PlayedRange}.");
        }

        bool elite = node.NodeType switch
        {
            MapNodeType.Elite => true,
            MapNodeType.Skirmish => false,
            MapNodeType.Boss or MapNodeType.ForgeCamp or MapNodeType.VoidMarket or
                MapNodeType.AnomalyShrine or MapNodeType.TreasureVault or MapNodeType.ArmoryRelay =>
                throw new ArgumentOutOfRangeException(nameof(node), node.NodeType, $"Node {node.Id} is a {node.NodeType}, not a skirmish or elite."),
            _ => throw new ArgumentOutOfRangeException(nameof(node), node.NodeType, $"Undefined node type {node.NodeType}.")
        };
        int baseSalvage = elite
            ? EliteReward + ((actNumber - 1) * EliteRisePerAct)
            : SkirmishReward + ((actNumber - 1) * SkirmishRisePerAct);
        int floorBonus = node.Placement.Floor >= FirstBonusFloor
            ? (node.Placement.Floor - (FirstBonusFloor - 1)) * (elite ? EliteBonusPerFloor : SkirmishBonusPerFloor)
            : 0;
        return SectorModifierRules.For(node.Modifier).Salvage.Apply(baseSalvage + floorBonus);
    }
}
