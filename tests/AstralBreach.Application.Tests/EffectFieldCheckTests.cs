using AstralBreach.Application.Ports;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs;

namespace AstralBreach.Application.Tests;

/// <summary>
/// Every check the effect reader makes, one row each: the row's part breaks exactly one rule, which must be
/// reported once at the part's field, and the list holding the part must load no steps. Then two defects in one
/// object, each reported.
/// </summary>
public sealed class EffectFieldCheckTests
{
    private const ContentProblemKind Range = ContentProblemKind.EffectValueOutOfRange;
    private const ContentProblemKind WrongType = ContentProblemKind.WrongEffectFieldType;
    private const ContentProblemKind Unknown = ContentProblemKind.UnknownField;
    private const ContentProblemKind TooFew = ContentProblemKind.TooFewEntries;
    private const string NoneOfOne = "0, under the minimum of 1";
    private const string Flat = """{ "kind": "flat", "value": 1 }""";
    private const string Here = """{ "firstOf": ["SourceHex"] }""";

    /// <summary>Where a row's part sits in the step the test wraps it in.</summary>
    public enum Part
    {
        Step,
        Selector,
        Action,
        Amount,
        Rider
    }

    [Theory]
    // Each range a step's numbers must lie in.
    [InlineData(Part.Step, """{ "kind": "bankEnergy", "energy": 0 }""", "Energy", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "drawCards", "cards": 0 }""", "Cards", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "grantEnergy", "energy": 0 }""", "Energy", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "gainStars", "stars": 0 }""", "Stars", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "gainConduit", "conduit": 0 }""", "Conduit", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "shiftPolarity", "bonusConduit": -1 }""", "BonusConduit", Range, "-1")]
    [InlineData(Part.Step, """{ "kind": "payCommanderHealth", "health": 0 }""", "Health", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "summon", "unit": "u", "count": 0, "at": """ + Here + " }", "Count", Range, "0")]
    [InlineData(Part.Step, """{ "kind": "forgeConstruct", "construct": "u", "attackBonus": -1, "maxHpBonus": 0, "shieldBonus": 0 }""", "AttackBonus", Range, "-1")]
    [InlineData(Part.Step, """{ "kind": "forgeConstruct", "construct": "u", "attackBonus": 0, "maxHpBonus": -1, "shieldBonus": 0 }""", "MaxHpBonus", Range, "-1")]
    [InlineData(Part.Step, """{ "kind": "forgeConstruct", "construct": "u", "attackBonus": 0, "maxHpBonus": 0, "shieldBonus": -1 }""", "ShieldBonus", Range, "-1")]
    [InlineData(Part.Selector, """{ "kind": "withinRadius", "side": "Enemies", "center": """ + Here + """, "radius": 0 }""", "Radius", Range, "0")]
    [InlineData(Part.Selector, """{ "kind": "hexLine", "side": "Enemies", "reach": 0 }""", "Reach", Range, "0")]
    // Each range an action's numbers must lie in, the execute threshold's bounds among them.
    [InlineData(Part.Action, """{ "kind": "applyStatus", "status": "Stasis", "stacks": 0 }""", "Stacks", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "drainMana", "amount": 0 }""", "Amount", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "grantMana", "mana": 0 }""", "Mana", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "relocate", "strategy": "TargetHex" }""", "Destination", ContentProblemKind.MissingEffectField, "")]
    [InlineData(Part.Action, """{ "kind": "relocate", "strategy": "DensestEnemyRow", "destination": """ + Here + " }", "Destination", Unknown, "destination")]
    [InlineData(Part.Action, """{ "kind": "relocate", "strategy": "sideways" }""", "Strategy", WrongType, "\"sideways\"")]
    [InlineData(Part.Action, """{ "kind": "execute", "healthThreshold": -0.1 }""", "HealthThreshold", Range, "-0.1")]
    [InlineData(Part.Action, """{ "kind": "execute", "healthThreshold": 1.5 }""", "HealthThreshold", Range, "1.5")]
    [InlineData(Part.Action, """{ "kind": "burstBlight", "damagePerStack": 0, "damageType": "Flux" }""", "DamagePerStack", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "detonateBlight", "damagePerStack": 0, "damageType": "Flux", "splashRadius": 0 }""", "DamagePerStack", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "detonateBlight", "damagePerStack": 1, "damageType": "Flux", "splashRadius": -1 }""", "SplashRadius", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "detonatePlasmaBurn", "damagePerStack": 0, "conduitPerBonusDamage": 1, "damageType": "Flux", "splashRadius": 0 }""", "DamagePerStack", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "detonatePlasmaBurn", "damagePerStack": 1, "conduitPerBonusDamage": 0, "damageType": "Flux", "splashRadius": 0 }""", "ConduitPerBonusDamage", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "detonatePlasmaBurn", "damagePerStack": 1, "conduitPerBonusDamage": 1, "damageType": "Flux", "splashRadius": -1 }""", "SplashRadius", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "shieldBash", "baseDamage": -1, "shieldRatio": 1.0, "damageType": "Kinetic" }""", "BaseDamage", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "swap", "shield": """ + Flat + """, "attackBonus": -1 }""", "AttackBonus", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "sacrifice", "commanderHeal": -1, "burstDamageType": "True", "burstDamage": """ + Flat + " }", "CommanderHeal", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": """ + Here + """, "distance": 0 }""", "Distance", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "knockback", "awayFrom": """ + Here + """, "distance": 0, "collisionDamage": """ + Flat + " }", "Distance", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "knockback", "awayFrom": """ + Here + """, "distance": 1, "collisionDamage": """ + Flat + """, "collisionStatus": { "status": "Stasis", "stacks": 0 } }""", "CollisionStatus.Stacks", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "dashAndCleave", "dashDistance": 0, "cleaveRadius": 1, "damageType": "Kinetic", "damage": """ + Flat + """, "knockbackDistance": 1 }""", "DashDistance", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "dashAndCleave", "dashDistance": 1, "cleaveRadius": 0, "damageType": "Kinetic", "damage": """ + Flat + """, "knockbackDistance": 1 }""", "CleaveRadius", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "dashAndCleave", "dashDistance": 1, "cleaveRadius": 1, "damageType": "Kinetic", "damage": """ + Flat + """, "knockbackDistance": 0 }""", "KnockbackDistance", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "siphonMana", "manaDrained": 0, "minimumGrant": 0, "recipients": 1, "recipientsNear": """ + Here + " }", "ManaDrained", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "siphonMana", "manaDrained": 1, "minimumGrant": 0, "recipients": 0, "recipientsNear": """ + Here + " }", "Recipients", Range, "0")]
    [InlineData(Part.Action, """{ "kind": "buff", "modifier": { "attack": -1 } }""", "Modifier.Attack", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "buff", "modifier": { } }""", "Modifier", Range, "{ }")]
    [InlineData(Part.Action, """{ "kind": "buff", "modifier": { "attack": 0, "haste": 0.0 } }""", "Modifier", Range, """{ "attack": 0, "haste": 0.0 }""")]
    // Each range an amount's or a rider's numbers must lie in; a ratio may not be negative, nor too large for a double.
    [InlineData(Part.Amount, """{ "kind": "flat", "value": -1 }""", "Value", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "fluxScaled", "base": -1, "fluxRatio": 0.5 }""", "Base", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "perX", "perX": -1, "fluxRatio": 0.5 }""", "PerX", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "half", "of": """ + Flat + """, "atLeast": -1 }""", "AtLeast", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "plusPerConduit", "base": """ + Flat + """, "bonusPerConduit": -1 }""", "BonusPerConduit", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "plusPerStar", "base": """ + Flat + """, "bonusPerStar": -1 }""", "BonusPerStar", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "plusPerForge", "base": """ + Flat + """, "bonusPerForge": -1 }""", "BonusPerForge", Range, "-1")]
    [InlineData(Part.Amount, """{ "kind": "plusPerTargetStatus", "base": """ + Flat + """, "status": "Blight", "bonusPerStack": -1 }""", "BonusPerStack", Range, "-1")]
    [InlineData(Part.Rider, """{ "kind": "rewardOnKill", "energy": -1, "cards": 0 }""", "Energy", Range, "-1")]
    [InlineData(Part.Rider, """{ "kind": "rewardOnKill", "energy": 0, "cards": -1 }""", "Cards", Range, "-1")]
    [InlineData(Part.Rider, """{ "kind": "shiftPolarityAfter", "bonusConduit": -1 }""", "BonusConduit", Range, "-1")]
    [InlineData(Part.Rider, """{ "kind": "statusOnHit", "status": "Stasis", "stacks": 0 }""", "Stacks", Range, "0")]
    [InlineData(Part.Amount, """{ "kind": "fluxScaled", "base": 1, "fluxRatio": -0.5 }""", "FluxRatio", Range, "-0.5")]
    [InlineData(Part.Amount, """{ "kind": "perX", "perX": 1, "fluxRatio": -0.5 }""", "FluxRatio", Range, "-0.5")]
    [InlineData(Part.Amount, """{ "kind": "fluxScaled", "base": 1, "fluxRatio": 1e400 }""", "FluxRatio", Range, "1e400")]
    [InlineData(Part.Action, """{ "kind": "shieldBash", "baseDamage": 0, "shieldRatio": -0.5, "damageType": "Kinetic" }""", "ShieldRatio", Range, "-0.5")]
    [InlineData(Part.Action, """{ "kind": "siphonMana", "manaDrained": 1, "minimumGrant": -0.5, "recipients": 1, "recipientsNear": """ + Here + " }", "MinimumGrant", Range, "-0.5")]
    // Enum names are exact: no other case, no numbers, not even as text.
    [InlineData(Part.Action, """{ "kind": "applyStatus", "status": "stasis", "stacks": 1 }""", "Status", WrongType, "\"stasis\"")]
    [InlineData(Part.Action, """{ "kind": "applyStatus", "status": "2", "stacks": 1 }""", "Status", WrongType, "\"2\"")]
    [InlineData(Part.Action, """{ "kind": "applyStatus", "status": 2, "stacks": 1 }""", "Status", WrongType, "2")]
    [InlineData(Part.Action, """{ "kind": "damage", "damageType": "flux", "amount": """ + Flat + " }", "DamageType", WrongType, "\"flux\"")]
    [InlineData(Part.Action, """{ "kind": "buffStat", "stat": "attack", "amount": """ + Flat + " }", "Stat", WrongType, "\"attack\"")]
    [InlineData(Part.Selector, """{ "kind": "all", "side": "enemies" }""", "Side", WrongType, "\"enemies\"")]
    [InlineData(Part.Selector, """{ "kind": "all", "side": "1" }""", "Side", WrongType, "\"1\"")]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["sourceHex"] }, "distance": 1 }""", "Toward.FirstOf[0]", WrongType, "\"sourceHex\"")]
    [InlineData(Part.Step, """{ "kind": "DrawCards", "cards": 1 }""", "Kind", ContentProblemKind.UnknownEffectKind, "DrawCards")]
    // Empty lists, where a list must hold something.
    [InlineData(Part.Step, """{ "kind": "targeted", "targets": { "kind": "self" }, "actions": [] }""", "Actions", TooFew, NoneOfOne)]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": [] }, "distance": 1 }""", "Toward.FirstOf", TooFew, NoneOfOne)]
    // The fallback hex must lie within the largest supported battlefield layout (11 columns by 8 rows).
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "fallback": { "col": -1, "row": 0 } }, "distance": 1 }""", "Toward.Fallback.Col", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "fallback": { "col": 11, "row": 0 } }, "distance": 1 }""", "Toward.Fallback.Col", Range, "11")]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "fallback": { "col": 0, "row": -1 } }, "distance": 1 }""", "Toward.Fallback.Row", Range, "-1")]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "fallback": { "col": 0, "row": 8 } }, "distance": 1 }""", "Toward.Fallback.Row", Range, "8")]
    // Empty text names nothing: a kind or a unit ID that is empty or only spaces.
    [InlineData(Part.Step, """{ "kind": "" }""", "Kind", Range, "\"\"")]
    [InlineData(Part.Amount, """{ "kind": "  ", "value": 1 }""", "Kind", Range, "\"  \"")]
    [InlineData(Part.Step, """{ "kind": "summon", "unit": "", "count": 1, "at": """ + Here + " }", "Unit", Range, "\"\"")]
    [InlineData(Part.Step, """{ "kind": "summon", "unit": "  ", "count": 1, "at": """ + Here + " }", "Unit", Range, "\"  \"")]
    [InlineData(Part.Step, """{ "kind": "forgeConstruct", "attackBonus": 0, "maxHpBonus": 0, "shieldBonus": 0 }""", "Construct", ContentProblemKind.MissingEffectField, "")]
    [InlineData(Part.Step, """{ "kind": "forgeConstruct", "construct": 7, "attackBonus": 0, "maxHpBonus": 0, "shieldBonus": 0 }""", "Construct", WrongType, "7")]
    // A field given twice, a field the kind lacks, and a value of the wrong JSON type, a whole number too large among them.
    [InlineData(Part.Step, """{ "kind": "drawCards", "cards": 1, "cards": 2 }""", "Cards", ContentProblemKind.DuplicateEffectField, "cards")]
    [InlineData(Part.Amount, """{ "kind": "flat", "value": 1, "value": 1 }""", "Value", ContentProblemKind.DuplicateEffectField, "value")]
    [InlineData(Part.Step, """{ "kind": "drawCards", "cards": 1, "count": 2 }""", "Count", Unknown, "count")]
    [InlineData(Part.Step, """{ "kind": "drawCards", "cards": 1.5 }""", "Cards", WrongType, "1.5")]
    [InlineData(Part.Step, """{ "kind": "drawCards", "cards": 3000000000 }""", "Cards", WrongType, "3000000000")]
    [InlineData(Part.Action, """{ "kind": "heal", "amount": 5 }""", "Amount", WrongType, "5")]
    // A field a nested object lacks, at any depth: the hex point, its fallback, a collision status.
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "near": 1 }, "distance": 1 }""", "Toward.Near", Unknown, "near")]
    [InlineData(Part.Action, """{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "fallback": { "col": 0, "row": 0, "layer": 1 } }, "distance": 1 }""", "Toward.Fallback.Layer", Unknown, "layer")]
    [InlineData(Part.Action, """{ "kind": "knockback", "awayFrom": """ + Here + """, "distance": 1, "collisionDamage": """ + Flat + """, "collisionStatus": { "status": "Stasis", "stacks": 1, "chance": 1 } }""", "CollisionStatus.Chance", Unknown, "chance")]
    // An object whose kind is unknown, missing or not text has no known fields, so none is also reported unknown.
    [InlineData(Part.Action, """{ "kind": "yank", "distance": 1 }""", "Kind", ContentProblemKind.UnknownEffectKind, "yank")]
    [InlineData(Part.Step, """{ "cards": 1 }""", "Kind", ContentProblemKind.MissingEffectField, "")]
    [InlineData(Part.Selector, """{ "kind": 3, "radius": 1 }""", "Kind", WrongType, "3")]
    public void EachRuleIsReportedOnceAtItsFieldAndItsListLoadsNoSteps(Part part, string json, string field, ContentProblemKind kind, string value)
    {
        (LoadedContent<JsonContentCatalog> content, string cardId) = ContentEdits.LoadWithOrderEffects($"[{Wrapped(part, json)}]");

        string at = $"cards.json: Cards[{cardId}].OrderEffects[0]{PathTo(part)}.{field}";
        Assert.Equal([new ContentProblem(kind, at, value)], content.Problems);
        Assert.Empty(content.Catalog.GetCard(new CardDefId(cardId)).Play.OrderEffects!);
    }

    /// <summary>
    /// Two defects in one object of a known kind are two problems: a field it does not have is reported beside a
    /// value of the wrong type, and a required field misspelled is both missing and unknown, as on a unit or a card.
    /// A modifier's only stat misspelled is unknown and leaves the modifier changing nothing, so it is both too.
    /// And a field a step lacks is reported beside its selector's unknown kind, though the selector's own fields,
    /// which no kind gives a meaning, are not.
    /// </summary>
    [Theory]
    [InlineData("""{ "kind": "drawCards", "cards": "two", "colour": 1 }""", WrongType, "Cards", "\"two\"", "Colour", "colour")]
    [InlineData("""{ "kind": "drawCards", "card": 1 }""", ContentProblemKind.MissingEffectField, "Cards", "", "Card", "card")]
    [InlineData("""{ "kind": "targeted", "targets": { "kind": "self" }, "actions": [{ "kind": "buff", "modifier": { "atack": 3 } }] }""",
        Range, "Actions[0].Modifier", """{ "atack": 3 }""", "Actions[0].Modifier.Atack", "atack")]
    [InlineData("""{ "kind": "targeted", "targets": { "kind": "nowhere", "radius": 1 }, "actions": [{ "kind": "cleanse" }], "bogus": 1 }""",
        ContentProblemKind.UnknownEffectKind, "Targets.Kind", "nowhere", "Bogus", "bogus")]
    public void AFieldTheKindLacksIsReportedBesideAnotherProblem(string step, ContentProblemKind kind, string field, string value, string unknownField, string unknownKey)
    {
        (LoadedContent<JsonContentCatalog> content, string cardId) = ContentEdits.LoadWithOrderEffects($"[{step}]");

        string at = $"cards.json: Cards[{cardId}].OrderEffects[0]";
        Assert.Equal(
            [new ContentProblem(kind, $"{at}.{field}", value), new ContentProblem(Unknown, $"{at}.{unknownField}", unknownKey)],
            content.Problems);
        Assert.Empty(content.Catalog.GetCard(new CardDefId(cardId)).Play.OrderEffects!);
    }

    [Theory]
    [InlineData("""{ "kind": "execute", "healthThreshold": 0 }""")]
    [InlineData("""{ "kind": "execute", "healthThreshold": 1 }""")]
    [InlineData("""{ "kind": "pull", "toward": { "firstOf": ["SourceHex"], "fallback": { "col": 6, "row": 5 } }, "distance": 1 }""")]
    [InlineData("""{ "kind": "buff", "modifier": { "haste": 0.01 } }""")]
    public void EachRangeIncludesItsBounds(string action)
    {
        (LoadedContent<JsonContentCatalog> content, string cardId) = ContentEdits.LoadWithOrderEffects($"[{Wrapped(Part.Action, action)}]");

        Assert.Empty(content.Problems);
        Assert.Single(content.Catalog.GetCard(new CardDefId(cardId)).Play.OrderEffects!);
    }

    private static string Wrapped(Part part, string json) => part switch
    {
        Part.Step => json,
        Part.Selector => $$"""{ "kind": "targeted", "targets": {{json}}, "actions": [{ "kind": "cleanse" }] }""",
        Part.Action => $$"""{ "kind": "targeted", "targets": { "kind": "self" }, "actions": [{{json}}] }""",
        Part.Amount => $$"""{ "kind": "targeted", "targets": { "kind": "self" }, "actions": [{ "kind": "heal", "amount": {{json}} }] }""",
        Part.Rider => $$"""{ "kind": "targeted", "targets": { "kind": "self" }, "actions": [{ "kind": "cleanse" }], "riders": [{{json}}] }""",
        _ => throw new ArgumentOutOfRangeException(nameof(part), part, null)
    };

    private static string PathTo(Part part) => part switch
    {
        Part.Step => string.Empty,
        Part.Selector => ".Targets",
        Part.Action => ".Actions[0]",
        Part.Amount => ".Actions[0].Amount",
        Part.Rider => ".Riders[0]",
        _ => throw new ArgumentOutOfRangeException(nameof(part), part, null)
    };
}
