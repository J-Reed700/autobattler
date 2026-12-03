using System.Collections.Frozen;
using System.Collections.Immutable;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;
using BarkTrigger = AstralBreach.Client.Scenes.UI.CommanderBarkOverlay.BarkTrigger;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class CommanderVoicesTests
{
    private readonly JsonContentCatalog _catalog = ShippedContent.Catalog;

    [Fact]
    public void EveryCommanderInTheGameHasAVoice() =>
        Assert.All(_catalog.Commanders.Values, commander => Assert.NotNull(CommanderVoices.Of(commander.UnitDefId)));

    [Fact]
    public void EveryVoiceIsACommanderInTheGame() => Assert.All(
        CommanderVoices.CommanderIds,
        id => Assert.Contains(_catalog.Commanders.Values, commander => commander.UnitDefId == new UnitDefId(id)));

    [Fact]
    public void EveryVoiceHasLinesForEveryMomentOfABattle() => Assert.All(CommanderVoices.CommanderIds, id =>
    {
        CommanderVoice voice = CommanderVoices.Of(new UnitDefId(id));
        Assert.All(Enum.GetValues<BarkTrigger>(), trigger =>
        {
            ImmutableArray<string> lines = voice.LinesFor(trigger);
            Assert.NotEmpty(lines);
            Assert.DoesNotContain(lines, string.IsNullOrWhiteSpace);
        });
    });

    [Fact]
    public void AVoiceGoesOutUnderItsCommandersTagWhateverTheCaseOfItsId() =>
        Assert.Equal("KAELEN", CommanderVoices.Of(new UnitDefId("Commander_Ossuary")).Speaker);

    [Fact]
    public void AskingForTheVoiceOfAUnitThatIsNoCommanderFailsLoudly() =>
        Assert.Throws<KeyNotFoundException>(() => CommanderVoices.Of(new UnitDefId("commander_unknown")));

    [Fact]
    public void AskingForLinesTheVoiceHasNoneOfFailsLoudly() => Assert.Throws<KeyNotFoundException>(
        () => new CommanderVoice("NOBODY", FrozenDictionary<BarkTrigger, ImmutableArray<string>>.Empty).LinesFor(BarkTrigger.Victory));
}
