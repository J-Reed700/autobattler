using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Effects.Handlers;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects.Handlers;

public sealed class AbilityCastEffectTests
{
    private readonly FakeBoardUnits _units = new();
    private readonly UnitSnapshot _caster = TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2));
    private readonly UnitSnapshot _adjacent = TestBattle.Unit(2, Faction.Enemy, new HexCoord(3, 2));
    private readonly UnitSnapshot _distant = TestBattle.Unit(3, Faction.Enemy, new HexCoord(6, 2));

    [Fact]
    public void TheCasterRisesInAManaRingAndAFluxFlash()
    {
        Vector3 floor = _units.Stand(_caster);

        List<IBoardCue> cues = Show(target: null);

        Assert.Equal<Type>([typeof(AbilityCastCue), typeof(RingCue), typeof(FlashCue), typeof(ImpactBurstCue)], EffectCues.Kinds(cues));
        Assert.Equal(new RingCue(Above(floor, 0.10f), AstralPalette.ManaBlue, 0.50f, 1.55f, 0.42f), cues[1]);
        Assert.Equal(AstralPalette.FluxViolet, Assert.IsType<FlashCue>(cues[2]).Color);
    }

    [Fact]
    public void TheCasterTurnsToFaceTheUnitItCastsAt()
    {
        _units.Stand(_caster);
        Vector3 target = _units.Stand(_distant);

        Assert.Equal(new AbilityCastCue(_caster.Id, target), Show(_distant)[0]);
    }

    [Fact]
    public void ACastAtNoUnitOnTheBoardTurnsTheCasterNowhereAndReleasesNothing()
    {
        _units.Stand(_caster);

        List<IBoardCue> untargeted = Show(target: null);
        List<IBoardCue> atAUnitNotOnTheBoard = Show(_distant);

        Assert.Equal(new AbilityCastCue(_caster.Id, null), untargeted[0]);
        Assert.Equal(untargeted, atAUnitNotOnTheBoard);
    }

    [Fact]
    public void ABossCastsInItsOwnColorAndShakesTheCamera()
    {
        _units.Stand(_caster.AsClass(UnitClass.Boss));

        List<IBoardCue> cues = Show(target: null);

        Assert.Equal(AstralPalette.BossAccent, Assert.IsType<FlashCue>(cues[2]).Color);
        Assert.Equal<IBoardCue>([new CameraShakeCue(0.65f), new HitstopCue(0.065f)], cues.TakeLast(2));
    }

    [Fact]
    public void AnAdjacentTargetIsCleaved()
    {
        Vector3 from = _units.Stand(_caster);
        Vector3 to = _units.Stand(_adjacent);

        SlashArcCue cleave = Assert.IsType<SlashArcCue>(Show(_adjacent)[^1]);

        Assert.Equal((from, to, true), (cleave.AttackerPosition, cleave.TargetPosition, cleave.IsCritical));
    }

    [Fact]
    public void ADistantTargetIsHitByABeamThatBurstsOnIt()
    {
        Vector3 from = _units.Stand(_caster);
        Vector3 to = _units.Stand(_distant);

        List<IBoardCue> cues = Show(_distant);

        Assert.Equal(new BeamCue(Above(from, 0.85f), Above(to, 0.78f), AstralPalette.FluxViolet, 0.48f, 0.24f), cues[^2]);
        Assert.Equal(Above(to, 0.78f), Assert.IsType<ImpactBurstCue>(cues[^1]).Position);
    }

    [Fact]
    public void ABioCasterFiresABoltInItsWeaponsColor()
    {
        _units.Stand(_caster.AsDefinition("bone_drone"));
        _units.Stand(_distant);

        BoltCue bolt = Assert.IsType<BoltCue>(Show(_distant)[^2]);

        Assert.Equal((BoardPalette.BioLime, 1.65f), (bolt.Color, bolt.Length));
    }

    [Fact]
    public void ACasterWithNoStandeeShowsNothing()
    {
        Assert.Empty(Show(_distant));
    }

    [Fact]
    public void AnEquippedPlayerCommanderCastsInItsCosmeticColors()
    {
        UnitSnapshot commander = _caster.AsClass(UnitClass.Commander);
        _units.Stand(commander);
        _units.Stand(_distant);
        var accent = new CommanderVfxAccent(new Color(0.92f, 0.30f, 0.55f), new Color(0.30f, 0.90f, 1.0f));

        List<IBoardCue> cues = EffectCues.Of(
            new AbilityCastEffect(),
            new AbilityCastEvent(1, commander.Id, new AbilityDefId("ability_test"), _distant.Id),
            EffectCues.Batch(_units, TestBattle.With(commander), accent));

        Assert.Equal(accent.Secondary, Assert.IsType<RingCue>(cues[1]).Color);
        Assert.Equal(accent.Primary, Assert.IsType<FlashCue>(cues[2]).Color);
        Assert.Equal(accent.Primary, Assert.IsType<BeamCue>(cues[^2]).Color);
        Assert.Equal(accent.Secondary, Assert.IsType<ImpactBurstCue>(cues[^1]).Color);
    }

    private List<IBoardCue> Show(UnitSnapshot? target) =>
        EffectCues.Of(new AbilityCastEffect(), new AbilityCastEvent(1, _caster.Id, new AbilityDefId("ability_test"), target?.Id), _units);
}
