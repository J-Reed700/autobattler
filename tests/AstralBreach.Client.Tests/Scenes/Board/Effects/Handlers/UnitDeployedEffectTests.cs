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

public sealed class UnitDeployedEffectTests
{
    private static readonly HexCoord Hex = new(2, 3);

    private readonly FakeBoardUnits _units = new();

    [Theory]
    [InlineData(Faction.Player)]
    [InlineData(Faction.Enemy)]
    public void AUnitDropsInOnARingOfItsSidesColor(Faction faction)
    {
        UnitSnapshot unit = TestBattle.Unit(1, faction, Hex);
        _units.Stand(unit);

        List<IBoardCue> cues = Show(unit);

        Color color = faction == Faction.Player ? AstralPalette.PlayerAccent : AstralPalette.EnemyAccent;
        Assert.Equal<IBoardCue>([new SpawnDropCue(unit.Id), new RingCue(Above(BoardGeometry.Standard.FloorOf(Hex), 0.07f), color, 0.30f, 1.15f, 0.34f)], cues);
    }

    [Fact]
    public void ABossLandsWithAPunchAndAShockwave()
    {
        UnitSnapshot boss = TestBattle.Unit(1, Faction.Enemy, Hex).AsClass(UnitClass.Boss);
        _units.Stand(boss);

        List<IBoardCue> cues = Show(boss);

        Assert.Equal<Type>(
            [typeof(SpawnDropCue), typeof(RingCue), typeof(SparkBurstCue), typeof(FlashCue), typeof(CameraPunchCue), typeof(HitstopCue), typeof(ShockwaveCue)],
            EffectCues.Kinds(cues));
        Assert.Equal(new ShockwaveCue(BoardGeometry.Standard.FloorOf(Hex), boss.Id, 0.14f), cues[^1]);
        Assert.Equal(new CameraPunchCue(0.68f), cues[4]);
    }

    [Fact]
    public void AHeroLandsInGold()
    {
        UnitSnapshot hero = TestBattle.Unit(1, Faction.Player, Hex);
        hero = hero with { Profile = hero.Profile with { IsLegendaryHero = true } };
        _units.Stand(hero);

        List<IBoardCue> cues = Show(hero);

        Assert.Equal<Type>(
            [typeof(SpawnDropCue), typeof(RingCue), typeof(SparkBurstCue), typeof(FlashCue), typeof(CameraPunchCue), typeof(HitstopCue)],
            EffectCues.Kinds(cues));
        Assert.Equal(AstralPalette.Gold, Assert.IsType<RingCue>(cues[1]).Color);
    }

    [Fact]
    public void AUnitWithNoStandeeShowsNothing()
    {
        Assert.Empty(Show(TestBattle.Unit(1, Faction.Player, Hex)));
    }

    [Fact]
    public void AnEquippedPlayerCommanderDeploysInItsCosmeticAccentColors()
    {
        UnitSnapshot commander = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Commander);
        _units.Stand(commander);
        var accent = new CommanderVfxAccent(new Color(0.95f, 0.35f, 0.15f), new Color(1.0f, 0.85f, 0.20f));

        List<IBoardCue> cues = EffectCues.Of(
            new UnitDeployedEffect(),
            new UnitDeployedEvent(1, commander.Id, commander.Profile.DefId, commander.Faction, commander.Position),
            EffectCues.Batch(_units, TestBattle.With(commander), accent));

        Assert.Equal<Type>([typeof(SpawnDropCue), typeof(RingCue), typeof(SparkBurstCue), typeof(FlashCue)], EffectCues.Kinds(cues));
        Assert.Equal(accent.Primary, Assert.IsType<RingCue>(cues[1]).Color);
        Assert.Equal(accent.Secondary, Assert.IsType<SparkBurstCue>(cues[2]).Color);
        Assert.Equal(accent.Primary, Assert.IsType<FlashCue>(cues[3]).Color);
    }

    private List<IBoardCue> Show(UnitSnapshot unit) =>
        EffectCues.Of(new UnitDeployedEffect(), new UnitDeployedEvent(1, unit.Id, unit.Profile.DefId, unit.Faction, unit.Position), _units);
}
