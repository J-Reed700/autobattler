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
    private const double OverclockedMultiplier = 1.50;
    private const double ReinforcedPerimeterMultiplier = 1.25;
    private const double GravityWellMultiplier = 1.20;
    private const double IonStormMultiplier = 1.15;
    private const int BountySignalBonus = 45;

    public static int ForBoss(int actNumber) => BossReward + ((actNumber - 1) * BossRisePerAct);

    /// <summary>The Salvage a skirmish or elite won on <paramref name="node"/> pays.</summary>
    public static int ForBattle(MapNode node, int actNumber)
    {
        bool elite = node.NodeType == MapNodeType.Elite;
        int baseSalvage = elite
            ? EliteReward + ((actNumber - 1) * EliteRisePerAct)
            : SkirmishReward + ((actNumber - 1) * SkirmishRisePerAct);
        int floorBonus = node.Placement.Floor >= FirstBonusFloor
            ? (node.Placement.Floor - (FirstBonusFloor - 1)) * (elite ? EliteBonusPerFloor : SkirmishBonusPerFloor)
            : 0;
        return WithSectorBonus(baseSalvage + floorBonus, node.Modifier);
    }

    private static int WithSectorBonus(int salvage, SectorModifier modifier) => modifier switch
    {
        SectorModifier.Overclocked => (int)Math.Round(salvage * OverclockedMultiplier),
        SectorModifier.ReinforcedPerimeter => (int)Math.Round(salvage * ReinforcedPerimeterMultiplier),
        SectorModifier.GravityWell => (int)Math.Round(salvage * GravityWellMultiplier),
        SectorModifier.IonStorm => (int)Math.Round(salvage * IonStormMultiplier),
        SectorModifier.BountySignal => salvage + BountySignalBonus,
        _ => salvage
    };
}
