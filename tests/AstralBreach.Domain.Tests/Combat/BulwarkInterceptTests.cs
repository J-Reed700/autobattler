using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Tests.Combat;

/// <summary>
/// An unengaged Bulwark guarding its Commander steps to cut off the threat nearest the Commander (the lower ID of two as
/// near), at the free hex beside the Commander nearest that threat, then nearest the Bulwark itself. Hexes are axial: the
/// Commander stands at (2,2) and the Bulwark two hexes away, so each free hex it could guard from is one step off.
/// </summary>
public sealed class BulwarkInterceptTests
{
    private static readonly HexCoord CommanderHex = new(2, 2);

    private static PolicyUnitBuilder NewUnit(int id, Faction faction) => new(id, faction);

    /// <summary>
    /// The Bulwark's move with its Commander at <see cref="CommanderHex"/>, allies on <paramref name="blocked"/> and the
    /// enemies listed in this order; the first enemy is its target.
    /// </summary>
    private static MovementDecision Decide(HexCoord bulwarkHex, HexCoord[] blocked, params (int Id, HexCoord Hex)[] enemies)
    {
        var scenario = new MovementScenario();
        PositionedUnit bulwark = scenario.Place(NewUnit(1, Faction.Player).Moving(MovementArchetype.Bulwark).Build(), bulwarkHex);
        var allies = new List<PositionedUnit> { scenario.Place(NewUnit(2, Faction.Player).OfClass(UnitClass.Commander).Build(), CommanderHex) };
        for (int i = 0; i < blocked.Length; i++)
        {
            allies.Add(scenario.Place(NewUnit(10 + i, Faction.Player).Build(), blocked[i]));
        }

        PositionedUnit[] foes = [.. enemies.Select(e => scenario.Place(NewUnit(e.Id, Faction.Enemy).Build(), e.Hex))];
        return scenario.DecideAmong(bulwark, foes[0], foes, allies);
    }

    // The Commander's neighbours (3,1) and (2,1) are the only free ones beside the Bulwark at (3,0). The threat one hex
    // from the Commander at (2,3) is as far from both, and so is the Bulwark, so the lower hex, (2,1), is the one; the
    // threat two hexes away at (4,2) would be cut off at (3,1).
    [Fact]
    public void TheBulwarkCutsOffTheThreatNearestItsCommander()
    {
        HexCoord[] blocked = [new(3, 2), new(1, 2), new(1, 3)];

        MovementDecision move = Decide(new HexCoord(3, 0), blocked, (5, new HexCoord(4, 2)), (6, new HexCoord(2, 3)));

        Assert.Equal(MovementDecision.StepTo(new HexCoord(2, 1)), move);
    }

    // Both threats stand two hexes from the Commander: (4,2) would be cut off at (3,1) and (0,2) at (2,1).
    [Fact]
    public void OfTwoThreatsAsNearItsCommanderTheBulwarkCutsOffTheLowerId()
    {
        HexCoord[] blocked = [new(3, 2), new(1, 2), new(1, 3)];

        MovementDecision move = Decide(new HexCoord(3, 0), blocked, (5, new HexCoord(4, 2)), (3, new HexCoord(0, 2)));

        Assert.Equal(MovementDecision.StepTo(new HexCoord(2, 1)), move);
    }

    // With (2,3) taken, (3,2) and (1,3) are the free hexes nearest the threat at (2,4), two hexes each. (3,2) is the
    // lower hex, but (1,3) is beside the Bulwark at (0,3), so the Bulwark steps there.
    [Fact]
    public void OfTwoHexesAsNearTheThreatTheBulwarkTakesTheOneNearerItself()
    {
        MovementDecision move = Decide(new HexCoord(0, 3), [new(2, 3)], (5, new HexCoord(2, 4)));

        Assert.Equal(MovementDecision.StepTo(new HexCoord(1, 3)), move);
    }
}
