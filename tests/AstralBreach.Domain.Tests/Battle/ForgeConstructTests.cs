using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>Where a newly forged construct is built.</summary>
public sealed class ForgeConstructTests
{
    private static readonly UnitDefId ConstructId = new("unit_net_construct");
    private static readonly HexCoord CommanderStart = HexCoord.FromOffset(0, 3);

    [Fact]
    public void AConstructIsBuiltBesideTheCommanderWhereverTheCommanderStands()
    {
        BattleAggregate battle = WithConstruct().Build();
        HexCoord forward = HexCoord.FromOffset(2, 0);
        Assert.True(battle.TryMoveUnit(battle.PlayerCommanderId, forward));

        battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);
        Unit construct = Built(battle);

        Assert.Equal(1, forward.DistanceTo(battle.Grid.GetUnitPosition(construct.Id)!.Value));
    }

    [Fact]
    public void WithTheCommanderFallenAConstructIsBuiltOnTheCommandersStartingHex()
    {
        BattleAggregate battle = WithConstruct().Build();
        battle.DealDamage(null, battle.PlayerCommanderId, 10_000, DamageType.True, DamageOrigin.Attack);

        battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);
        Unit construct = Built(battle);

        Assert.Equal(CommanderStart, battle.Grid.GetUnitPosition(construct.Id));
    }

    /// <summary>
    /// With every hex of the deploy zone taken, a construct is built on the open hex nearest the commander, which lies
    /// in the first column past the player's starting columns.
    /// </summary>
    [Fact]
    public void WithTheDeployZoneFullAConstructIsBuiltOnTheNearestOpenHex()
    {
        UnitDefId fillerId = new("unit_net_filler");
        BattleAggregate battle = WithConstruct()
            .WithUnit(new UnitDefinitionBuilder().Named(fillerId, "Net Filler").Build())
            .Build();
        int cardId = 1;
        foreach (HexCoord hex in battle.Grid.AllHexes.Where(hex => battle.Grid.IsInStartingZone(Faction.Player, hex) && hex != CommanderStart).ToList())
        {
            Assert.NotNull(battle.TryDeployUnitFromCard(fillerId, Faction.Player, hex, new CardInstanceId(cardId++), DeployedCardLoadouts.Plain));
        }

        battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);
        Unit construct = Built(battle);

        (int column, _) = battle.Grid.GetUnitPosition(construct.Id)!.Value.ToOffset();
        Assert.Equal(3, column);
    }

    private static BattleBuilder WithConstruct() =>
        new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(ConstructId, "Net Construct").Build());

    private static Unit Built(BattleAggregate battle) =>
        Assert.Single(battle.GetAliveUnits(Faction.Player), unit => unit.Definition.Id == ConstructId);
}
