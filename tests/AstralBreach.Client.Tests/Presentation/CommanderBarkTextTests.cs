using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Tests.Presentation;

public sealed class CommanderBarkTextTests
{
    [Fact]
    public void ALineIsShownInQuotes() => Assert.Equal("\"Hold the line.\"", CommanderBarkText.Quoted("Hold the line."));

    [Fact]
    public void ABossGoesByItsNameInCapitals() => Assert.Equal("VOID HARVESTER", CommanderBarkText.BossSpeaker("  Void Harvester  "));
}
