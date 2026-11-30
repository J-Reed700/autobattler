using AstralBreach.Application.Ports;
using AstralBreach.Domain.Combat.Abilities.Effects;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Validation;

/// <summary>
/// Checks a loaded catalog before anything runs on it: every effect key has a handler, every trigger listens
/// for a real event kind, and every ID reference resolves. All problems come back in one report so a single
/// failed start lists everything that needs fixing.
/// </summary>
public sealed class ContentValidator
{
    private readonly IReadOnlySet<string> _registeredEffectKeys;
    private readonly IReadOnlySet<string> _knownEventKinds;

    public ContentValidator(IReadOnlySet<string> registeredEffectKeys, IReadOnlySet<string> knownEventKinds)
    {
        _registeredEffectKeys = registeredEffectKeys ?? throw new ArgumentNullException(nameof(registeredEffectKeys));
        _knownEventKinds = knownEventKinds ?? throw new ArgumentNullException(nameof(knownEventKinds));
    }

    /// <summary>Validates against the effect handlers every battle is built with and every declared event kind.</summary>
    public static ContentValidator CreateDefault() =>
        new(new AbilityEffectRegistry().RegisteredEffectKeys, DomainEventKinds.Discover());

    public ContentValidationReport Validate(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);

        var checks = new ContentChecks(catalog, _registeredEffectKeys, _knownEventKinds);
        CheckCatalogKeys(catalog, checks);
        CheckAugments(catalog, checks);
        CheckUnits(catalog, checks);
        CheckCards(catalog, checks);
        CheckRelics(catalog, checks);
        CheckEncounters(catalog, checks);
        CheckCommanders(catalog, checks);
        CheckGrantedAugments(catalog, checks);
        return checks.ToReport();
    }

    private static void CheckCatalogKeys(IContentCatalog catalog, ContentChecks checks)
    {
        checks.KeysMatchIds(nameof(catalog.Augments), catalog.Augments, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Units), catalog.Units, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Cards), catalog.Cards, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Relics), catalog.Relics, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Encounters), catalog.Encounters, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Commanders), catalog.Commanders, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Enchantments), catalog.Enchantments, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.AnomalyEvents), catalog.AnomalyEvents, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Items), catalog.Items, d => d.Id);
        checks.KeysMatchIds(nameof(catalog.Cosmetics), catalog.Cosmetics, d => d.Id);
    }

    private static void CheckAugments(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (TriggerDefinition augment in Ordered(catalog.Augments.Values, a => a.Id.Value))
        {
            string at = Location(nameof(catalog.Augments), augment.Id.Value);
            checks.EventKind(at, augment);
            checks.Effects($"{at}.Effects", augment.Effects);
        }
    }

    private static void CheckUnits(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (UnitDefinition unit in Ordered(catalog.Units.Values, u => u.Id.Value))
        {
            string at = Location(nameof(catalog.Units), unit.Id.Value);
            if (unit.ActiveAbility is not null)
            {
                checks.Effects($"{at}.ActiveAbility.Effects", unit.ActiveAbility.Effects);
            }

            IReadOnlyList<TriggerDefinition> innateTriggers = unit.InnateTriggers ?? [];
            for (int i = 0; i < innateTriggers.Count; i++)
            {
                checks.Reference($"{at}.InnateTriggers[{i}]", innateTriggers[i].Id, catalog.Augments);
            }

            checks.OptionalReference($"{at}.Tier2UnlockTriggerId", unit.Tier2UnlockTriggerId, catalog.Augments);
        }
    }

    private static void CheckCards(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (CardDefinition card in Ordered(catalog.Cards.Values, c => c.Id.Value))
        {
            string at = Location(nameof(catalog.Cards), card.Id.Value);
            string deployAt = $"{at}.DeployUnitDefId";
            string augmentAt = $"{at}.AugmentDefId";
            checks.NotNegativeCost($"{at}.EnergyCost", card.EnergyCost);
            checks.NotNegativeCost($"{at}.StarCost", card.StarCost);

            // Unit and Banner cards deploy their unit and Augment cards attach their augment; without the
            // reference the card can never be played.
            if (card.CardType is CardType.Unit or CardType.Banner)
            {
                checks.RequiredReference(deployAt, card.DeployUnitDefId, catalog.Units);
            }
            else
            {
                checks.OptionalReference(deployAt, card.DeployUnitDefId, catalog.Units);
            }

            if (card.CardType == CardType.Augment)
            {
                checks.RequiredReference(augmentAt, card.AugmentDefId, catalog.Augments);
            }
            else
            {
                checks.OptionalReference(augmentAt, card.AugmentDefId, catalog.Augments);
            }

            checks.Effects($"{at}.OrderEffects", card.OrderEffects ?? []);
        }
    }

    private static void CheckRelics(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (RelicDefinition relic in Ordered(catalog.Relics.Values, r => r.Id.Value))
        {
            string at = Location(nameof(catalog.Relics), relic.Id.Value);
            checks.OptionalReference($"{at}.Trigger", relic.Trigger?.Id, catalog.Augments);
        }
    }

    private static void CheckEncounters(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (EncounterDefinition encounter in Ordered(catalog.Encounters.Values, e => e.Id.Value))
        {
            string at = Location(nameof(catalog.Encounters), encounter.Id.Value);
            for (int i = 0; i < encounter.Spawns.Count; i++)
            {
                checks.Reference($"{at}.Spawns[{i}].UnitDefId", encounter.Spawns[i].UnitDefId, catalog.Units);
            }
        }
    }

    private static void CheckCommanders(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (CommanderDefinition commander in Ordered(catalog.Commanders.Values, c => c.Id.Value))
        {
            string at = Location(nameof(catalog.Commanders), commander.Id.Value);
            checks.Reference($"{at}.UnitDefId", commander.UnitDefId, catalog.Units);
            checks.Reference($"{at}.StartingRelicId", commander.StartingRelicId, catalog.Relics);
            // A run's deck never drops below the minimum and restore refuses a save that does, so a smaller
            // starter deck would start runs whose first save cannot be loaded.
            checks.AtLeast($"{at}.StarterDeckCardIds", commander.StarterDeckCardIds.Count, RunAggregate.MinimumDeckSize);
            for (int i = 0; i < commander.StarterDeckCardIds.Count; i++)
            {
                checks.Reference($"{at}.StarterDeckCardIds[{i}]", commander.StarterDeckCardIds[i], catalog.Cards);
            }
        }
    }

    private static void CheckGrantedAugments(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (CardEnchantmentDefinition enchantment in Ordered(catalog.Enchantments.Values, e => e.Id.Value))
        {
            string at = Location(nameof(catalog.Enchantments), enchantment.Id.Value);
            checks.OptionalReference($"{at}.GrantedAugmentId", enchantment.GrantedAugmentId, catalog.Augments);
        }

        foreach (ItemDefinition item in Ordered(catalog.Items.Values, i => i.Id.Value))
        {
            string at = Location(nameof(catalog.Items), item.Id.Value);
            checks.OptionalReference($"{at}.GrantedAugmentId", item.GrantedAugmentId, catalog.Augments);
        }
    }

    // Problems are reported in ID order so the report reads the same regardless of catalog insertion order.
    private static IEnumerable<T> Ordered<T>(IEnumerable<T> definitions, Func<T, string> idOf) =>
        definitions.OrderBy(idOf, StringComparer.Ordinal);

    private static string Location(string section, string id) => $"{section}[{id}]";
}
