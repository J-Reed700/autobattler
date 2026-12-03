using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>How the units of a battle are numbered.</summary>
public sealed class UnitNumberingTests
{
    private static readonly UnitDefId AllyId = new("unit_net_ally");

    /// <summary>
    /// A unit refused its hex still spends an id, so the units after it keep the numbers that battle records and
    /// replays carry: with the commander numbered 1 and the opening enemy 2, a deploy onto the commander's hex spends
    /// 3 and the next unit is numbered 4.
    /// </summary>
    [Fact]
    public void AUnitRefusedItsHexStillSpendsAnId()
    {
        BattleAggregate battle = new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(AllyId, "Net Ally").Build()).Build();
        HexCoord taken = battle.Grid.GetUnitPosition(battle.PlayerCommanderId)!.Value;

        Assert.Null(battle.TryDeployUnitFromCard(AllyId, Faction.Player, taken, new CardInstanceId(1), 0, null, []));
        Unit? deployed = battle.TryDeployUnitFromCard(AllyId, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(2), 0, null, []);

        Assert.Equal(new UnitId(1), battle.PlayerCommanderId);
        Assert.Equal(new UnitId(4), deployed?.Id);
    }
}
