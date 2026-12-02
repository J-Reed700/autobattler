using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Client.Scenes.Board.Effects.Cues;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

public sealed class BossArrivalEffectTests
{
    private readonly FakeBoardUnits _units = new();

    [Fact]
    public void WithNoBossOnTheBoardTheCameraOnlyPunchesAndTheActionFreezes()
    {
        _units.Stand(TestBattle.Unit(1, Faction.Enemy, new HexCoord(4, 1)));

        Assert.Equal<IBoardCue>([new CameraPunchCue(0.68f), new HitstopCue(0.060f)], Show());
    }

    [Fact]
    public void OnlyTheBossWithTheLowestIdErupts()
    {
        UnitSnapshot lowest = TestBattle.Unit(1, Faction.Enemy, new HexCoord(4, 1)).AsClass(UnitClass.Boss);
        _units.Stand(TestBattle.Unit(2, Faction.Enemy, new HexCoord(5, 1)).AsClass(UnitClass.Boss));
        _units.Stand(lowest);

        List<IBoardCue> cues = Show();

        Assert.Equal<Type>(
            [typeof(CameraPunchCue), typeof(HitstopCue), typeof(RingCue), typeof(FlashCue), typeof(SparkBurstCue), typeof(ShockwaveCue)],
            EffectCues.Kinds(cues));
        Assert.Equal(lowest.Id, Assert.IsType<ShockwaveCue>(cues[^1]).Excluded);
    }

    private List<IBoardCue> Show()
    {
        var cues = new List<IBoardCue>();
        BossArrivalEffect.Show(_units, cues);
        return cues;
    }
}
