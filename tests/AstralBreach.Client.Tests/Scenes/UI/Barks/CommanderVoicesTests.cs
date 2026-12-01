using System.Collections.Immutable;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class CommanderVoicesTests
{
    private readonly JsonContentCatalog _catalog = TestContent.LoadCatalog();

    [Fact]
    public void EveryCommanderInTheGameHasAVoice() =>
        Assert.All(_catalog.Commanders.Values, commander => Assert.True(CommanderVoices.TryFind(commander.UnitDefId, out _)));

    [Fact]
    public void EveryVoiceIsACommanderInTheGame() => Assert.All(
        CommanderVoices.CommanderIds,
        id => Assert.Contains(_catalog.Commanders.Values, commander => commander.UnitDefId == new UnitDefId(id)));

    [Fact]
    public void EveryVoiceHasLinesForEveryMomentOfABattle() => Assert.All(CommanderVoices.CommanderIds, id =>
    {
        Assert.True(CommanderVoices.TryFind(new UnitDefId(id), out CommanderVoice? voice));
        Assert.All(Enum.GetValues<BarkTrigger>(), trigger =>
        {
            Assert.True(voice.Lines.TryGetValue(trigger, out ImmutableArray<string> lines));
            Assert.NotEmpty(lines);
            Assert.DoesNotContain(lines, string.IsNullOrWhiteSpace);
        });
    });

    [Fact]
    public void EveryVoiceWearsItsCommandersFactionWhenGivenNone() => Assert.All(_catalog.Commanders.Values, commander =>
    {
        Assert.True(CommanderVoices.TryFind(commander.UnitDefId, out CommanderVoice? voice));
        Assert.Equal(commander.FactionTag, voice.DefaultFaction);
    });

    [Fact]
    public void AVoiceGoesOutUnderItsCommandersTagWhateverTheCaseOfItsId()
    {
        Assert.True(CommanderVoices.TryFind(new UnitDefId("Commander_Ossuary"), out CommanderVoice? voice));
        Assert.Equal("KAELEN", voice.Speaker);
    }

    [Fact]
    public void AUnitThatIsNoCommanderHasNoVoice() => Assert.False(CommanderVoices.TryFind(new UnitDefId("commander_unknown"), out _));
}
