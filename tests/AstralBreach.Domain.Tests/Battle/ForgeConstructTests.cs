using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Content;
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
        Assert.True(battle.MoveUnit(battle.PlayerCommanderId, forward));

        Unit? construct = battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);

        Assert.NotNull(construct);
        Assert.Equal(1, forward.DistanceTo(battle.Grid.GetUnitPosition(construct.Id)!.Value));
    }

    [Fact]
    public void WithTheCommanderFallenAConstructIsBuiltOnTheCommandersStartingHex()
    {
        BattleAggregate battle = WithConstruct().Build();
        battle.DealDamage(null, battle.PlayerCommanderId, 10_000, DamageType.True);

        Unit? construct = battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);

        Assert.NotNull(construct);
        Assert.Equal(CommanderStart, battle.Grid.GetUnitPosition(construct.Id));
    }

    /// <summary>
    /// With every hex of the deploy zone taken, a construct is built on the open hex nearest the commander, which lies
    /// in the first column past the player's starting columns.
    /// </summary>
    [Fact]
    public void WithTheDeployZoneFullAConstructIsBuiltOnTheNearestOpenHex()
    {
        BattleBuilder builder = WithConstruct();
        int placeholder = 1000;
        foreach (HexCoord hex in builder.Grid.AllHexes.Where(hex => builder.Grid.IsInStartingZone(Faction.Player, hex) && hex != CommanderStart))
        {
            Assert.True(builder.Grid.TryPlace(new UnitId(placeholder++), hex));
        }

        BattleAggregate battle = builder.Build();

        Unit? construct = battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);

        Assert.NotNull(construct);
        (int column, _) = battle.Grid.GetUnitPosition(construct.Id)!.Value.ToOffset();
        Assert.Equal(3, column);
    }

    /// <summary>A reforge only strengthens: a negative attack or health bonus counts as none.</summary>
    [Fact]
    public void AReforgeNeverWeakensTheConstruct()
    {
        BattleAggregate battle = WithConstruct().Build();
        Unit? construct = battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus: 0);
        Assert.NotNull(construct);
        int attack = construct.Stats.Offense.Attack;
        int maxHp = construct.Stats.MaxHp;

        Assert.Same(construct, battle.ForgeConstruct(ConstructId, attackBonus: -3, hpBonus: -3, shieldBonus: 0));

        Assert.Equal(attack, construct.Stats.Offense.Attack);
        Assert.Equal(maxHp, construct.Stats.MaxHp);
    }

    /// <summary>
    /// A negative shield bonus counts as none, so it takes nothing from the Forge synergy's armament: a construct forged
    /// with a bonus of -3 beside a Forge squad is shielded as much as one forged with none.
    /// </summary>
    [Fact]
    public void ANegativeShieldBonusTakesNothingFromTheForgeArmament()
    {
        int armament = ShieldOfAConstructForgedBesideAForgeSquad(shieldBonus: 0);

        Assert.True(armament > 0);
        Assert.Equal(armament, ShieldOfAConstructForgedBesideAForgeSquad(shieldBonus: -3));
    }

    private static BattleBuilder WithConstruct() =>
        new BattleBuilder().WithUnit(new UnitDefinitionBuilder().Named(ConstructId, "Net Construct").Build());

    /// <summary>The commander and an ally, two different Forge units, reach the synergy's first tier before the forging.</summary>
    private static int ShieldOfAConstructForgedBesideAForgeSquad(int shieldBonus)
    {
        UnitDefId allyId = new("unit_net_forge_ally");
        UnitDefinition commander = new UnitDefinitionBuilder()
            .Named(BattleBuilder.CommanderId, "Net Commander")
            .OfClass(UnitClass.Commander)
            .WithTraits(UnitTrait.Forge)
            .Build();
        BattleAggregate battle = WithConstruct()
            .WithUnit(commander)
            .WithUnit(new UnitDefinitionBuilder().Named(allyId, "Net Forge Ally").WithTraits(UnitTrait.Forge).Build())
            .Build();
        Assert.NotNull(battle.DeployUnitFromCard(allyId, Faction.Player, HexCoord.FromOffset(0, 0), new CardInstanceId(1)));

        Unit? construct = battle.ForgeConstruct(ConstructId, attackBonus: 0, hpBonus: 0, shieldBonus);

        Assert.NotNull(construct);
        return construct.Shield;
    }
}
