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

public sealed class DamageDealtEffectTests
{
    private readonly FakeBoardUnits _units = new();
    private readonly DamageDealtEffect _effect = new();
    private readonly UnitSnapshot _source = TestBattle.Unit(1, Faction.Player, new HexCoord(2, 2));
    private readonly UnitSnapshot _victim = TestBattle.Unit(2, Faction.Enemy, new HexCoord(5, 2));

    [Fact]
    public void APlainHitFlinchesTheVictimAndPopsTheAmount()
    {
        Vector3 source = _units.Stand(_source);
        Vector3 hit = Above(_units.Stand(_victim), 0.75f);

        List<IBoardCue> cues = EffectCues.Of(_effect, Damage(5), _units);

        Assert.Equal<Type>(
            [typeof(HitFlashCue), typeof(HitRecoilCue), typeof(FloatingTextCue), typeof(FlashCue), typeof(ImpactBurstCue), typeof(SparkBurstCue)],
            EffectCues.Kinds(cues));
        Assert.Equal(new HitRecoilCue(_victim.Id, source, 0.17f, false), cues[1]);
        Assert.Equal(new FloatingTextCue(Above(hit, 0.35f), "-5", AstralPalette.HpRed, 15, FloatingTextCue.CalloutDuration), cues[2]);
        Assert.Equal(ImpactBurstStyle.Starburst, Assert.IsType<ImpactBurstCue>(cues[4]).Style);
    }

    [Fact]
    public void AHitTheBatchsAttackMadeCriticalShowsCritAndKicksTheCamera()
    {
        _units.Stand(_source);
        _units.Stand(_victim);
        DamageDealtEvent damage = Damage(7);
        EffectBatch batch = EffectCues.Batch(_units, null, damage, new AttackExecutedEvent(damage.Tick, _source.Id, _victim.Id, 7, IsCritical: true));

        List<IBoardCue> cues = EffectCues.Of(_effect, damage, batch);

        Assert.Equal("CRIT! -7", cues.OfType<FloatingTextCue>().Single().Text);
        Assert.Equal<IBoardCue>([new CameraShakeCue(0.38f), new CameraPunchCue(0.42f), new HitstopCue(0.055f)], cues.TakeLast(3));
    }

    [Fact]
    public void AHitFromAnAttackThatWasNotCriticalShowsPlain()
    {
        _units.Stand(_source);
        _units.Stand(_victim);
        DamageDealtEvent damage = Damage(7);
        EffectBatch batch = EffectCues.Batch(_units, null, damage, new AttackExecutedEvent(damage.Tick, _source.Id, _victim.Id, 7, IsCritical: false));

        List<IBoardCue> cues = EffectCues.Of(_effect, damage, batch);

        Assert.Equal("-7", cues.OfType<FloatingTextCue>().Single().Text);
        Assert.DoesNotContain(cues, cue => cue is HitstopCue);
    }

    [Fact]
    public void AnAttackersCritMarksOnlyTheDamageToItsTarget()
    {
        UnitSnapshot bystander = TestBattle.Unit(3, Faction.Enemy, new HexCoord(5, 3));
        _units.Stand(_source);
        _units.Stand(_victim);
        _units.Stand(bystander);
        DamageDealtEvent splash = Damage(5) with { TargetId = bystander.Id, TargetPosition = bystander.Position };
        EffectBatch batch = EffectCues.Batch(_units, null, new AttackExecutedEvent(1, _source.Id, _victim.Id, 7, IsCritical: true), Damage(7), splash);

        List<IBoardCue> cues = EffectCues.Of(_effect, splash, batch);

        Assert.Equal("-5", cues.OfType<FloatingTextCue>().Single().Text);
    }

    [Fact]
    public void AShieldStillShattersWhenTheSnapshotAfterTheBatchNoLongerShowsTheVictim()
    {
        Vector3 hit = Above(_units.Stand(_victim), 0.75f);

        List<IBoardCue> cues = EffectCues.Of(_effect, Damage(Landed(4) with { ShieldAbsorbed = 2, HpDamage = 2 }), _units);

        Assert.Equal<IBoardCue>(
            [
                new HitFlashCue(_victim.Id, false),
                new FloatingTextCue(Above(hit, 0.35f), "-4", AstralPalette.HpRed, 15, FloatingTextCue.CalloutDuration),
                new FlashCue(hit, AstralPalette.HpRed, 1.8f, 0.18f),
                new ImpactBurstCue(hit, AstralPalette.HpRed, ImpactBurstStyle.Starburst, 1.08f, 0.21f),
                new SparkBurstCue(hit, AstralPalette.HpRed, 4, 0.9f),
                new RingCue(hit - new Vector3(0.0f, 0.65f, 0.0f), AstralPalette.ShieldCyan, 0.40f, 1.35f, 0.34f),
                new ImpactBurstCue(hit, AstralPalette.ShieldCyan, ImpactBurstStyle.ShieldRipple, 1.65f, 0.30f),
                new SparkBurstCue(hit, AstralPalette.ShieldCyan, 8, 1.15f),
                new FloatingTextCue(Above(hit, 0.72f), "SHIELD BROKEN!", AstralPalette.ShieldCyan, 15, 1.0f)
            ],
            cues);
    }

    [Fact]
    public void ABioWeaponsHitBurstsAsSpores()
    {
        _units.Stand(_source.AsDefinition("bone_drone"));
        Vector3 hit = Above(_units.Stand(_victim), 0.75f);

        List<IBoardCue> cues = EffectCues.Of(_effect, Damage(Landed(5) with { DamageType = DamageType.Flux }), _units);

        Assert.Equal(BoardPalette.BioLime, cues.OfType<FloatingTextCue>().Single().Color);
        Assert.Equal(new ImpactBurstCue(hit, BoardPalette.BioLime, ImpactBurstStyle.SporeBurst, 1.08f, 0.21f), cues.OfType<ImpactBurstCue>().Single());
    }

    [Fact]
    public void ABioWeaponWithNoStandeeBurstsPlain()
    {
        UnitSnapshot drone = _source.AsDefinition("bone_drone");
        _units.Stand(_victim);
        DamageDealtEvent hit = Damage(Landed(5) with { DamageType = DamageType.Flux });

        List<IBoardCue> cues = EffectCues.Of(_effect, hit, EffectCues.Batch(_units, TestBattle.With(drone, _victim), hit));

        Assert.Equal(AstralPalette.FluxViolet, cues.OfType<FloatingTextCue>().Single().Color);
        Assert.Equal(ImpactBurstStyle.Starburst, cues.OfType<ImpactBurstCue>().Single().Style);
    }

    [Fact]
    public void AHitTheShieldTookWhollyShowsTheAbsorbedAmount()
    {
        _units.Stand(_victim);

        List<IBoardCue> cues = EffectCues.Of(_effect, Damage(Landed(4) with { ShieldAbsorbed = 4, HpDamage = 0 }), _units);

        Assert.Equal("(-4 SHD)", cues.OfType<FloatingTextCue>().First().Text);
    }

    [Fact]
    public void AnEmptiedShieldShattersOncePerBatch()
    {
        _units.Stand(_victim);
        DamageDealtEvent first = Damage(Landed(4) with { ShieldAbsorbed = 2 });
        DamageDealtEvent second = first with { Tick = 2 };
        EffectBatch batch = EffectCues.Batch(_units, TestBattle.With(_victim), first, second);

        List<IBoardCue> cues = [.. EffectCues.Of(_effect, first, batch), .. EffectCues.Of(_effect, second, batch)];

        Assert.Single(cues, cue => cue is FloatingTextCue { Text: "SHIELD BROKEN!" });
    }

    [Fact]
    public void AShieldThatHoldsDoesNotShatter()
    {
        _units.Stand(_victim);
        UnitSnapshot shielded = _victim with { Condition = _victim.Condition with { Shield = 3 } };
        EffectBatch batch = EffectCues.Batch(_units, TestBattle.With(shielded), Damage(Landed(4) with { ShieldAbsorbed = 2 }));

        Assert.DoesNotContain(EffectCues.Of(_effect, Damage(Landed(4) with { ShieldAbsorbed = 2 }), batch), cue => cue is FloatingTextCue { Text: "SHIELD BROKEN!" });
    }

    [Fact]
    public void ABlightTickBurstsAsSporesThoughNoUnitDealtIt()
    {
        UnitSnapshot blighted = _victim with { Condition = _victim.Condition with { Statuses = new Dictionary<StatusType, int> { [StatusType.Blight] = 2 } } };
        _units.Stand(blighted);
        DamageDealtEvent tick = Damage(Landed(3) with { DamageType = DamageType.Flux }) with { SourceId = null };

        List<IBoardCue> cues = EffectCues.Of(_effect, tick, EffectCues.Batch(_units, TestBattle.With(blighted), tick));

        Assert.Equal(BoardPalette.BioLime, cues.OfType<FloatingTextCue>().Single().Color);
        Assert.Equal(ImpactBurstStyle.SporeBurst, cues.OfType<ImpactBurstCue>().Single().Style);
    }

    [Theory]
    [InlineData(17, false, new float[0], false)]
    [InlineData(18, false, new[] { 0.22f }, false)]
    [InlineData(22, false, new[] { 0.22f }, true)]
    [InlineData(5, true, new[] { 0.32f }, false)]
    public void HeavyAndAbilityHitsShakeTheCameraAndTheHeaviestPunchIt(int amount, bool isAbility, float[] shakes, bool punches)
    {
        _units.Stand(_victim);

        List<IBoardCue> cues = EffectCues.Of(_effect, Damage(Landed(amount) with { IsAbilityDamage = isAbility }), _units);

        Assert.Equal(shakes, cues.OfType<CameraShakeCue>().Select(shake => shake.Amount));
        Assert.Equal(punches, cues.OfType<CameraPunchCue>().Any());
    }

    [Fact]
    public void AnUnknownVictimIsHitWhereTheEventSaysItStood()
    {
        List<IBoardCue> cues = EffectCues.Of(_effect, Damage(5), _units);

        Assert.Equal(Above(FloorOf(_victim.Position), 0.75f), cues.OfType<FlashCue>().Single().Position);
        Assert.DoesNotContain(cues, cue => cue is HitFlashCue);
    }

    private DamageDealtEvent Damage(int amount) => Damage(Landed(amount));

    private DamageDealtEvent Damage(LandedDamage damage) => new(1, _source.Id, _victim.Id, _victim.Position, damage);

    /// <summary>A Kinetic attack's damage, all of it to HP.</summary>
    private static LandedDamage Landed(int amount) => new(amount, ShieldAbsorbed: 0, HpDamage: amount, DamageType.Kinetic, IsAbilityDamage: false);
}
