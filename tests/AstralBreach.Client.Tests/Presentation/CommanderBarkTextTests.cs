using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CommanderBarkTextTests
{
    [Fact]
    public void ALineIsShownInQuotes() => Assert.Equal("\"Hold the line.\"", CommanderBarkText.Quoted("Hold the line."));

    [Fact]
    public void ABossGoesByItsNameInCapitals() =>
        Assert.Equal("VOID HARVESTER", CommanderBarkText.BossSpeaker("  Void Harvester  ", "boss_void_harvester"));

    [Theory]
    [InlineData(null)]
    [InlineData("   ")]
    public void ABossWithoutANameGoesByItsId(string? displayName) =>
        Assert.Equal("BOSS VOID HARVESTER", CommanderBarkText.BossSpeaker(displayName, "boss_void_harvester"));

    [Fact]
    public void TheCommanderPrefixIsDroppedFromAnIdsTag() => Assert.Equal("STAND IN", CommanderBarkText.BossSpeaker(null, "COMMANDER_STAND_IN"));

    [Theory]
    [InlineData("commander_")]
    [InlineData(" ")]
    public void AnIdWithNothingLeftGoesByCommander(string bossId) => Assert.Equal("COMMANDER", CommanderBarkText.BossSpeaker(null, bossId));
}
