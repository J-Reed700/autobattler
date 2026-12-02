using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

internal static class ActMapNodeClassification
{
    public static bool IsSpecial(MapNodeType nodeType) =>
        nodeType is MapNodeType.VoidMarket
            or MapNodeType.ForgeCamp
            or MapNodeType.Elite
            or MapNodeType.AnomalyShrine
            or MapNodeType.ArmoryRelay;

    public static bool IsCombatEncounter(MapNodeType nodeType) =>
        nodeType is MapNodeType.Skirmish or MapNodeType.Elite;
}
