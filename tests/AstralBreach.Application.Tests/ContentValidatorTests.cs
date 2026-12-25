using System.Text.Json.Nodes;
using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Content.Effects;
using AstralBreach.Domain.Content.Effects.Actions;
using AstralBreach.Domain.Content.Effects.Amounts;
using AstralBreach.Domain.Content.Effects.Targeting;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs;
using AstralBreach.TestSupport;

namespace AstralBreach.Application.Tests;

public sealed class ContentValidatorTests
{
    private static readonly ContentProblem LoadProblem =
        new(ContentProblemKind.UnknownEffectKind, "cards.json: Cards[zz_loaded].OrderEffects[0].Kind", "teleport");
    private const int EffectAmount = 3;
    private const int EnergyCost = 1;
    private const string SmallDeckCommanderId = "zz_small_deck";

    [Fact]
    public void RealContentHasNoProblems()
    {
        ContentValidationReport report =
            ContentValidator.CreateDefault().Validate(JsonContentCatalog.LoadFromDirectory(ShippedContent.DataDirectory));

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Problems));
    }

    [Fact]
    public void BrokenCatalogReportsEveryProblemWithItsFileOwnerAndField()
    {
        EditableContentCatalog catalog = BuildBrokenCatalog(out UnitDefId aliasedUnitId);

        ContentValidationReport report = Validate(catalog, LoadProblem);

        ContentProblem[] expected =
        [
            LoadProblem,
            new(ContentProblemKind.KeyMismatch, "units.json: Units[zz_alias]", aliasedUnitId.Value),
            new(ContentProblemKind.DanglingReference, "augments.json: Augments[zz_broken_trigger].Effects[0].Unit", "zz_missing_unit"),
            new(ContentProblemKind.ScopeWithoutActor, "augments.json: Augments[zz_unscopable_trigger].Scope", nameof(TriggerScope.Owner)),
            new(ContentProblemKind.UnsupportedEffectKind, "cards.json: Cards[zz_broken_order].OrderEffects[1]", nameof(UnsupportedStep)),
            new(ContentProblemKind.UnsupportedEffectKind, "cards.json: Cards[zz_broken_order].OrderEffects[2].Actions[0]", nameof(UnsupportedAction)),
            new(ContentProblemKind.MissingEffectField, "cards.json: Cards[zz_effectless_order].OrderEffects", string.Empty),
            new(ContentProblemKind.MissingReference, "cards.json: Cards[zz_unit_card].DeployUnitDefId", string.Empty),
            new(ContentProblemKind.OrderEffectsOnNonOrderCard, "cards.json: Cards[zz_unit_with_orders].OrderEffects", nameof(CardType.Unit)),
            new(ContentProblemKind.DanglingReference, "encounters.json: Encounters[zz_broken_encounter].Spawns[0].UnitDefId", "zz_ghost")
        ];
        Assert.Equal(expected, report.Problems);
    }

    [Fact]
    public void ANegativePrintedEnergyOrEmberCostIsReported()
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        catalog.Put(new CardDefinition(
            new CardDefId("zz_negative_energy"),
            "Energy Refund",
            string.Empty,
            FactionTag.Neutral,
            new CardCost(Energy: -1),
            new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: [Strike()]))
        {
            ArtKind = CardArtKind.OrderStrike
        });
        catalog.Put(new CardDefinition(
            new CardDefId("zz_negative_stars"),
            "Star Refund",
            string.Empty,
            FactionTag.Neutral,
            new CardCost(EnergyCost, Ember: -2),
            new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: [Strike()]))
        {
            ArtKind = CardArtKind.OrderStrike
        });

        ContentValidationReport report = Validate(catalog);

        ContentProblem[] expected =
        [
            new(ContentProblemKind.NegativeCost, "cards.json: Cards[zz_negative_energy].EnergyCost", "-1"),
            new(ContentProblemKind.NegativeCost, "cards.json: Cards[zz_negative_stars].EmberCost", "-2")
        ];
        Assert.Equal(expected, report.Problems);
    }

    [Fact]
    public void AStarterDeckBelowTheLeastRunDeckIsReportedNamingTheMinimum()
    {
        EditableContentCatalog catalog = CatalogWithStarterDeckOf(RunDeck.MinimumSize - 1);

        ContentValidationReport report = Validate(catalog);

        ContentProblem problem = Assert.Single(report.Problems);
        Assert.Equal(new ContentProblem(ContentProblemKind.TooFewEntries, $"commanders.json: Commanders[{SmallDeckCommanderId}].StarterDeckCardIds",
            $"{RunDeck.MinimumSize - 1}, under the minimum of {RunDeck.MinimumSize}"), problem);
        Assert.Contains($"the minimum of {RunDeck.MinimumSize}", problem.ToString(), StringComparison.Ordinal);
    }

    [Fact]
    public void AStarterDeckOfExactlyTheLeastRunDeckPasses()
    {
        ContentValidationReport report = Validate(CatalogWithStarterDeckOf(RunDeck.MinimumSize));

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Problems));
    }

    [Fact]
    public void ACatalogWithNoCommandersIsReportedAndNeverHandedOut()
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        catalog.RetainCommanders(_ => false);
        var content = new LoadedContent<EditableContentCatalog>(catalog, [], TestHelpers.RealSources());
        ContentValidator validator = ContentValidator.CreateDefault();
        var expected = new ContentProblem(ContentProblemKind.TooFewEntries, "commanders.json: Commanders", "0, under the minimum of 1");

        ContentValidationReport report = validator.Validate(content);
        ContentValidationException error = Assert.Throws<ContentValidationException>(() => validator.ValidCatalog(content));

        Assert.Equal([expected], report.Problems);
        Assert.Equal([expected], error.Problems);
    }

    [Fact]
    public void ACatalogWithOneCommanderPasses()
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        CommanderDefId first = catalog.Commanders.Keys.OrderBy(id => id.Value, StringComparer.Ordinal).First();
        catalog.RetainCommanders(commander => commander.Id == first);
        var content = new LoadedContent<EditableContentCatalog>(catalog, [], TestHelpers.RealSources());
        ContentValidator validator = ContentValidator.CreateDefault();

        ContentValidationReport report = validator.Validate(content);
        EditableContentCatalog valid = validator.ValidCatalog(content);

        Assert.True(report.IsValid, string.Join(Environment.NewLine, report.Problems));
        Assert.Same(catalog, valid);
    }

    /// <summary>
    /// A load problem hides no check: what the checks find at the place the loader reported, or under it, is
    /// reported after it. Only a check at a field the loader found missing, blank or unreadable stays quiet, since it
    /// would see the loader's own defect again.
    /// </summary>
    [Theory]
    [InlineData("cards.json: Cards[zz_broken_order].OrderEffects")]
    [InlineData("cards.json: Cards[zz_broken_order].OrderEffects[1]")]
    [InlineData("cards.json: Cards[zz_broken_order].OrderEffects[2].Actions[0]")]
    public void ALoadProblemHidesNoCheckAtOrUnderItsPlace(string loadedAt)
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        catalog.Put(Order("zz_broken_order", [Strike(), new UnsupportedStep(), new TargetedStep(new SelfSelector(), [new UnsupportedAction()], [])]));
        var loaded = new ContentProblem(ContentProblemKind.UnknownEffectKind, loadedAt, "teleport");

        ContentValidationReport report = Validate(catalog, loaded);

        Assert.Equal(loaded, report.Problems[0]);
        Assert.Equal(2, report.Problems.Count(problem => problem.Kind == ContentProblemKind.UnsupportedEffectKind));
    }

    /// <summary>A damaged file never yields a catalog: the one way to a loaded catalog refuses content with a load problem.</summary>
    [Fact]
    public void ADamagedFileNeverYieldsACatalog()
    {
        (LoadedContent<JsonContentCatalog> content, _) = ContentEdits.LoadWithOrderEffects("""[{ "kind": "teleport" }]""");

        ContentValidationException error =
            Assert.Throws<ContentValidationException>(() => ContentValidator.CreateDefault().ValidCatalog(content));

        Assert.Equal(content.Problems, error.Problems);
    }

    [Fact]
    public void ACatalogThatFailsACheckIsNeverHandedOut()
    {
        var content = new LoadedContent<EditableContentCatalog>(BuildBrokenCatalog(out _), [], TestHelpers.RealSources());

        Assert.Throws<ContentValidationException>(() => ContentValidator.CreateDefault().ValidCatalog(content));
    }

    [Fact]
    public void ThrowIfInvalidListsEveryProblemInTheMessage()
    {
        ContentValidationReport report = Validate(BuildBrokenCatalog(out _), LoadProblem);

        ContentValidationException error = Assert.Throws<ContentValidationException>(report.ThrowIfInvalid);

        Assert.Equal(report.Problems, error.Problems);
        foreach (ContentProblem problem in report.Problems)
        {
            Assert.Contains(problem.ToString(), error.Message, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void LoadingAFileWithADuplicateIdThrowsNamingFileAndId()
    {
        string duplicateId = string.Empty;

        InvalidDataException error = Assert.Throws<InvalidDataException>(() => LoadEditedContent("relics.json", relics =>
        {
            JsonNode duplicate = relics[0]!.DeepClone();
            duplicateId = duplicate["id"]!.GetValue<string>();
            relics.Add(duplicate);
        }));

        Assert.Contains($"'{duplicateId}'", error.Message, StringComparison.Ordinal);
        Assert.Contains("relics.json", error.Message, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void LoadingAFileWithABlankIdThrowsNamingTheFile(string blankId)
    {
        InvalidDataException error = Assert.Throws<InvalidDataException>(
            () => LoadEditedContent("relics.json", relics => relics[0]!["id"] = blankId));

        Assert.Contains("Blank id", error.Message, StringComparison.Ordinal);
        Assert.Contains("relics.json", error.Message, StringComparison.Ordinal);
    }

    /// <summary>
    /// A spawn lies on the board every battle is fought on: a hex one step past any edge is reported with its
    /// column and row, and the board's corners are not.
    /// </summary>
    [Theory]
    [InlineData(-1, 0, true)]
    [InlineData(BattlefieldGrid.DefaultColumns, 0, true)]
    [InlineData(0, -1, true)]
    [InlineData(0, BattlefieldGrid.DefaultRows, true)]
    [InlineData(0, 0, false)]
    [InlineData(BattlefieldGrid.DefaultColumns - 1, BattlefieldGrid.DefaultRows - 1, false)]
    public void ASpawnOffTheBoardIsReportedAtTheSpawn(int col, int row, bool offBoard)
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        UnitDefId someUnit = catalog.Units.Keys.OrderBy(id => id.Value, StringComparer.Ordinal).First();
        catalog.Put(new EncounterDefinition(new EncounterDefId("zz_edge_encounter"), "Edge Ambush", [new EnemySpawnSpec(someUnit, 1, 1, StartingTier: PromotionTiers.Base), new EnemySpawnSpec(someUnit, col, row, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6));

        ContentValidationReport report = Validate(catalog);

        ContentProblem[] expected = offBoard
            ? [new(ContentProblemKind.SpawnOffBoard, "encounters.json: Encounters[zz_edge_encounter].Spawns[1]", FormattableString.Invariant($"{col}, {row}"))]
            : [];
        Assert.Equal(expected, report.Problems);
    }

    // Validates the catalog as if the real files had loaded it, with the given load problems.
    private static ContentValidationReport Validate(EditableContentCatalog catalog, params ContentProblem[] loadProblems) =>
        ContentValidator.CreateDefault().Validate(
            new LoadedContent<EditableContentCatalog>(catalog, loadProblems, TestHelpers.RealSources()));

    // Starts from the valid real content so the only problems are the ones injected here.
    private static EditableContentCatalog BuildBrokenCatalog(out UnitDefId aliasedUnitId)
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        UnitDefinition someUnit = catalog.Units.Values.OrderBy(u => u.Id.Value, StringComparer.Ordinal).First();
        aliasedUnitId = someUnit.Id;

        catalog.PutUnderKey(new UnitDefId("zz_alias"), someUnit);
        catalog.Put(Trigger("zz_broken_trigger", DomainEventKinds.For<UnitDiedEvent>(), TriggerScope.Any,
            new SummonStep(new UnitDefId("zz_missing_unit"), 1, new HexPoint([HexAnchor.SourceHex], null))));
        catalog.Put(Trigger("zz_unscopable_trigger", DomainEventKinds.For<PulseStartedEvent>(), TriggerScope.Owner, Strike()));
        catalog.Put(Order("zz_broken_order", [Strike(), new UnsupportedStep(), new TargetedStep(new SelfSelector(), [new UnsupportedAction()], [])]));
        catalog.Put(Order("zz_effectless_order", null));
        catalog.Put(new CardDefinition(
            new CardDefId("zz_unit_card"),
            "Unitless Unit",
            string.Empty,
            FactionTag.Neutral,
            new CardCost(EnergyCost),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex)));
        catalog.Put(new CardDefinition(
            new CardDefId("zz_unit_with_orders"),
            "Ordering Unit",
            string.Empty,
            FactionTag.Neutral,
            new CardCost(EnergyCost),
            new CardPlay(CardType.Unit, CardTargetRule.DeployOrPromoteHex, someUnit.Id, OrderEffects: [Strike()])));
        catalog.Put(new EncounterDefinition(new EncounterDefId("zz_broken_encounter"), "Ghost Ambush", [new EnemySpawnSpec(new UnitDefId("zz_ghost"), 0, 0, StartingTier: PromotionTiers.Base)], BattlefieldLayout.Standard7x6));
        return catalog;
    }

    /// <summary>The real content plus one commander, copied from a real one, whose starter deck holds <paramref name="cardCount"/> real cards.</summary>
    private static EditableContentCatalog CatalogWithStarterDeckOf(int cardCount)
    {
        EditableContentCatalog catalog = EditableContentCatalog.CopyOf(ShippedContent.Catalog);
        CommanderDefinition model = catalog.Commanders.Values.OrderBy(c => c.Id.Value, StringComparer.Ordinal).First();
        catalog.Put(model with
        {
            Id = new CommanderDefId(SmallDeckCommanderId),
            RosterOrder = catalog.Commanders.Count,
            StartingKit = model.StartingKit with { DeckCardIds = [.. model.StartingKit.DeckCardIds.Take(cardCount)] }
        });
        return catalog;
    }

    private static TargetedStep Strike() =>
        new(new PrimaryTargetSelector(), [new DamageAction(DamageType.Flux, new FlatAmount(EffectAmount))], []);

    private static CardDefinition Order(string id, IReadOnlyList<EffectStep>? effects) =>
        new(new CardDefId(id), id, string.Empty, FactionTag.Neutral, new CardCost(EnergyCost), new CardPlay(CardType.Order, CardTargetRule.None, OrderEffects: effects))
        {
            ArtKind = CardArtKind.OrderStrike
        };

    private static TriggerDefinition Trigger(string id, DomainEventKind eventKind, TriggerScope scope, EffectStep effect) =>
        new(
            new AugmentDefId(id),
            id,
            string.Empty,
            new TriggerReaction(
                eventKind,
                TriggerPriority.Augment,
                scope,
                Effects: [effect],
                AfterActivations: 1,
                FireOnce: false),
            new TriggerAttachment());

    /// <summary>Loads a copy of the real content with <paramref name="edit"/> applied to the entries of one file.</summary>
    private static LoadedContent<JsonContentCatalog> LoadEditedContent(string fileName, Action<JsonArray> edit)
    {
        string dataCopy = TestHelpers.CopyDataDirectory();
        try
        {
            string path = Path.Combine(dataCopy, fileName);
            JsonArray entries = JsonNode.Parse(File.ReadAllText(path))!.AsArray();
            edit(entries);
            File.WriteAllText(path, entries.ToJsonString());
            return JsonContentCatalog.LoadFromDirectory(dataCopy);
        }
        finally
        {
            Directory.Delete(dataCopy, recursive: true);
        }
    }

    // A kind of step no effect executor has a rule for.
    private sealed record UnsupportedStep : EffectStep;

    // A kind of action no effect executor has a rule for, which a check must find inside a supported step.
    private sealed record UnsupportedAction : UnitAction;
}
