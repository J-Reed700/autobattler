using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Barks;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Barks;

public sealed class BarkCuesTests
{
    [Fact]
    public void ACommanderBarksItsLineInQuotesInItsFactionsAccent()
    {
        var vaelis = new UnitDefId("commander_vaelis");

        Assert.Equal(
            new BarkCue(vaelis, "VAELIS", "\"Hold the line.\"", AstralPalette.ForFaction("aegis"), CommanderCosmeticLook.Empty),
            BarkCues.ForCommander(vaelis, "VAELIS", "aegis", "Hold the line.", CommanderCosmeticLook.Empty));
    }

    [Fact]
    public void ABossTauntsUnderItsNameInTheEnemysAccent()
    {
        var harvester = new UnitDefId("boss_void_harvester");

        Assert.Equal(
            new BarkCue(harvester, "VOID HARVESTER", "\"Kneel.\"", AstralPalette.EnemyAccent, CommanderCosmeticLook.Empty),
            BarkCues.ForBoss(harvester, "Void Harvester", "Kneel."));
    }
}
