using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Rooms;

/// <summary>Starting the run the treasure vault and armory relay tests share: an act-two map of a vault, an armory and its boss.</summary>
internal static class VaultAndArmoryRun
{
    /// <summary>A run at the start of the map, with the item pool the rooms offer from.</summary>
    public static RunAggregate Start()
    {
        CommanderDefinition commander = VanguardWorld.Commander();
        ActMap map = TestMaps.Linear(
            actNumber: 2,
            (MapNodeType.TreasureVault, null, null),
            (MapNodeType.ArmoryRelay, null, null),
            (MapNodeType.Boss, new EncounterDefId("enc_boss"), null));
        TestContent content = VanguardWorld.Content(commander, map) with { Items = VanguardWorld.ItemPool().ToDictionary(static item => item.Id) };
        return TestRuns.Start(commander, map, 0x998877UL, content);
    }
}
