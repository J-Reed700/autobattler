using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.Board.Effects;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Tests.Scenes.Board.Effects;

public sealed class EffectBatchTests
{
    private static readonly CommanderVfxAccent Accent = new(new Color(0.2f, 0.4f, 0.6f), new Color(0.8f, 0.6f, 0.4f));
    private static readonly HexCoord Hex = new(0, 0);
    private readonly FakeBoardUnits _units = new();

    [Fact]
    public void OnlyTheUnitTheSnapshotNamesAsCommanderIsGivenTheAccent()
    {
        UnitSnapshot commander = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Commander);
        UnitSnapshot champion = TestBattle.Unit(2, Faction.Player, new HexCoord(1, 0));
        EffectBatch batch = EffectCues.Batch(_units, TestBattle.With(commander, champion), Accent);

        Assert.Equal(Accent, batch.CommanderAccentFor(commander.Id));
        Assert.Null(batch.CommanderAccentFor(champion.Id));
    }

    [Fact]
    public void ACommanderOnTheBoardWithoutASnapshotIsNotKnownAsCommander()
    {
        UnitSnapshot commander = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Commander);
        _units.Stand(commander);

        Assert.Null(EffectCues.Batch(_units, snapshot: null, Accent).CommanderAccentFor(commander.Id));
    }

    [Fact]
    public void NoAccentWornGivesNoAccentToTheCommander()
    {
        UnitSnapshot commander = TestBattle.Unit(1, Faction.Player, Hex).AsClass(UnitClass.Commander);

        Assert.Null(EffectCues.Batch(_units, TestBattle.With(commander)).CommanderAccentFor(commander.Id));
    }
}
