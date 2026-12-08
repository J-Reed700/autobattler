using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Effects.Handlers;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using AstralBreach.Client.Scenes.Board.Geometry;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects.Handlers;

/// <summary>The effects of units blinking, promoting and dying, and of the battle's polarity shifting.</summary>
public sealed class BoardChangeEffectTests
{
    private static readonly HexCoord From = new(1, 1);
    private static readonly HexCoord To = new(4, 2);

    private readonly FakeBoardUnits _units = new();
    private readonly UnitSnapshot _unit = TestBattle.Unit(1, Faction.Player, From);

    [Fact]
    public void ABlinkBeamsAcrossAndMovesTheStandeeToItsNewFloor()
    {
        _units.Stand(_unit);

        List<IBoardCue> cues = EffectCues.Of(new UnitBlinkedEffect(), new UnitBlinkedEvent(1, _unit.Id, From, To), _units);

        Assert.Equal<Type>([typeof(BeamCue), typeof(RingCue), typeof(BlinkCue)], EffectCues.Kinds(cues));
        Assert.Equal(new BlinkCue(_unit.Id, BoardGeometry.Standard.FloorOf(To)), cues[2]);
    }

    [Fact]
    public void ABlinkWithNoStandeeStillBeams()
    {
        List<IBoardCue> cues = EffectCues.Of(new UnitBlinkedEffect(), new UnitBlinkedEvent(1, _unit.Id, From, To), _units);

        Assert.Equal<Type>([typeof(BeamCue), typeof(RingCue)], EffectCues.Kinds(cues));
    }

    [Theory]
    [InlineData(2, 0.32f, 0.040f)]
    [InlineData(3, 0.52f, 0.062f)]
    public void APromotionBurstsInGoldAndTheTopTierHitsHarder(int newTier, float punch, float hitstop)
    {
        _units.Stand(_unit);

        List<IBoardCue> cues = EffectCues.Of(new UnitPromotedEffect(), new UnitPromotedEvent(1, _unit.Id, newTier, From), _units);

        Assert.Equal($"PROMOTED ★{newTier}!", cues.OfType<FloatingTextCue>().Single().Text);
        Assert.Contains(new PromoteBurstCue(_unit.Id), cues);
        Assert.Equal<IBoardCue>([new CameraPunchCue(punch), new HitstopCue(hitstop)], cues.TakeLast(2));
    }

    [Theory]
    [InlineData(Faction.Player, false, 0.26f, 0.032f)]
    [InlineData(Faction.Enemy, true, 0.52f, 0.075f)]
    public void ADeathBurstsWhereTheUnitFellAndALargeOrHeroDeathHitsHarder(Faction faction, bool isHighValue, float punch, float hitstop)
    {
        _units.Remove(_unit.Id, BoardGeometry.Standard.FloorOf(From), isHighValue);

        List<IBoardCue> cues = EffectCues.Of(new UnitDiedEffect(), new UnitDiedEvent(1, _unit.Id, null, faction, From), _units);

        Color color = faction == Faction.Player ? AstralPalette.HpRed : AstralPalette.FluxViolet;
        Assert.Equal(new RingCue(Above(BoardGeometry.Standard.FloorOf(From), 0.08f), color, 0.35f, 1.45f, 0.45f), cues[0]);
        Assert.Equal<IBoardCue>([new CameraShakeCue(0.42f), new CameraPunchCue(punch), new HitstopCue(hitstop)], cues.TakeLast(3));
    }

    [Fact]
    public void AnEquippedPlayerCommanderDeathUsesCosmeticAccent()
    {
        UnitSnapshot commander = _unit.AsClass(UnitClass.Commander);
        _units.Remove(commander.Id, BoardGeometry.Standard.FloorOf(From), isHighValue: true);
        var accent = new CommanderVfxAccent(new Color(0.95f, 0.65f, 0.15f), new Color(0.35f, 0.90f, 1.0f));

        List<IBoardCue> cues = EffectCues.Of(
            new UnitDiedEffect(),
            new UnitDiedEvent(1, commander.Id, null, Faction.Player, From),
            EffectCues.Batch(_units, TestBattle.With(commander), accent));

        Assert.Equal(accent.Primary, Assert.IsType<RingCue>(cues[0]).Color);
        Assert.Equal(accent.Secondary, Assert.IsType<SparkBurstCue>(cues[1]).Color);
    }

    [Theory]
    [InlineData(BattlePolarity.Solar)]
    [InlineData(BattlePolarity.Umbral)]
    public void APolarityShiftRelightsTheBoardAndRingsItsCentre(BattlePolarity polarity)
    {
        List<IBoardCue> cues = EffectCues.Of(new PolarityShiftedEffect(), new PolarityShiftedEvent(1, polarity, Conduit: 2), _units);

        Color color = polarity == BattlePolarity.Solar ? AstralPalette.SolarAmber : AstralPalette.UmbralViolet;
        Assert.Equal<Type>([typeof(PolarityCue), typeof(RingCue), typeof(FlashCue), typeof(CameraPunchCue)], EffectCues.Kinds(cues));
        Assert.Equal(new PolarityCue(polarity), cues[0]);
        Assert.Equal(new RingCue(new Vector3(0.0f, HexTopY + 0.12f, 0.0f), color, 0.85f, 3.20f, 0.62f), cues[1]);
    }
}
