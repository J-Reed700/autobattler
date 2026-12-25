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
            new BarkCue(vaelis, PromotionStage.Base, "VAELIS", "\"Hold the line.\"", AstralPalette.ForFaction(FactionTag.Aegis), CommanderCosmeticLook.Empty),
            BarkCues.ForCommander(vaelis, "VAELIS", FactionTag.Aegis, "Hold the line.", CommanderCosmeticLook.Empty));
    }

    [Fact]
    public void ABossTauntsUnderItsNameInTheEnemysAccent()
    {
        var harvester = new UnitDefId("boss_void_harvester");

        Assert.Equal(
            new BarkCue(harvester, PromotionStage.Veteran, "VOID HARVESTER", "\"Kneel.\"", AstralPalette.EnemyAccent, CommanderCosmeticLook.Empty),
            BarkCues.ForBoss(harvester, PromotionStage.Veteran, "Void Harvester", "Kneel."));
    }
}
