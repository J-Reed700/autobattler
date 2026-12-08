using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Effects.Handlers;
using AstralBreach.Client.Scenes.Board.Geometry;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects.Handlers;

/// <summary>
/// The effects that place their cues by hex place them on the board the battle is fought on: on the Colossal board,
/// over its own hexes, never where the standard board would put the same hex.
/// </summary>
public sealed class ColossalBoardEffectTests
{
    private const float Tolerance = 1e-4f;

    private static readonly HexCoord From = new(1, 1);
    private static readonly HexCoord Corner = ColossalBoard.FarCorner;

    private readonly FakeBoardUnits _units = new(ColossalBoard.Space);

    [Fact]
    public void TheColossalBoardPutsAHexBothBoardsHaveSomewhereElse()
    {
        Vector3 standard = BoardGeometry.Standard.FloorOf(From);
        Vector3 colossal = ColossalBoard.Space.FloorOf(From);

        Assert.False(Mathf.IsEqualApprox(standard.X, colossal.X) && Mathf.IsEqualApprox(standard.Z, colossal.Z));
    }

    [Fact]
    public void ABlinkBeamsFromTheHexItLeftToTheHexItLandsOn()
    {
        UnitSnapshot unit = TestBattle.Unit(1, Faction.Player, From);
        _units.Stand(unit);

        List<IBoardCue> cues = EffectCues.Of(new UnitBlinkedEffect(), new UnitBlinkedEvent(1, unit.Id, From, Corner), _units);

        BeamCue beam = cues.OfType<BeamCue>().Single();
        AssertOver(From, beam.From);
        AssertOver(Corner, beam.To);
        AssertOver(Corner, cues.OfType<RingCue>().Single().Center);
        Assert.Equal(new BlinkCue(unit.Id, ColossalBoard.Space.FloorOf(Corner)), cues.OfType<BlinkCue>().Single());
    }

    [Fact]
    public void ADeathBurstsOverTheHexTheUnitFellOn()
    {
        UnitSnapshot unit = TestBattle.Unit(1, Faction.Enemy, Corner);
        _units.Remove(unit.Id, ColossalBoard.Space.FloorOf(Corner), isHighValue: false);

        AssertAllOver(Corner, EffectCues.Of(new UnitDiedEffect(), new UnitDiedEvent(1, unit.Id, null, Faction.Enemy, Corner), _units));
    }

    [Fact]
    public void APromotionBurstsOverTheHexOfTheUnitPromoted()
    {
        UnitSnapshot unit = TestBattle.Unit(1, Faction.Player, Corner);
        _units.Stand(unit);

        AssertAllOver(Corner, EffectCues.Of(new UnitPromotedEffect(), new UnitPromotedEvent(1, unit.Id, 2, Corner), _units));
    }

    [Fact]
    public void ABossLandsOverTheHexItDeploysTo()
    {
        UnitSnapshot boss = TestBattle.Unit(1, Faction.Enemy, Corner).AsClass(UnitClass.Boss);
        _units.Stand(boss);

        AssertAllOver(
            Corner,
            EffectCues.Of(new UnitDeployedEffect(), new UnitDeployedEvent(1, boss.Id, boss.Profile.DefId, boss.Faction, Corner), _units));
    }

    // Every placed cue stands over the hex: its height above the floor is each effect's own look.
    private static void AssertAllOver(HexCoord hex, List<IBoardCue> cues)
    {
        Vector3[] places = [.. cues.SelectMany(PlacesOf)];
        Assert.NotEmpty(places);
        Assert.All(places, place => AssertOver(hex, place));
    }

    private static void AssertOver(HexCoord hex, Vector3 place)
    {
        Vector3 floor = ColossalBoard.Space.FloorOf(hex);
        Assert.Equal(floor.X, place.X, Tolerance);
        Assert.Equal(floor.Z, place.Z, Tolerance);
    }

    // Where a cue is placed on the board; a cue that moves the camera, holds the frame or animates a standee has no place.
    private static Vector3[] PlacesOf(IBoardCue cue) => cue switch
    {
        RingCue ring => [ring.Center],
        SparkBurstCue burst => [burst.Origin],
        FlashCue flash => [flash.Position],
        FloatingTextCue text => [text.Position],
        BeamCue beam => [beam.From, beam.To],
        BlinkCue blink => [blink.Floor],
        ShockwaveCue shockwave => [shockwave.Epicenter],
        CameraShakeCue or CameraPunchCue or HitstopCue or SpawnDropCue or PromoteBurstCue => [],
        _ => throw new InvalidOperationException($"These tests don't say where a {cue.GetType().Name} is placed."),
    };
}
