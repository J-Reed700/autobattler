using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Meta;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class ContentCatalogTests
{
    [Fact]
    public void LoadFromDirectoryLoadsExpectedEntityCounts()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        Assert.Equal(152, catalog.Units.Count);
        Assert.Equal(220, catalog.Cards.Count);
        Assert.Equal(165, catalog.Augments.Count);
        Assert.Equal(46, catalog.Relics.Count);
        Assert.Equal(20, catalog.Items.Count);
        Assert.Equal(81, catalog.Encounters.Count);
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
    public void EveryUnitsActiveAbilityIsFoundByItsId()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        Assert.All(
            catalog.Units.Values.Select(unit => unit.Kit.ActiveAbility).OfType<AbilityDefinition>(),
            ability => Assert.Same(ability, catalog.GetAbility(ability.Id)));
    }

    [Fact]
    public void AnAbilityCastByTwoUnitsIsReportedAsAProblem()
    {
        LoadedContent<JsonContentCatalog> loaded = ContentEdits.LoadWithTwoUnitsCastingOneAbility();

        Assert.Contains(loaded.Problems, problem => problem.Kind == ContentProblemKind.DuplicateAbilityId);
    }

    [Fact]
    public void AnAbilityNoUnitCastsIsRefused() =>
        Assert.Throws<KeyNotFoundException>(() => ShippedContent.Catalog.GetAbility(new AbilityDefId("ab_nobody_casts")));

    [Fact]
    public void EveryCommanderFactionHasAnAbundantDraftableCardPool()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        // Every Commander must have an abundant non-starter faction-specific + neutral draftable card pool.
        foreach (string factionTag in new[] { "aegis", "ossuary", "chrono", "forge", "eclipse", "kinetic" })
        {
            var factionDraftable = catalog.Cards.Values
                .Where(c => c.Rarity != CardRarity.Starter &&
                            string.Equals(c.FactionTag, factionTag, StringComparison.OrdinalIgnoreCase))
                .ToList();
            Assert.True(factionDraftable.Count >= 20, $"Faction '{factionTag}' faction-only draftable pool too small: {factionDraftable.Count}");
            Assert.True(factionDraftable.Any(c => c.Play.CardType == CardType.Banner), $"Faction '{factionTag}' missing draftable Banner.");
            Assert.True(factionDraftable.Count(c => c.Play.CardType == CardType.Augment) >= 2, $"Faction '{factionTag}' missing draftable Augments.");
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
        JsonContentCatalog catalog = ShippedContent.Catalog;

        for (int act = 1; act <= 3; act++)
        {
            var actEncounters = catalog.Encounters.Values.Where(e => e.ActNumber == act).ToList();
            Assert.Contains(actEncounters, e => e.Tier == EncounterTier.Skirmish);
            Assert.True(actEncounters.Count(e => e.Tier == EncounterTier.Elite) >= 4, $"Act {act} needs >=4 Elites.");
            Assert.True(actEncounters.Count(e => e.IsBoss) >= 2, $"Act {act} needs >=2 Bosses.");
        }
    }

    [Fact]
    public void JsonMetaRepositoryRoundTripsUnlockedAndEquippedCosmetics()
    {
        var cmdId = new CommanderDefId("vaelis");
        var crownId = new CosmeticDefId("cos_crown_scrapyard_halo");
        var auraId = new CosmeticDefId("cos_aura_solar_corona");
        JsonContentCatalog catalog = ShippedContent.Catalog;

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
        JsonContentCatalog catalog = ShippedContent.Catalog;

        foreach ((UnitDefId unitId, UnitDefinition unit) in catalog.Units)
        {
            Assert.Same(unit, catalog.GetUnit(unitId));
            Assert.False(string.IsNullOrWhiteSpace(unit.Name));

            foreach (TriggerDefinition innate in unit.Kit.InnateTriggers)
            {
                TriggerDefinition resolved = catalog.GetAugment(innate.Id);
                Assert.Equal(innate.Id, resolved.Id);
            }
        }
    }

    [Fact]
    public void EveryCardsDeployUnitAndAugmentResolve()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        foreach ((CardDefId cardId, CardDefinition card) in catalog.Cards)
        {
            Assert.Same(card, catalog.GetCard(cardId));
            Assert.False(string.IsNullOrWhiteSpace(card.Name));

            if (card.Play.DeployUnitDefId.HasValue)
            {
                UnitDefinition deployUnit = catalog.GetUnit(card.Play.DeployUnitDefId.Value);
                Assert.Equal(card.Play.DeployUnitDefId.Value, deployUnit.Id);
            }

            if (card.Play.AugmentDefId.HasValue)
            {
                TriggerDefinition augment = catalog.GetAugment(card.Play.AugmentDefId.Value);
                Assert.Equal(card.Play.AugmentDefId.Value, augment.Id);
            }
        }
    }

    [Fact]
    public void EveryRelicDefinesATriggerOrModifiersAndItsTriggerResolves()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        foreach ((RelicDefId relicId, RelicDefinition relic) in catalog.Relics)
        {
            Assert.Same(relic, catalog.GetRelic(relicId));
            Assert.False(string.IsNullOrWhiteSpace(relic.Name));
            Assert.True(
                relic.Trigger is not null || relic.Modifiers != RelicPassiveModifiers.None,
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
        JsonContentCatalog catalog = ShippedContent.Catalog;

        foreach ((ItemDefId itemId, ItemDefinition item) in catalog.Items)
        {
            Assert.Same(item, catalog.GetItem(itemId));
            Assert.False(string.IsNullOrWhiteSpace(item.Name));
            Assert.False(string.IsNullOrWhiteSpace(item.Description));

            if (item.Opening.GrantedAugmentId.HasValue)
            {
                TriggerDefinition resolvedAugment = catalog.GetAugment(item.Opening.GrantedAugmentId.Value);
                Assert.Equal(item.Opening.GrantedAugmentId.Value, resolvedAugment.Id);
            }
        }
    }

    [Fact]
    public void EveryEncountersSpawnsResolveAndSitOnTheGrid()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        foreach ((EncounterDefId encounterId, EncounterDefinition encounter) in catalog.Encounters)
        {
            Assert.Same(encounter, catalog.GetEncounter(encounterId));
            Assert.NotEmpty(encounter.Spawns);

            int columns = BattlefieldLayouts.Columns(encounter.BoardLayout);
            int rows = BattlefieldLayouts.Rows(encounter.BoardLayout);
            foreach (EnemySpawnSpec spawn in encounter.Spawns)
            {
                UnitDefinition enemy = catalog.GetUnit(spawn.UnitDefId);
                Assert.Equal(spawn.UnitDefId, enemy.Id);
                Assert.InRange(spawn.Col, 0, columns - 1);
                Assert.InRange(spawn.Row, 0, rows - 1);
                Assert.True(BattlefieldLayouts.IsFootprintInBounds(
                    encounter.BoardLayout,
                    enemy.Profile.Footprint,
                    HexCoord.FromOffset(spawn.Col, spawn.Row)));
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
        JsonContentCatalog catalog = ShippedContent.Catalog;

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
        JsonContentCatalog catalog = ShippedContent.Catalog;

        CommanderDefinition vexia = catalog.GetCommander(new CommanderDefId("vexia"));
        Assert.Equal(new UnitDefId("commander_vexia"), vexia.UnitDefId);
        Assert.Equal("chrono", vexia.FactionTag);
        Assert.Equal(new RelicDefId("chronos_pendulum"), vexia.StartingKit.RelicId);
        Assert.Equal(12, vexia.StartingKit.DeckCardIds.Count);

        UnitDefinition commanderUnit = catalog.GetUnit(vexia.UnitDefId);
        Assert.Equal(UnitClass.Commander, commanderUnit.Profile.UnitClass);
        Assert.Contains(UnitTrait.Chrono, commanderUnit.Profile.Traits);
        Assert.Contains(UnitTrait.Reaper, commanderUnit.Profile.Traits);
        Assert.NotNull(commanderUnit.Kit.ActiveAbility);
        Assert.Contains(commanderUnit.Kit.InnateTriggers, t => t.Id == new AugmentDefId("vexia_pulse_chrono"));
    }

    [Fact]
    public void VexiaChronoReaperStartingRelicAndHourglassScytheLoadCleanly()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        CommanderDefinition vexia = catalog.GetCommander(new CommanderDefId("vexia"));

        RelicDefinition startingRelic = catalog.GetRelic(vexia.StartingKit.RelicId);
        Assert.Equal("chrono", startingRelic.FactionTag);
        Assert.Equal(RelicRarity.Starter, startingRelic.Rarity);
        Assert.NotNull(startingRelic.Trigger);
        Assert.Equal(new AugmentDefId("relic_chronos_pendulum"), startingRelic.Trigger.Id);

        RelicDefinition hourglassScythe = catalog.GetRelic(new RelicDefId("hourglass_scythe"));
        Assert.Equal("chrono", hourglassScythe.FactionTag);
        Assert.Equal(RelicRarity.Rare, hourglassScythe.Rarity);
        Assert.Equal(1, hourglassScythe.Modifiers.Command.FirstKillEnergyBankPerPulse);
        Assert.Equal(1, hourglassScythe.Modifiers.Command.BonusDrawPerPhase);
    }

    [Fact]
    public void VexiaStarterDeckCardsResolveTheirUnitsAndAugments()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        CommanderDefinition vexia = catalog.GetCommander(new CommanderDefId("vexia"));

        foreach (CardDefId cardId in vexia.StartingKit.DeckCardIds)
        {
            CardDefinition card = catalog.GetCard(cardId);
            Assert.Equal(cardId, card.Id);
            if (card.Play.DeployUnitDefId.HasValue)
            {
                Assert.NotNull(catalog.GetUnit(card.Play.DeployUnitDefId.Value));
            }
            if (card.Play.AugmentDefId.HasValue)
            {
                Assert.NotNull(catalog.GetAugment(card.Play.AugmentDefId.Value));
            }
        }
    }

    [Fact]
    public void TimeFractureIsARareChronoCardWithOrderEffects()
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;

        CardDefinition timeFracture = catalog.GetCard(new CardDefId("card_time_fracture"));
        Assert.Equal("chrono", timeFracture.FactionTag);
        Assert.Equal(CardRarity.Rare, timeFracture.Rarity);
        Assert.NotNull(timeFracture.Play.OrderEffects);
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
        JsonContentCatalog catalog = ShippedContent.Catalog;

        CommanderDefinition commander = catalog.GetCommander(new CommanderDefId(commanderIdValue));
        Assert.Equal(new UnitDefId(expectedUnitDefId), commander.UnitDefId);
        Assert.Equal(expectedFactionTag, commander.FactionTag);
        Assert.Equal(new RelicDefId(expectedStartingRelicId), commander.StartingKit.RelicId);
        Assert.Equal(12, commander.StartingKit.DeckCardIds.Count);

        UnitDefinition commanderUnit = catalog.GetUnit(commander.UnitDefId);
        Assert.Equal(UnitClass.Commander, commanderUnit.Profile.UnitClass);
        Assert.False(string.IsNullOrWhiteSpace(commanderUnit.Name));

        RelicDefinition startingRelic = catalog.GetRelic(commander.StartingKit.RelicId);
        Assert.Equal(RelicRarity.Starter, startingRelic.Rarity);
        Assert.Equal(expectedFactionTag, startingRelic.FactionTag);
        Assert.True(startingRelic.Trigger is not null || startingRelic.Modifiers != RelicPassiveModifiers.None);
        if (startingRelic.Trigger is not null)
        {
            Assert.Equal(startingRelic.Trigger.Id, catalog.GetAugment(startingRelic.Trigger.Id).Id);
        }

        foreach (CardDefId cardId in commander.StartingKit.DeckCardIds)
        {
            CardDefinition card = catalog.GetCard(cardId);
            Assert.Equal(cardId, card.Id);
            if (card.Play.DeployUnitDefId.HasValue)
            {
                Assert.Equal(card.Play.DeployUnitDefId.Value, catalog.GetUnit(card.Play.DeployUnitDefId.Value).Id);
            }

            if (card.Play.AugmentDefId.HasValue)
            {
                Assert.Equal(card.Play.AugmentDefId.Value, catalog.GetAugment(card.Play.AugmentDefId.Value).Id);
            }
        }
    }
}
