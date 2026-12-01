using System.Collections.Immutable;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Domain.Primitives;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BarkLineTurnsTests
{
    private const int Seed = 7;

    private static readonly ImmutableArray<string> Lines = ["first", "second", "third"];
    private static readonly UnitDefId Vaelis = new("commander_vaelis");

    private readonly BarkLineTurns _turns = new();

    [Fact]
    public void TheFirstLineIsTheRandomPickThenEachTakesItsTurnWrappingRound()
    {
        string key = BarkLineTurns.CommanderKey(Vaelis, BarkTrigger.BattleStart);
        int start = new Random(Seed).Next(Lines.Length);

        _turns.Draw(key, Lines, new Random(Seed));
        List<string> drawn = [_turns.Drawn(key, Lines)];
        for (int draw = 1; draw < 4; draw++)
        {
            _turns.Draw(key, Lines, new UnusedRandom());
            drawn.Add(_turns.Drawn(key, Lines));
        }

        Assert.Equal(Enumerable.Range(start, 4).Select(turn => Lines[turn % Lines.Length]), drawn);
    }

    [Fact]
    public void ASpeakerWithOneLineSaysItEveryTime()
    {
        string key = BarkLineTurns.BossKey(new UnitDefId("obsidian_warden"));
        ImmutableArray<string> only = ["only"];

        _turns.Draw(key, only, new UnusedRandom());
        _turns.Draw(key, only, new UnusedRandom());

        Assert.Equal("only", _turns.Drawn(key, only));
    }

    [Fact]
    public void EachMomentTakesItsOwnTurns()
    {
        string battleStart = BarkLineTurns.CommanderKey(Vaelis, BarkTrigger.BattleStart);
        string victory = BarkLineTurns.CommanderKey(Vaelis, BarkTrigger.Victory);
        _turns.Draw(battleStart, Lines, new Random(Seed));

        _turns.Draw(victory, Lines, new Random(Seed));

        Assert.Equal(_turns.Drawn(battleStart, Lines), _turns.Drawn(victory, Lines));
    }

    [Fact]
    public void ACommandersTurnsAreTheSameWhateverTheCaseOfItsId()
    {
        string lower = BarkLineTurns.CommanderKey(Vaelis, BarkTrigger.BigHit);
        string upper = BarkLineTurns.CommanderKey(new UnitDefId("COMMANDER_VAELIS"), BarkTrigger.BigHit);
        _turns.Draw(lower, Lines, new Random(Seed));
        int first = Lines.IndexOf(_turns.Drawn(lower, Lines));

        _turns.Draw(upper, Lines, new UnusedRandom());

        Assert.Equal(Lines[(first + 1) % Lines.Length], _turns.Drawn(upper, Lines));
    }

    [Fact]
    public void ABossesTurnsAreApartFromACommandersOfTheSameId() => Assert.NotEqual(
        BarkLineTurns.BossKey(Vaelis),
        BarkLineTurns.CommanderKey(Vaelis, BarkTrigger.BattleStart));

    [Fact]
    public void DrawingFromNoLinesFails()
    {
        Assert.Throws<ArgumentException>(() => _turns.Draw("empty", [], new Random(Seed)));
        Assert.Throws<ArgumentException>(() => _turns.Draw("default", default, new Random(Seed)));
    }

    [Fact]
    public void AskingForTheLineBeforeAnyDrawFails() => Assert.Throws<InvalidOperationException>(() => _turns.Drawn("unseen", Lines));
}
