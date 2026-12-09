using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class MultiHexAndBossMechanicsContentTests
{
    [Fact]
    public void BattleFactoryCreatesColossal9x7BoardAndSnapshotsExposeAllFourOccupiedHexes()
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        UnitDefinition template = catalog.GetUnit(new UnitDefId("obsidian_warden"));
        var colossalId = new UnitDefId("zz_colossal_boss");
        catalog.Put(template with { Id = colossalId, Profile = template.Profile with { Footprint = UnitFootprint.ColossalDiamond } });

        var encounterId = new EncounterDefId("zz_colossal_enc");
        catalog.Put(new EncounterDefinition(
            encounterId, "Colossal Sanctum", [new EnemySpawnSpec(colossalId, Col: 6, Row: 3, SpawnPulse: 1, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7, EncounterTier.Boss));

        CommanderDefinition cmd = catalog.Commanders.Values.First();
        var setup = new BattleSetupConfig(
            new BattleEncounterSetup(encounterId, ActNumber: 1, FloorIndex: 0, BreachDepth: 0, SectorModifier.None),
            new BattleCommanderSetup(cmd.UnitDefId, CurrentHp: 100, RunMaxHp: 100, []),
            [], [], BattleModeKind.TacticalClash, BattleAggregate.DefaultPulseDurationTicks, Seed: 42UL);

        BattleSession session = new BattleFactory(catalog).CreateBattle(setup);
        AssertColossalBoardAndSnapshot(session, colossalId);
    }

    [Fact]
    public void BattleFactoryCreatesLeviathan11x8BoardAndSnapshotsExposeAllSevenOccupiedHexes()
    {
        BattleSession session = CreateLeviathanSession(new EncounterDefId("enc_act5_boss_ocularis"));

        Assert.Equal(11, session.Board.Columns);
        Assert.Equal(8, session.Board.Rows);
        Assert.True(session.Board.IsInStartingZone(Faction.Player, HexCoord.FromOffset(4, 4)));
        Assert.False(session.Board.IsInStartingZone(Faction.Player, HexCoord.FromOffset(5, 4)));
        Assert.True(session.Board.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(6, 4)));

        BattleSnapshot snapshot = session.GetSnapshot();
        UnitSnapshot boss = Assert.Single(snapshot.Battlefield.Units, u => u.Profile.DefId == new UnitDefId("boss_ocularis_unseen"));
        Assert.Equal(UnitFootprint.LeviathanRing, boss.Footprint);
        Assert.Equal(7, boss.OccupiedHexes.Length);
        foreach (HexCoord hex in boss.OccupiedHexes)
        {
            Assert.Equal(boss.Id, snapshot.Battlefield.UnitAt(hex)?.Id);
        }
    }

    private static BattleSession CreateLeviathanSession(EncounterDefId encounterId)
    {
        JsonContentCatalog catalog = ShippedContent.Catalog;
        CommanderDefinition cmd = catalog.Commanders.Values.First();
        var setup = new BattleSetupConfig(
            new BattleEncounterSetup(encounterId, ActNumber: 5, FloorIndex: 5, BreachDepth: 0, SectorModifier.None),
            new BattleCommanderSetup(cmd.UnitDefId, CurrentHp: 120, RunMaxHp: 120, []),
            [], [], BattleModeKind.TacticalClash, BattleAggregate.DefaultPulseDurationTicks, Seed: 77UL);
        return new BattleFactory(catalog).CreateBattle(setup);
    }

    [Fact]
    public void JsonLoadParsesFootprintBoardLayoutTriggerCountdownAndNewBossActions()
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string patchedAugmentId = PatchJsonForAct4Features(dataCopy);
            LoadedContent<JsonContentCatalog> loaded = JsonContentCatalog.LoadFromDirectory(dataCopy);
            Assert.Empty(loaded.Problems);
            ContentValidationReport report = ContentValidator.CreateDefault().Validate(loaded);
            Assert.Empty(report.Problems);

            Assert.Equal(UnitFootprint.ColossalDiamond, loaded.Catalog.GetUnit(new UnitDefId("obsidian_warden")).Profile.Footprint);
            Assert.Equal(UnitFootprint.Single, loaded.Catalog.GetUnit(new UnitDefId("breach_trooper")).Profile.Footprint);
            Assert.Equal(BattlefieldLayout.Colossal9x7, loaded.Catalog.GetEncounter(new EncounterDefId("enc_03_obsidian_warden")).BoardLayout);
            Assert.Equal(BattlefieldLayout.Standard7x6, loaded.Catalog.GetEncounter(new EncounterDefId("enc_01_skirmish")).BoardLayout);

            TriggerReaction reaction = loaded.Catalog.GetAugment(new AugmentDefId(patchedAugmentId)).Reaction!;
            Assert.Equal(2, reaction.AfterActivations);
            Assert.True(reaction.FireOnce);
            TargetedStep step = Assert.IsType<TargetedStep>(Assert.Single(reaction.Effects));
            Assert.Equal(25, Assert.IsType<DrainManaAction>(step.Actions[0]).Amount);
            Assert.Equal(RelocateStrategy.DensestEnemyRow, Assert.IsType<RelocateAction>(step.Actions[1]).Strategy);
            Assert.IsType<DespawnAction>(step.Actions[2]);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    [Fact]
    public void JsonLoadRejectsFallbackHexOutsideSmallestBattlefield()
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string augmentsPath = Path.Combine(dataCopy, "augments.json");
            JsonArray augments = JsonNode.Parse(File.ReadAllText(augmentsPath))!.AsArray();
            JsonObject target = augments.Select(node => node!.AsObject()).First(node => node["eventKind"] is not null);
            target["effects"] = JsonNode.Parse(
                """[{"kind":"targeted","targets":{"kind":"withinRadius","side":"Enemies","center":{"firstOf":["TargetHex"],"fallback":{"col":8,"row":6}},"radius":1},"actions":[{"kind":"despawn"}]}]""");
            File.WriteAllText(augmentsPath, augments.ToJsonString());

            LoadedContent<JsonContentCatalog> loaded = JsonContentCatalog.LoadFromDirectory(dataCopy);
            Assert.Contains(loaded.Problems, p => p.Kind == ContentProblemKind.EffectValueOutOfRange && p.Location.Contains(".Fallback.Col", StringComparison.Ordinal));
            Assert.Contains(loaded.Problems, p => p.Kind == ContentProblemKind.EffectValueOutOfRange && p.Location.Contains(".Fallback.Row", StringComparison.Ordinal));
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    [Fact]
    public void ValidationRejectsOutOfBoundsAndOverlappingMultiHexSpawnsAndInvalidAfterActivations()
    {
        SyntheticContentCatalog catalog = SyntheticContentCatalog.CopyOf(ShippedContent.Catalog);
        UnitDefinition template = catalog.GetUnit(new UnitDefId("obsidian_warden"));
        var colossalId = new UnitDefId("zz_colossal_val");
        var trooperId = new UnitDefId("breach_trooper");
        catalog.Put(template with { Id = colossalId, Profile = template.Profile with { Footprint = UnitFootprint.ColossalDiamond } });

        catalog.Put(new EncounterDefinition(
            new EncounterDefId("zz_oob_colossal"), "OOB Boss", [new EnemySpawnSpec(colossalId, Col: 8, Row: 3, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7, EncounterTier.Boss));

        (int overlapCol, int overlapRow) = HexCoord.FromOffset(6, 3).Add(new(1, -1)).ToOffset();
        catalog.Put(new EncounterDefinition(
            new EncounterDefId("zz_overlap_colossal"), "Overlap Boss",
            [new EnemySpawnSpec(colossalId, Col: 6, Row: 3, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(trooperId, overlapCol, overlapRow, StartingTier: PromotionTiers.Base)],
            BattlefieldLayout.Colossal9x7, EncounterTier.Boss));

        catalog.Put(new TriggerDefinition(
            new AugmentDefId("zz_bad_countdown"), "Bad Countdown", "Invalid countdown.",
            new TriggerReaction(
                DomainEventKinds.For<PulseStartedEvent>(), TriggerPriority.Innate, TriggerScope.Any,
                [new GrantEnergyStep(1)], AfterActivations: 0, FireOnce: false),
            new TriggerAttachment(ArmamentSlot.Augment, default)));

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(
            new LoadedContent<SyntheticContentCatalog>(catalog, [], TestHelpers.RealSources()));

        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.SpawnOffBoard && p.Location.Contains("zz_oob_colossal", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.OverlappingSpawnFootprint && p.Location.Contains("zz_overlap_colossal", StringComparison.Ordinal));
        Assert.Contains(report.Problems, p => p.Kind == ContentProblemKind.ValueOutOfRange && p.Location.Contains("zz_bad_countdown", StringComparison.Ordinal));
    }

    private static void AssertColossalBoardAndSnapshot(BattleSession session, UnitDefId colossalId)
    {
        Assert.Equal(9, session.Board.Columns);
        Assert.Equal(7, session.Board.Rows);
        Assert.True(session.Board.IsInStartingZone(Faction.Player, HexCoord.FromOffset(3, 3)));
        Assert.False(session.Board.IsInStartingZone(Faction.Player, HexCoord.FromOffset(4, 3)));
        Assert.True(session.Board.IsInStartingZone(Faction.Enemy, HexCoord.FromOffset(5, 3)));

        BattleSnapshot snapshot = session.GetSnapshot();
        UnitSnapshot boss = Assert.Single(snapshot.Battlefield.Units, u => u.Profile.DefId == colossalId);
        Assert.Equal(UnitFootprint.ColossalDiamond, boss.Footprint);
        Assert.Equal(4, boss.OccupiedHexes.Length);
        foreach (HexCoord hex in boss.OccupiedHexes)
        {
            Assert.Equal(boss.Id, snapshot.Battlefield.UnitAt(hex)?.Id);
        }

        HexCoord adjacentOpen = HexCoord.FromOffset(5, 3);
        Assert.DoesNotContain(adjacentOpen, boss.OccupiedHexes);
        Assert.Null(snapshot.Battlefield.UnitAt(adjacentOpen));
    }

    private static string PatchJsonForAct4Features(string dataCopy)
    {
        PatchEntry(Path.Combine(dataCopy, "units.json"), "obsidian_warden", unit => unit["footprint"] = "ColossalDiamond");
        PatchEntry(Path.Combine(dataCopy, "encounters.json"), "enc_03_obsidian_warden", enc =>
        {
            enc["boardLayout"] = "Colossal9x7";
            JsonArray spawns = enc["spawns"]!.AsArray();
            spawns[0]!["col"] = 6;
            spawns[0]!["row"] = 3;
            spawns[2]!["col"] = 8;
            spawns[2]!["row"] = 6;
            spawns[5]!["col"] = 8;
            spawns[5]!["row"] = 2;
        });

        string augmentsPath = Path.Combine(dataCopy, "augments.json");
        JsonArray augments = JsonNode.Parse(File.ReadAllText(augmentsPath))!.AsArray();
        JsonObject target = augments.Select(node => node!.AsObject()).First(node => node["eventKind"] is not null);
        target["afterActivations"] = 2;
        target["fireOnce"] = true;
        target["effects"] = JsonNode.Parse(
            """[{"kind":"targeted","targets":{"kind":"self"},"actions":[{"kind":"drainMana","amount":25},{"kind":"relocate","strategy":"DensestEnemyRow"},{"kind":"despawn"}]}]""");
        File.WriteAllText(augmentsPath, augments.ToJsonString());
        return target["id"]!.GetValue<string>();
    }

    private static void PatchEntry(string path, string id, Action<JsonObject> edit)
    {
        JsonArray entries = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
        JsonObject target = entries.Select(node => node!.AsObject()).First(node => node["id"]!.GetValue<string>() == id);
        edit(target);
        File.WriteAllText(path, entries.ToJsonString());
    }
}
