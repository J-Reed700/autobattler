using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle.Synergies;

/// <summary>
/// The synergies that reach across the board: each side's Chrono, Eclipse and Kinetic act on the foes its own table
/// names, in its own name. The player's reach every foe; the enemy's Chrono reaches only the player's frontline and its
/// Eclipse burns only the player's first unit, and only the player's Eclipse gathers Conduit, which the enemy has none of.
/// </summary>
public sealed class SideFoeSynergyTests
{
    private const int CollisionDamage = 10;

    [Fact]
    public void ThePlayersChronoHoldsEveryEnemyInStasisAsAPulseOpens()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Player, UnitTrait.Chrono, 4).Build();

        squads.BeginPulse();

        Assert.All(squads.Battle.GetAliveUnits(Faction.Enemy), enemy => Assert.Equal(2, StasisOf(enemy)));
        Assert.All(squads.Battle.GetAliveUnits(Faction.Player), ally => Assert.Equal(0, StasisOf(ally)));
    }

    /// <summary>One player unit stands on the frontline, the rest of the player's units, commander too, behind it.</summary>
    [Fact]
    public void TheEnemysChronoHoldsOnlyThePlayersFrontlineInStasisAsAPulseOpens()
    {
        FieldedSquads squads = new SquadBattle()
            .WithSquad(Faction.Enemy, UnitTrait.Chrono, 4)
            .WithSquad(Faction.Player, UnitTrait.Blight, 2)
            .Build();
        Unit forward = squads.PlayerSquad[0];
        Assert.True(squads.Battle.TryBlinkUnit(forward.Id, HexCoord.FromOffset(2, 0)));

        squads.BeginPulse();

        Assert.Equal(1, StasisOf(forward));
        Assert.Equal(0, StasisOf(squads.PlayerSquad[1]));
        Assert.Equal(0, StasisOf(squads.Battle.PlayerCommander));
        Assert.All(squads.Battle.GetAliveUnits(Faction.Enemy), enemy => Assert.Equal(0, StasisOf(enemy)));
    }

    [Fact]
    public void ThePlayersEclipseBurnsEveryEnemyAsTheTideTurnsSolar()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Player, UnitTrait.Eclipse, 4).Build();

        TurnTheTideBackToSolar(squads.Battle);

        Assert.All(squads.Battle.GetAliveUnits(Faction.Enemy), enemy => Assert.Equal(2, BurnOf(enemy)));
        Assert.All(squads.Battle.GetAliveUnits(Faction.Player), ally => Assert.Equal(0, BurnOf(ally)));
    }

    /// <summary>The player's first unit is the first to arrive after the commander, which the burn passes over.</summary>
    [Fact]
    public void TheEnemysEclipseBurnsOnlyThePlayersFirstUnitAsTheTideTurnsSolar()
    {
        FieldedSquads squads = new SquadBattle()
            .WithSquad(Faction.Enemy, UnitTrait.Eclipse, 2)
            .WithSquad(Faction.Player, UnitTrait.Blight, 2)
            .Build();

        TurnTheTideBackToSolar(squads.Battle);

        Assert.Equal(1, BurnOf(squads.PlayerSquad[0]));
        Assert.Equal(0, BurnOf(squads.PlayerSquad[1]));
        Assert.Equal(0, BurnOf(squads.Battle.PlayerCommander));
        Assert.All(squads.Battle.GetAliveUnits(Faction.Enemy), enemy => Assert.Equal(0, BurnOf(enemy)));
    }

    /// <summary>With no unit but the commander, the enemy's Eclipse burns the commander.</summary>
    [Fact]
    public void TheEnemysEclipseBurnsALoneCommander()
    {
        FieldedSquads squads = new SquadBattle().WithSquad(Faction.Enemy, UnitTrait.Eclipse, 2).Build();

        TurnTheTideBackToSolar(squads.Battle);

        Assert.Equal(1, BurnOf(squads.Battle.PlayerCommander));
    }

    [Theory]
    [InlineData(Faction.Player, 8)]
    [InlineData(Faction.Enemy, 0)]
    public void OnlyThePlayersEclipseGathersConduitAsTheTideTurns(Faction side, int conduit)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(side, UnitTrait.Eclipse, 4).Build();
        int before = squads.Battle.Conduit;

        squads.Battle.ShiftPolarity(0);

        Assert.Equal(before + conduit, squads.Battle.Conduit);
    }

    /// <summary>
    /// A side's plain unit is knocked into its own edge of the board by a unit of the other side. The Kinetic synergy
    /// of the side that caused the collision, at its second tier, raises it: the player's by half, the enemy's by 30%.
    /// </summary>
    [Theory]
    [InlineData(Faction.Enemy, Faction.Enemy, 13)]
    [InlineData(Faction.Enemy, Faction.Player, CollisionDamage)]
    [InlineData(Faction.Player, Faction.Player, 15)]
    [InlineData(Faction.Player, Faction.Enemy, CollisionDamage)]
    public void ACollisionTakesTheKineticSynergyOfTheSideThatCausedIt(Faction causedBy, Faction kineticSide, int damage)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(kineticSide, UnitTrait.Kinetic, 4).Build();
        Unit knocked = squads.Plain(causedBy.Opposing());

        KnockIntoTheEdge(squads.Battle, squads.Plain(causedBy).Id, knocked);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp - damage, knocked.CurrentHp);
    }

    /// <summary>A knockback with no source that knocks a player unit counts as the enemy's.</summary>
    [Theory]
    [InlineData(Faction.Enemy, 13)]
    [InlineData(Faction.Player, CollisionDamage)]
    public void ASourcelessKnockbackOfAPlayerUnitTakesTheEnemysKineticSynergy(Faction kineticSide, int damage)
    {
        FieldedSquads squads = new SquadBattle().WithSquad(kineticSide, UnitTrait.Kinetic, 4).Build();
        Unit commander = squads.Battle.PlayerCommander;

        KnockIntoTheEdge(squads.Battle, sourceId: null, commander);

        Assert.Equal(UnitDefinitionBuilder.DefaultMaxHp - damage, commander.CurrentHp);
    }

    private static int StasisOf(Unit unit) => unit.Statuses.GetStacks(StatusType.Stasis);

    private static int BurnOf(Unit unit) => unit.Statuses.GetStacks(StatusType.PlasmaBurn);

    /// <summary>Turns the tide from Solar to Umbral and back, so the second turn is the one to Solar.</summary>
    private static void TurnTheTideBackToSolar(BattleAggregate battle)
    {
        battle.ShiftPolarity(0);
        battle.ShiftPolarity(0);
        Assert.Equal(BattlePolarity.Solar, battle.Polarity);
    }

    /// <summary>Knocks <paramref name="knocked"/>, which stands on an edge column, away from the column inside it.</summary>
    private static void KnockIntoTheEdge(BattleAggregate battle, UnitId? sourceId, Unit knocked)
    {
        HexCoord at = battle.Grid.GetUnitPosition(knocked.Id)!.Value;
        (int col, int row) = at.ToOffset();
        HexCoord inside = HexCoord.FromOffset(col == 0 ? 1 : col - 1, row);

        battle.KnockbackUnit(sourceId, knocked.Id, inside, distance: 1, CollisionDamage, collisionStatus: null);
    }
}
