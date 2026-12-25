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

public sealed class AttackExecutedEffectTests
{
    private readonly FakeBoardUnits _units = new();
    private readonly UnitSnapshot _attacker = TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2));
    private readonly UnitSnapshot _adjacent = TestBattle.Unit(2, Faction.Enemy, new HexCoord(3, 2));
    private readonly UnitSnapshot _distant = TestBattle.Unit(3, Faction.Enemy, new HexCoord(6, 2));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AnAdjacentTargetIsSlashedInTheWeaponsColorOrGoldOnACrit(bool isCritical)
    {
        Vector3 from = _units.Stand(_attacker);
        Vector3 to = _units.Stand(_adjacent);

        List<IBoardCue> cues = Show(_adjacent, isCritical);

        Color color = isCritical ? AstralPalette.Gold : AstralPalette.PlayerAccent;
        Assert.Equal<IBoardCue>([new MeleeAttackCue(_attacker.Id, to, isCritical), new SlashArcCue(from, to, color, isCritical)], cues);
    }

    [Fact]
    public void ADistantTargetIsShotWithTheShootersBeam()
    {
        Vector3 from = _units.Stand(_attacker);
        Vector3 to = _units.Stand(_distant);

        List<IBoardCue> cues = Show(_distant, isCritical: false);

        Assert.Equal<Type>([typeof(RangedRecoilCue), typeof(ImpactBurstCue), typeof(BeamCue)], EffectCues.Kinds(cues));
        Assert.Equal(new RangedRecoilCue(_attacker.Id, to), cues[0]);
        Assert.Equal(new BeamCue(Above(from, 0.78f), Above(to, 0.75f), AstralPalette.PlayerAccent, 0.28f, 0.16f), cues[2]);
    }

    [Fact]
    public void ACriticalShotIsAWiderGoldBeam()
    {
        _units.Stand(_attacker);
        _units.Stand(_distant);

        BeamCue beam = Assert.IsType<BeamCue>(Show(_distant, isCritical: true)[^1]);

        Assert.Equal((AstralPalette.Gold, 0.44f, 0.22f), (beam.Color, beam.Width, beam.Duration));
    }

    [Fact]
    public void ABoltWeaponFiresABolt()
    {
        _units.Stand(_attacker.AsDefinition("commander_varek").WithWeaponVfx(WeaponVfxKind.Kinetic));
        _units.Stand(_distant);

        BoltCue bolt = Assert.IsType<BoltCue>(Show(_distant, isCritical: false)[^1]);

        Assert.Equal((AstralPalette.KineticCrimson, BoltCue.DefaultLength, BoltCue.DefaultWidth), (bolt.Color, bolt.Length, bolt.Width));
    }

    [Fact]
    public void AJustRemovedTargetIsStillShotWhereItFell()
    {
        _units.Stand(_attacker);
        Vector3 fell = BoardGeometry.Standard.FloorOf(_distant.Position);
        _units.Remove(_distant.Id, fell, isHighValue: false);

        Assert.Equal(new RangedRecoilCue(_attacker.Id, fell), Show(_distant, isCritical: false)[0]);
    }

    [Fact]
    public void NothingShowsWithoutTheAttackersStandeeOrAFoundTarget()
    {
        _units.Stand(_distant);
        Assert.Empty(Show(_distant, isCritical: false));

        _units.Stand(_attacker);
        Assert.Empty(Show(_adjacent, isCritical: false));
    }

    [Fact]
    public void AnEquippedPlayerCommanderAttacksInItsCosmeticColors()
    {
        UnitSnapshot commander = _attacker.AsClass(UnitClass.Commander);
        _units.Stand(commander);
        _units.Stand(_adjacent);
        _units.Stand(_distant);
        var accent = new CommanderVfxAccent(new Color(0.20f, 0.95f, 0.60f), new Color(0.95f, 0.80f, 0.25f));
        EffectBatch batch = EffectCues.Batch(_units, TestBattle.With(commander), accent);

        SlashArcCue slash = Assert.IsType<SlashArcCue>(
            EffectCues.Of(new AttackExecutedEffect(), new AttackExecutedEvent(1, commander.Id, _adjacent.Id, 5, false), batch)[^1]);
        List<IBoardCue> ranged = EffectCues.Of(new AttackExecutedEffect(), new AttackExecutedEvent(1, commander.Id, _distant.Id, 5, false), batch);

        Assert.Equal(accent.Primary, slash.Color);
        Assert.Equal(accent.Secondary, Assert.IsType<ImpactBurstCue>(ranged[1]).Color);
        Assert.Equal(accent.Primary, Assert.IsType<BeamCue>(ranged[2]).Color);
    }

    private List<IBoardCue> Show(UnitSnapshot target, bool isCritical) =>
        EffectCues.Of(new AttackExecutedEffect(), new AttackExecutedEvent(1, _attacker.Id, target.Id, 5, isCritical), _units);
}
