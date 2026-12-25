using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

public sealed class EffectJsonLoadingTests
{
    private const string BrokenEffects = """
        [
          { "kind": "teleport" },
          { "kind": "drawCards", "cards": 1, "amount": 2 },
          { "kind": "drawCards" },
          { "kind": "drawCards", "cards": "two" },
          { "kind": "drawCards", "cards": 0 },
          {
            "kind": "targeted",
            "targets": { "kind": "withinRadius", "side": "Foes", "center": { "firstOf": ["TargetHex"] }, "radius": 0 },
            "actions": [{ "kind": "damage", "damageType": "Flux", "amount": { "kind": "flat", "value": 5 } }]
          },
          { "kind": "DrawCards", "cards": 1 },
          3,
          { "kind": "drawCards", "cards": 2 }
        ]
        """;

    [Fact]
    public void EveryEffectDefectIsReportedAtItsFieldAndTheListLoadsNoSteps()
    {
        (LoadedContent<JsonContentCatalog> content, string cardId) = ContentEdits.LoadWithOrderEffects(BrokenEffects);

        string at = $"cards.json: Cards[{cardId}].OrderEffects";
        ContentProblem[] expected =
        [
            new(ContentProblemKind.UnknownEffectKind, $"{at}[0].Kind", "teleport"),
            new(ContentProblemKind.UnknownField, $"{at}[1].Amount", "amount"),
            new(ContentProblemKind.MissingEffectField, $"{at}[2].Cards", string.Empty),
            new(ContentProblemKind.WrongEffectFieldType, $"{at}[3].Cards", "\"two\""),
            new(ContentProblemKind.EffectValueOutOfRange, $"{at}[4].Cards", "0"),
            new(ContentProblemKind.WrongEffectFieldType, $"{at}[5].Targets.Side", "\"Foes\""),
            new(ContentProblemKind.EffectValueOutOfRange, $"{at}[5].Targets.Radius", "0"),
            new(ContentProblemKind.UnknownEffectKind, $"{at}[6].Kind", "DrawCards"),
            new(ContentProblemKind.WrongEffectFieldType, $"{at}[7]", "3")
        ];
        Assert.Equal(expected, content.Problems);
        Assert.Empty(content.Catalog.GetCard(new CardDefId(cardId)).Play.OrderEffects!);
    }

    [Fact]
    public void LoadProblemsFailValidation()
    {
        (LoadedContent<JsonContentCatalog> content, string cardId) =
            ContentEdits.LoadWithOrderEffects("""[{ "kind": "gainEmbers", "embers": -1 }]""");

        ContentValidationReport report = ContentValidator.CreateDefault().Validate(content);

        ContentProblem expected =
            new(ContentProblemKind.EffectValueOutOfRange, $"cards.json: Cards[{cardId}].OrderEffects[0].Embers", "-1");
        Assert.Equal([expected], report.Problems);
    }

    [Fact]
    public void ProblemsNameTheFileEachSectionWasReadFrom()
    {
        IReadOnlyDictionary<string, string> sources = TestHelpers.RealSources();

        Assert.Equal("cards.json", sources[nameof(IContentCatalog.Cards)]);
        Assert.Equal("events.json", sources[nameof(IContentCatalog.AnomalyEvents)]);
        Assert.Equal("doctrines.json", sources[nameof(IContentCatalog.Doctrines)]);
        Assert.Equal(11, sources.Count);
    }
}
