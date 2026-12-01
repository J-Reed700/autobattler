using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class ContentCatalogTests
{
    [Fact]
    public void LoadFromDirectoryLoadsExpectedEntityCounts()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        Assert.Equal(138, catalog.Units.Count);
        Assert.Equal(220, catalog.Cards.Count);
        Assert.Equal(154, catalog.Augments.Count);
        Assert.Equal(46, catalog.Relics.Count);
        Assert.Equal(20, catalog.Items.Count);
        Assert.Equal(75, catalog.Encounters.Count);
        Assert.Equal(6, catalog.Commanders.Count);
        Assert.Equal(12, catalog.Enchantments.Count);
        Assert.Equal(14, catalog.AnomalyEvents.Count);
        Assert.Equal(24, catalog.Cosmetics.Count);

        foreach (CosmeticSlot slot in Enum.GetValues<CosmeticSlot>())
        {
            Assert.Equal(6, catalog.Cosmetics.Values.Count(c => c.Slot == slot));
        }
    }

    [Fact]
    public void EveryCommanderFactionHasAnAbundantDraftableCardPool()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        // Every Commander must have an abundant non-starter faction-specific + neutral draftable card pool.
        foreach (string factionTag in new[] { "aegis", "ossuary", "chrono", "forge", "eclipse", "kinetic" })
        {
            var factionDraftable = catalog.Cards.Values
                .Where(c => c.Rarity != CardRarity.Starter &&
                            string.Equals(c.FactionTag, factionTag, StringComparison.OrdinalIgnoreCase))
                .ToList();
            Assert.True(factionDraftable.Count >= 20, $"Faction '{factionTag}' faction-only draftable pool too small: {factionDraftable.Count}");
            Assert.True(factionDraftable.Any(c => c.CardType == CardType.Banner), $"Faction '{factionTag}' missing draftable Banner.");
            Assert.True(factionDraftable.Count(c => c.CardType == CardType.Augment) >= 2, $"Faction '{factionTag}' missing draftable Augments.");
            Assert.True(factionDraftable.Count(c => c.Rarity == CardRarity.Heroic) >= 2, $"Faction '{factionTag}' missing 2 Heroics.");

            var draftable = catalog.Cards.Values
                .Where(c => c.Rarity != CardRarity.Starter &&
                            (string.Equals(c.FactionTag, factionTag, StringComparison.OrdinalIgnoreCase) ||
                             FactionTags.IsNeutral(c.FactionTag)))
                .ToList();
            Assert.True(draftable.Count >= 50, $"Faction '{factionTag}' combined draftable pool too small: {draftable.Count}");
        }
    }

    [Fact]
    public void EveryActHasSkirmishEliteAndBossEncounters()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        for (int act = 1; act <= 3; act++)
        {
            var actEncounters = catalog.Encounters.Values.Where(e => e.ActNumber == act).ToList();
            Assert.Contains(actEncounters, e => e.Tier == EncounterTier.Skirmish);
            Assert.True(actEncounters.Count(e => e.Tier == EncounterTier.Elite) >= 4, $"Act {act} needs >=4 Elites.");
            Assert.True(actEncounters.Count(e => e.Tier == EncounterTier.Boss || e.IsBossEncounter) >= 2, $"Act {act} needs >=2 Bosses.");
        }
    }

    [Fact]
    public void JsonMetaRepositoryRoundTripsUnlockedAndEquippedCosmetics()
    {
        var cmdId = new CommanderDefId("vaelis");
        var crownId = new CosmeticDefId("cos_crown_scrapyard_halo");
        var auraId = new CosmeticDefId("cos_aura_solar_corona");
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        MetaProfile profile = MetaProfile.Empty
            .UnlockCosmetic(crownId)
            .UnlockCosmetic(auraId)
            .EquipCosmetic(cmdId, catalog.GetCosmetic(crownId))
            .EquipCosmetic(cmdId, catalog.GetCosmetic(auraId));

        string tempPath = Path.Combine(Path.GetTempPath(), $"astral_meta_cosmetic_{Guid.NewGuid():N}.json");
        try
        {
            var repo = new AstralBreach.Infrastructure.Persistence.JsonMetaRepository(tempPath);
            repo.Save(profile);
            MetaProfile loaded = repo.Load(catalog).Value!;

            Assert.True(loaded.IsCosmeticUnlocked(crownId));
            Assert.True(loaded.IsCosmeticUnlocked(auraId));
            IReadOnlyDictionary<CosmeticSlot, CosmeticDefId> eq = loaded.GetEquippedCosmetics(cmdId);
            Assert.Equal(crownId, eq[CosmeticSlot.Crown]);
            Assert.Equal(auraId, eq[CosmeticSlot.Aura]);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    [Fact]
    public void EveryUnitResolvesWithItsInnateTriggers()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        foreach ((UnitDefId unitId, UnitDefinition unit) in catalog.Units)
        {
            Assert.Same(unit, catalog.GetUnit(unitId));
            Assert.False(string.IsNullOrWhiteSpace(unit.Name));

            foreach (TriggerDefinition innate in unit.InnateTriggers)
            {
                TriggerDefinition resolved = catalog.GetAugment(innate.Id);
                Assert.Equal(innate.Id, resolved.Id);
            }
        }
    }

    [Fact]
    public void EveryCardsDeployUnitAndAugmentResolve()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        foreach ((CardDefId cardId, CardDefinition card) in catalog.Cards)
        {
            Assert.Same(card, catalog.GetCard(cardId));
            Assert.False(string.IsNullOrWhiteSpace(card.Name));

            if (card.DeployUnitDefId.HasValue)
            {
                UnitDefinition deployUnit = catalog.GetUnit(card.DeployUnitDefId.Value);
                Assert.Equal(card.DeployUnitDefId.Value, deployUnit.Id);
            }

            if (card.AugmentDefId.HasValue)
            {
                TriggerDefinition augment = catalog.GetAugment(card.AugmentDefId.Value);
                Assert.Equal(card.AugmentDefId.Value, augment.Id);
            }
        }
    }

    [Fact]
    public void EveryRelicDefinesATriggerOrModifiersAndItsTriggerResolves()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        foreach ((RelicDefId relicId, RelicDefinition relic) in catalog.Relics)
        {
            Assert.Same(relic, catalog.GetRelic(relicId));
            Assert.False(string.IsNullOrWhiteSpace(relic.Name));
            Assert.True(
                relic.Trigger is not null || relic.Modifiers is not null,
                $"Relic '{relicId}' must define either a Trigger or passive Modifiers.");

            if (relic.Trigger is not null)
            {
                TriggerDefinition resolvedTrigger = catalog.GetAugment(relic.Trigger.Id);
                Assert.Equal(relic.Trigger.Id, resolvedTrigger.Id);
            }
        }
    }

    [Fact]
    public void EveryItemsGrantedAugmentResolves()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        foreach ((ItemDefId itemId, ItemDefinition item) in catalog.Items)
        {
            Assert.Same(item, catalog.GetItem(itemId));
            Assert.False(string.IsNullOrWhiteSpace(item.Name));
            Assert.False(string.IsNullOrWhiteSpace(item.Description));

            if (item.GrantedAugmentId.HasValue)
            {
                TriggerDefinition resolvedAugment = catalog.GetAugment(item.GrantedAugmentId.Value);
                Assert.Equal(item.GrantedAugmentId.Value, resolvedAugment.Id);
            }
        }
    }

    [Fact]
    public void EveryEncountersSpawnsResolveAndSitOnTheGrid()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        foreach ((EncounterDefId encounterId, EncounterDefinition encounter) in catalog.Encounters)
        {
            Assert.Same(encounter, catalog.GetEncounter(encounterId));
            Assert.NotEmpty(encounter.Spawns);

            foreach (EnemySpawnSpec spawn in encounter.Spawns)
            {
                UnitDefinition enemy = catalog.GetUnit(spawn.UnitDefId);
                Assert.Equal(spawn.UnitDefId, enemy.Id);
                Assert.InRange(spawn.Col, 0, BattlefieldGrid.DefaultColumns - 1);
                Assert.InRange(spawn.Row, 0, BattlefieldGrid.DefaultRows - 1);
                Assert.True(spawn.SpawnPulse >= 1);
            }
        }
    }

    [Fact]
    public void LoadFromDirectoryThrowsCleanlyForInvalidDirectories()
    {
        string nonExistentPath = Path.Combine(
            Path.GetTempPath(),
            $"astral_breach_missing_{Guid.NewGuid():N}");

        Assert.Throws<DirectoryNotFoundException>(() => JsonContentCatalog.LoadFromDirectory(nonExistentPath));
        Assert.Throws<ArgumentException>(() => JsonContentCatalog.LoadFromDirectory("   "));
        Assert.Throws<ArgumentNullException>(() => JsonContentCatalog.LoadFromDirectory(null!));
    }

    [Fact]
    public void LookupWithUnknownIdThrowsKeyNotFoundException()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        Assert.Throws<KeyNotFoundException>(() => catalog.GetUnit(new UnitDefId("unknown_unit")));
        Assert.Throws<KeyNotFoundException>(() => catalog.GetCard(new CardDefId("unknown_card")));
        Assert.Throws<KeyNotFoundException>(() => catalog.GetAugment(new AugmentDefId("unknown_aug")));
        Assert.Throws<KeyNotFoundException>(() => catalog.GetRelic(new RelicDefId("unknown_relic")));
        Assert.Throws<KeyNotFoundException>(() => catalog.GetItem(new ItemDefId("unknown_item")));
        Assert.Throws<KeyNotFoundException>(() => catalog.GetEncounter(new EncounterDefId("unknown_enc")));
    }

    [Fact]
    public void VexiaChronoReaperCatalogEntriesLoadCleanly()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        CommanderDefinition vexia = catalog.GetCommander(new CommanderDefId("vexia"));
        Assert.Equal(new UnitDefId("commander_vexia"), vexia.UnitDefId);
        Assert.Equal("chrono", vexia.FactionTag);
        Assert.Equal(new RelicDefId("chronos_pendulum"), vexia.StartingRelicId);
        Assert.Equal(12, vexia.StarterDeckCardIds.Count);

        UnitDefinition commanderUnit = catalog.GetUnit(vexia.UnitDefId);
        Assert.Equal(UnitClass.Commander, commanderUnit.UnitClass);
        Assert.NotNull(commanderUnit.Traits);
        Assert.Contains(UnitTrait.Chrono, commanderUnit.Traits);
        Assert.Contains(UnitTrait.Reaper, commanderUnit.Traits);
        Assert.NotNull(commanderUnit.ActiveAbility);
        Assert.Contains(commanderUnit.InnateTriggers, t => t.Id == new AugmentDefId("vexia_pulse_chrono"));
    }

    [Fact]
    public void VexiaChronoReaperStartingRelicAndHourglassScytheLoadCleanly()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        CommanderDefinition vexia = catalog.GetCommander(new CommanderDefId("vexia"));

        RelicDefinition startingRelic = catalog.GetRelic(vexia.StartingRelicId);
        Assert.Equal("chrono", startingRelic.FactionTag);
        Assert.Equal(RelicRarity.Starter, startingRelic.Rarity);
        Assert.NotNull(startingRelic.Trigger);
        Assert.Equal(new AugmentDefId("relic_chronos_pendulum"), startingRelic.Trigger.Id);

        RelicDefinition hourglassScythe = catalog.GetRelic(new RelicDefId("hourglass_scythe"));
        Assert.Equal("chrono", hourglassScythe.FactionTag);
        Assert.Equal(RelicRarity.Rare, hourglassScythe.Rarity);
        Assert.NotNull(hourglassScythe.Modifiers);
        Assert.Equal(1, hourglassScythe.Modifiers.FirstKillEnergyBankPerPulse);
        Assert.Equal(1, hourglassScythe.Modifiers.BonusDrawPerPhase);
    }

    [Fact]
    public void VexiaStarterDeckCardsResolveTheirUnitsAndAugments()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();
        CommanderDefinition vexia = catalog.GetCommander(new CommanderDefId("vexia"));

        foreach (CardDefId cardId in vexia.StarterDeckCardIds)
        {
            CardDefinition card = catalog.GetCard(cardId);
            Assert.Equal(cardId, card.Id);
            if (card.DeployUnitDefId.HasValue)
            {
                Assert.NotNull(catalog.GetUnit(card.DeployUnitDefId.Value));
            }
            if (card.AugmentDefId.HasValue)
            {
                Assert.NotNull(catalog.GetAugment(card.AugmentDefId.Value));
            }
        }
    }

    [Fact]
    public void TimeFractureIsARareChronoCardWithOrderEffects()
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        CardDefinition timeFracture = catalog.GetCard(new CardDefId("card_time_fracture"));
        Assert.Equal("chrono", timeFracture.FactionTag);
        Assert.Equal(CardRarity.Rare, timeFracture.Rarity);
        Assert.NotNull(timeFracture.OrderEffects);
    }

    [Theory]
    [InlineData("vaelis", "commander_vaelis", "aegis", "vanguard_core")]
    [InlineData("kaelen", "commander_ossuary", "ossuary", "ossuary_sigil")]
    [InlineData("vexia", "commander_vexia", "chrono", "chronos_pendulum")]
    [InlineData("solarius", "commander_solarius", "forge", "starlight_anvil")]
    [InlineData("selene", "commander_selene", "eclipse", "lunar_astrolabe")]
    [InlineData("varek", "commander_varek", "kinetic", "vector_thrusters")]
    public void AllSixCommandersLoadWithTwelveCardStarterDecksAndValidStartingRelics(
        string commanderIdValue,
        string expectedUnitDefId,
        string expectedFactionTag,
        string expectedStartingRelicId)
    {
        JsonContentCatalog catalog = TestHelpers.LoadRealCatalog();

        CommanderDefinition commander = catalog.GetCommander(new CommanderDefId(commanderIdValue));
        Assert.Equal(new UnitDefId(expectedUnitDefId), commander.UnitDefId);
        Assert.Equal(expectedFactionTag, commander.FactionTag);
        Assert.Equal(new RelicDefId(expectedStartingRelicId), commander.StartingRelicId);
        Assert.Equal(12, commander.StarterDeckCardIds.Count);

        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);
        Assert.Equal(UnitClass.Commander, commanderUnit.UnitClass);
        Assert.False(string.IsNullOrWhiteSpace(commanderUnit.Name));

        RelicDefinition startingRelic = catalog.GetRelic(commander.StartingRelicId);
        Assert.Equal(RelicRarity.Starter, startingRelic.Rarity);
        Assert.Equal(expectedFactionTag, startingRelic.FactionTag);
        Assert.True(startingRelic.Trigger is not null || startingRelic.Modifiers is not null);
        if (startingRelic.Trigger is not null)
        {
            Assert.Equal(startingRelic.Trigger.Id, catalog.GetAugment(startingRelic.Trigger.Id).Id);
        }

        foreach (CardDefId cardId in commander.StarterDeckCardIds)
        {
            CardDefinition card = catalog.GetCard(cardId);
            Assert.Equal(cardId, card.Id);
            if (card.DeployUnitDefId.HasValue)
            {
                Assert.Equal(card.DeployUnitDefId.Value, catalog.GetUnit(card.DeployUnitDefId.Value).Id);
            }

            if (card.AugmentDefId.HasValue)
            {
                Assert.Equal(card.AugmentDefId.Value, catalog.GetAugment(card.AugmentDefId.Value).Id);
            }
        }
    }
}
