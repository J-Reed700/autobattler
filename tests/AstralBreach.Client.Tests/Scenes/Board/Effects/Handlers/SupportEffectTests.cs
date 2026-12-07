using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.Board;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Client.Scenes.Board.Effects.Handlers;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using Godot;
using AstralBreach.Client.Scenes.Board.Geometry;
using static AstralBreach.Client.Scenes.Board.Geometry.BoardGeometry;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects.Handlers;

/// <summary>The effects of shields, heals and statuses landing on a unit.</summary>
public sealed class SupportEffectTests
{
    private readonly FakeBoardUnits _units = new();
    private readonly UnitSnapshot _target = TestBattle.Unit(2, Faction.Player, new HexCoord(3, 4));

    [Fact]
    public void AShieldRipplesAndCallsOutItsAmountOverTheHead()
    {
        Vector3 floor = _units.Stand(_target);

        List<IBoardCue> cues = EffectCues.Of(new ShieldGainedEffect(), new ShieldGainedEvent(1, null, _target.Id, 6), _units);

        Assert.Equal<Type>([typeof(RingCue), typeof(ImpactBurstCue), typeof(FloatingTextCue)], EffectCues.Kinds(cues));
        Assert.Equal(ImpactBurstStyle.ShieldRipple, Assert.IsType<ImpactBurstCue>(cues[1]).Style);
        Assert.Equal(
            new FloatingTextCue(Above(floor, FakeBoardUnits.HeadHeight), "+6 SHD", AstralPalette.ShieldCyan, 13, FloatingTextCue.CalloutDuration),
            cues[2]);
    }

    [Fact]
    public void AHealCallsOutItsAmountOverTheHead()
    {
        Vector3 floor = _units.Stand(_target);

        List<IBoardCue> cues = EffectCues.Of(new HealAppliedEffect(), new HealAppliedEvent(1, null, _target.Id, 4), _units);

        Assert.Equal<IBoardCue>(
            [new FloatingTextCue(Above(floor, FakeBoardUnits.HeadHeight), "+4 HP", AstralPalette.HpGreen, 13, FloatingTextCue.CalloutDuration)],
            cues);
    }

    [Fact]
    public void ShieldsAndHealsOnAUnitWithNoStandeeShowNothing()
    {
        Assert.Empty(EffectCues.Of(new ShieldGainedEffect(), new ShieldGainedEvent(1, null, _target.Id, 6), _units));
        Assert.Empty(EffectCues.Of(new HealAppliedEffect(), new HealAppliedEvent(1, null, _target.Id, 4), _units));
    }

    [Fact]
    public void AStatusSparksInItsOwnColor()
    {
        Vector3 floor = _units.Stand(_target);

        List<IBoardCue> cues = EffectCues.Of(new StatusAppliedEffect(), Status(StatusType.PlasmaBurn, triggeredFreeze: false), _units);

        Assert.Equal<IBoardCue>([new SparkBurstCue(Above(floor, 0.68f), BoardPalette.PlasmaBurnBurst, 4, 0.75f)], cues);
    }

    [Fact]
    public void AFreezeRingsTheStandeeAndCallsItOut()
    {
        _units.Stand(_target);

        List<IBoardCue> cues = EffectCues.Of(new StatusAppliedEffect(), Status(StatusType.Stasis, triggeredFreeze: true), _units);

        Assert.Equal<Type>([typeof(SparkBurstCue), typeof(RingCue), typeof(FloatingTextCue)], EffectCues.Kinds(cues));
        Assert.Equal("FROZEN!", Assert.IsType<FloatingTextCue>(cues[2]).Text);
    }

    [Fact]
    public void AStatusOnAJustRemovedUnitOnlySparksWhereItFell()
    {
        Vector3 fell = BoardGeometry.Standard.FloorOf(_target.Position);
        _units.Remove(_target.Id, fell, isHighValue: false);

        List<IBoardCue> cues = EffectCues.Of(new StatusAppliedEffect(), Status(StatusType.Stasis, triggeredFreeze: true), _units);

        Assert.Equal<IBoardCue>([new SparkBurstCue(Above(fell, 0.68f), BoardPalette.StasisBurst, 4, 0.75f)], cues);
    }

    private StatusAppliedEvent Status(StatusType status, bool triggeredFreeze) =>
        new(1, null, _target.Id, status, StacksAdded: 1, triggeredFreeze);
}
