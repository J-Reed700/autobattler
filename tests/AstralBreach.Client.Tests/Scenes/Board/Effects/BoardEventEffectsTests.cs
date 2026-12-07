using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

public sealed class BoardEventEffectsTests
{
    private readonly FakeBoardUnits _units = new();
    private readonly RecordingCueStage _stage = new();
    private readonly UnitSnapshot _attacker = TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2));
    private readonly UnitSnapshot _target = TestBattle.Unit(2, Faction.Enemy, new HexCoord(5, 2));

    [Fact]
    public void EachEventTheBoardShowsHasExactlyOneEffect()
    {
        // In no set order, but an event with a second effect still shows twice.
        string[] shown = [.. BoardEventEffects.All().Select(effect => effect.EventType.Name).Order(StringComparer.Ordinal)];

        Assert.Equal<string>(
            [
                nameof(AbilityCastEvent), nameof(AttackExecutedEvent), nameof(BossPhaseShiftedEvent), nameof(DamageDealtEvent),
                nameof(HealAppliedEvent), nameof(PolarityShiftedEvent), nameof(ShieldGainedEvent), nameof(StatusAppliedEvent),
                nameof(UnitBlinkedEvent), nameof(UnitDeployedEvent), nameof(UnitDiedEvent), nameof(UnitPromotedEvent)
            ],
            shown);
    }

    [Fact]
    public void EachEventPlaysTheCuesOfItsOwnEffectAndOthersShowNothing()
    {
        _units.Stand(_target);

        Play(new PulseStartedEvent(1, PulseNumber: 2), new HealAppliedEvent(1, null, _target.Id, 4), new ShieldGainedEvent(1, null, _target.Id, 6));

        Assert.Equal<Type>(
            [typeof(FloatingTextCue), typeof(RingCue), typeof(ImpactBurstCue), typeof(FloatingTextCue)],
            EffectCues.Kinds(_stage.Played));
        Assert.Equal<string>(["+4 HP", "+6 SHD"], _stage.Played.OfType<FloatingTextCue>().Select(text => text.Text));
    }

    [Fact]
    public void CuesThatAreNotVfxOrStandeeAnimationReachTheBattleScreen()
    {
        Play(new UnitPromotedEvent(1, _attacker.Id, NewTier: 3, _attacker.Position));

        Assert.Equal<float>([0.062f], _stage.Hitstops);
    }

    [Fact]
    public void ACriticalHitsDamageShowsAsCritical()
    {
        _units.Stand(_attacker);
        _units.Stand(_target);
        var damage = new DamageDealtEvent(1, _attacker.Id, _target.Id, _target.Position, new LandedDamage(7, ShieldAbsorbed: 0, HpDamage: 7, DamageType.Kinetic, DamageOrigin.Attack, IsCritical: true, BrokeShield: false));

        Play(damage);

        Assert.Contains(_stage.Played, cue => cue is FloatingTextCue { Text: "CRIT! -7" });
    }

    [Fact]
    public void EffectsSeeUnitsAsTheSnapshotAfterTheBatchShowsThem()
    {
        _units.Stand(_target);
        UnitSnapshot shielded = _target with { Condition = _target.Condition with { Shield = 3 } };
        var damage = new DamageDealtEvent(1, _attacker.Id, _target.Id, _target.Position, new LandedDamage(4, ShieldAbsorbed: 2, HpDamage: 2, DamageType.Kinetic, DamageOrigin.Attack, false, false));

        new BoardEventEffects(_stage.Stage).Play([damage], _units, TestBattle.With(shielded), commanderAccent: null);

        Assert.DoesNotContain(_stage.Played, cue => cue is FloatingTextCue { Text: "SHIELD BROKEN!" });
    }

    private void Play(params IDomainEvent[] events) =>
        new BoardEventEffects(_stage.Stage).Play(events, _units, snapshot: null, commanderAccent: null);
}
