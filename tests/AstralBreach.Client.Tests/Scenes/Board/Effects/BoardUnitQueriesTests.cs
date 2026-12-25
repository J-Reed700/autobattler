using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Primitives;
using Godot;
using AstralBreach.Client.Scenes.Board.Geometry;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

public sealed class BoardUnitQueriesTests
{
    private readonly FakeBoardUnits _units = new();
    private readonly UnitSnapshot _unit = TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2));

    [Fact]
    public void AStandingUnitIsWhereItsStandeeStandsOnItsSnapshotsHex()
    {
        Vector3 between = BoardGeometry.Standard.FloorOf(new HexCoord(3, 2)).Lerp(BoardGeometry.Standard.FloorOf(new HexCoord(4, 2)), 0.6f);
        _units.StandAt(_unit, between);

        Assert.True(_units.TryLocate(_unit.Id, out UnitLocation location));
        Assert.Equal(new UnitLocation(between, _unit.Position, _unit.Footprint), location);
    }

    [Fact]
    public void AUnitJustRemovedIsWhereItFellOnTheHexBeneath()
    {
        var fell = new HexCoord(5, 1);
        _units.Remove(_unit.Id, BoardGeometry.Standard.FloorOf(fell), isHighValue: false);

        Assert.True(_units.TryLocate(_unit.Id, out UnitLocation location));
        Assert.Equal(new UnitLocation(BoardGeometry.Standard.FloorOf(fell), fell, UnitFootprint.Single), location);
    }

    [Fact]
    public void AUnitTheBoardDoesNotShowIsNowhere()
    {
        Assert.False(_units.TryLocate(_unit.Id, out _));
    }

    [Fact]
    public void AUnitTheBoardShowsIsWhereItIsWhateverTheFallback()
    {
        Vector3 at = _units.Stand(_unit);

        Assert.Equal(at, _units.LocateOr(_unit.Id, new HexCoord(6, 3)));
    }

    [Fact]
    public void AUnitTheBoardDoesNotShowIsOnTheFloorOfTheFallback()
    {
        var fallback = new HexCoord(6, 3);

        Assert.Equal(BoardGeometry.Standard.FloorOf(fallback), _units.LocateOr(_unit.Id, fallback));
    }

    [Fact]
    public void AUnitJustRemovedFromTheColossalBoardIsOnItsHexBeneath()
    {
        var units = new FakeBoardUnits(ColossalBoard.Space);
        Vector3 fell = ColossalBoard.Space.FloorOf(ColossalBoard.FarCorner);
        units.Remove(_unit.Id, fell, isHighValue: false);

        Assert.True(units.TryLocate(_unit.Id, out UnitLocation location));
        Assert.Equal(new UnitLocation(fell, ColossalBoard.FarCorner, UnitFootprint.Single), location);
    }

    [Fact]
    public void AUnitTheColossalBoardDoesNotShowIsOnItsFloorOfTheFallback()
    {
        var units = new FakeBoardUnits(ColossalBoard.Space);

        Assert.Equal(ColossalBoard.Space.FloorOf(ColossalBoard.FarCorner), units.LocateOr(_unit.Id, ColossalBoard.FarCorner));
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(false, false)]
    public void AUnitJustRemovedWasHighValueOnlyIfItsStandeeShowedOne(bool isHighValue, bool expected)
    {
        _units.Remove(_unit.Id, BoardGeometry.Standard.FloorOf(_unit.Position), isHighValue);

        Assert.Equal(expected, _units.WasHighValue(_unit.Id));
    }

    [Fact]
    public void AStandingUnitWasNotHighValue()
    {
        _units.Stand(_unit.AsClass(UnitClass.Boss));

        Assert.False(_units.WasHighValue(_unit.Id));
    }
}
