using AstralBreach.Application.Snapshots;
using AstralBreach.Audio.Cues;
using AstralBreach.Client.Scenes.UI.Battle.Juice;
using AstralBreach.Client.Tests.Scenes.Board;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Battle.Juice.Handlers;

public sealed class DamageDealtJuiceTests
{
    private static readonly UnitId Source = new(1);
    private static readonly UnitId Target = new(2);
    private static readonly HexCoord TargetHex = new(3, 3);

    private readonly Juices _juices = new();

    [Fact]
    public void UnshieldedDamageSoundsAsDamage()
    {
        Assert.Equal<SfxCueId>([SfxCueId.Damage], Hit(TargetShielded(0), amount: 8, absorbed: 0).Sounds);
    }

    [Fact]
    public void DamageAShieldOutlastsSoundsAsDamage()
    {
        Assert.Equal<SfxCueId>([SfxCueId.Damage], Hit(TargetShielded(5), amount: 8, absorbed: 3).Sounds);
    }

    [Fact]
    public void DamageThatEmptiesAShieldBreaksIt()
    {
        Assert.Equal<SfxCueId>([SfxCueId.ShieldBreak], Hit(TargetShielded(0), amount: 8, absorbed: 3, brokeShield: true).Sounds);
    }

    [Fact]
    public void AShieldedUnitThatLeftTheFieldHadItsShieldBroken()
    {
        Assert.Equal<SfxCueId>([SfxCueId.ShieldBreak], Hit(TestBattle.With(), amount: 8, absorbed: 3, brokeShield: true).Sounds);
    }

    [Theory]
    [InlineData(24, Faction.Player, true)]
    [InlineData(23, Faction.Player, false)]
    [InlineData(40, Faction.Enemy, false)]
    public void AHeavyHitByThePlayersSideIsABigHit(int amount, Faction sourceSide, bool bigHit)
    {
        BattleSnapshot battle = TestBattle.With(TestBattle.Unit(Source.Value, sourceSide, new HexCoord(1, 1)));

        Assert.Equal(bigHit ? BarkTrigger.BigHit : (BarkTrigger?)null, Hit(battle, amount, absorbed: 0).Bark);
    }

    [Fact]
    public void AHeavyHitFromNoUnitIsNoBigHit()
    {
        var damage = new DamageDealtEvent(5, SourceId: null, Target, TargetHex, new LandedDamage(30, 0, 30, DamageType.True, DamageOrigin.Ability, false, false));

        Assert.Null(_juices.Plan(TestBattle.With(), damage).Bark);
    }

    [Theory]
    [InlineData(6, true)]
    [InlineData(0, false)]
    public void KnockbackCollisionPlaysItsCueOnlyWhenDamageIsPositive(int amount, bool playsCue)
    {
        var damage = new DamageDealtEvent(5, Source, Target, TargetHex, new LandedDamage(amount, 0, amount, DamageType.Kinetic, DamageOrigin.Collision, false, false));

        SfxCueId[] sounds = [.. _juices.Plan(TestBattle.With(), damage).Sounds];

        Assert.Equal(playsCue, sounds.Contains(SfxCueId.KnockbackCollision));
    }

    private JuicePlan Hit(BattleSnapshot battle, int amount, int absorbed, bool brokeShield = false) => _juices.Plan(
        battle,
        new DamageDealtEvent(5, Source, Target, TargetHex, new LandedDamage(amount, absorbed, amount - absorbed, DamageType.Kinetic, DamageOrigin.Attack, false, brokeShield)));

    private static BattleSnapshot TargetShielded(int shield)
    {
        UnitSnapshot target = TestBattle.Unit(Target.Value, Faction.Enemy, TargetHex);
        return TestBattle.With(target with { Condition = target.Condition with { Shield = shield } });
    }
}
