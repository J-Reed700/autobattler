using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Doctrines as content: doctrines.json maps each doctrine to its name, description and the doctrine triggers it
/// names in augments.json, and the content validator reports each way a doctrine, its triggers or its bearer can be
/// stated wrongly, naming the file, the owning entry and the field. Nothing is left out without a report.
/// </summary>
public sealed class DoctrineContentTests
{
    private const string Phalanx = "encounters.json enc_elite_iron_phalanx";
    private const string PhalanxAt = "encounters.json: Encounters[enc_elite_iron_phalanx]";
    private const string ShieldWall = "doctrines.json doctrine_shield_wall";
    private const string ShieldWallAt = "doctrines.json: Doctrines[doctrine_shield_wall]";
    private const string ShieldWallPulse = "doctrine_shield_wall_pulse";

    [Fact]
    public void ADoctrineMapsToItsNameDescriptionAndTheTriggersItNames()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        DoctrineDefinition doctrine = catalog.GetDoctrine(new DoctrineDefId("doctrine_shield_wall"));

        Assert.Equal("Shield Wall", doctrine.Name);
        Assert.StartsWith("The phalanx locks shields", doctrine.Description, StringComparison.Ordinal);
        Assert.Same(catalog.GetAugment(new AugmentDefId(ShieldWallPulse)), Assert.Single(doctrine.Triggers));
    }

    /// <summary>
    /// Six doctrines ship, each on an elite or boss encounter of its own, each listening for an event no other
    /// doctrine listens for, and each made only of doctrine triggers.
    /// </summary>
    [Fact]
    public void EachShippedDoctrineHasItsOwnEliteOrBossEncounterAndItsOwnEvent()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        List<EncounterDefinition> withDoctrine = [.. catalog.Encounters.Values.Where(encounter => encounter.DoctrineId is not null)];

        Assert.Equal(6, catalog.Doctrines.Count);
        Assert.Equal(
            catalog.Doctrines.Keys.Select(id => id.Value).Order(StringComparer.Ordinal),
            withDoctrine.Select(encounter => encounter.DoctrineId!.Value.Value).Order(StringComparer.Ordinal));
        Assert.All(withDoctrine, encounter => Assert.NotEqual(EncounterTier.Skirmish, encounter.Tier));
        Assert.All(withDoctrine, encounter => Assert.Single(encounter.Spawns, spawn => spawn.IsDoctrineBearer));
        List<TriggerDefinition> triggers = [.. catalog.Doctrines.Values.SelectMany(doctrine => doctrine.Triggers)];
        Assert.All(triggers, trigger => Assert.Equal(TriggerPriority.Doctrine, trigger.Priority));
        Assert.Equal(catalog.Doctrines.Count, triggers.Select(trigger => trigger.EventKind).Distinct().Count());
    }

    [Theory]
    // The doctrine an encounter names, and the triggers a doctrine names, must each be one.
    [InlineData(Phalanx + " set /doctrineId \"doctrine_no_such\"", "DanglingReference at " + PhalanxAt + ".DoctrineId: 'doctrine_no_such'")]
    [InlineData(ShieldWall + " set /triggerIds/0 \"doctrine_no_such_pulse\"",
        "DanglingReference at " + ShieldWallAt + ".TriggerIds[0]: 'doctrine_no_such_pulse'")]
    // A doctrine carries at least one trigger, and only doctrine triggers.
    [InlineData(ShieldWall + " set /triggerIds []", "TooFewEntries at " + ShieldWallAt + ".TriggerIds: '0, under the minimum of 1'")]
    [InlineData(ShieldWall + " set /triggerIds/0 \"pylon_pulse_shield\"",
        "NotADoctrineTrigger at " + ShieldWallAt + ".TriggerIds: 'pylon_pulse_shield'")]
    // Nothing the player can be given names a doctrine trigger: a card, a unit, an item, an enchantment or a relic.
    [InlineData("cards.json card_hardlight_link set /augmentDefId \"" + ShieldWallPulse + "\"",
        "DoctrineTriggerOffered at cards.json: Cards[card_hardlight_link].AugmentDefId: '" + ShieldWallPulse + "'")]
    [InlineData("units.json hardlight_pylon append /innateTriggerIds \"" + ShieldWallPulse + "\"",
        "DoctrineTriggerOffered at units.json: Units[hardlight_pylon].InnateTriggerIds: '" + ShieldWallPulse + "'")]
    [InlineData("units.json hardlight_pylon set /tier2UnlockTriggerId \"" + ShieldWallPulse + "\"",
        "DoctrineTriggerOffered at units.json: Units[hardlight_pylon].Tier2UnlockTriggerId: '" + ShieldWallPulse + "'")]
    [InlineData("items.json item_blight_reactor set /grantedAugmentId \"" + ShieldWallPulse + "\"",
        "DoctrineTriggerOffered at items.json: Items[item_blight_reactor].GrantedAugmentId: '" + ShieldWallPulse + "'")]
    [InlineData("enchantments.json ench_volatile set /grantedAugmentId \"" + ShieldWallPulse + "\"",
        "DoctrineTriggerOffered at enchantments.json: Enchantments[ench_volatile].GrantedAugmentId: '" + ShieldWallPulse + "'")]
    [InlineData("relics.json vanguard_core set /triggerId \"" + ShieldWallPulse + "\"",
        "DoctrineTriggerOffered at relics.json: Relics[vanguard_core].TriggerId: '" + ShieldWallPulse + "'")]
    // An encounter with a doctrine marks exactly one bearer, and one without marks none.
    [InlineData(Phalanx + " remove /spawns/2/isDoctrineBearer", "MissingDoctrineBearer at " + PhalanxAt + ".Spawns: 'doctrine_shield_wall'")]
    [InlineData(Phalanx + " set /spawns/4/isDoctrineBearer true",
        "DuplicateDoctrineBearer at " + PhalanxAt + ".Spawns[4].IsDoctrineBearer: 'Spawns[2]'")]
    [InlineData(Phalanx + " remove /doctrineId", "BearerWithoutDoctrine at " + PhalanxAt + ".Spawns[2].IsDoctrineBearer")]
    [InlineData("encounters.json enc_01_skirmish set /spawns/0/isDoctrineBearer true",
        "BearerWithoutDoctrine at encounters.json: Encounters[enc_01_skirmish].Spawns[0].IsDoctrineBearer")]
    public void EachDoctrineDefectIsReportedAtItsFileOwnerAndField(string edits, params string[] expected)
    {
        ContentValidationReport report = ContentEdits.ValidateEdited(edits);

        Assert.Equal(expected, report.Problems.Select(problem => problem.ToString()));
    }
}
