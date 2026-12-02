using AstralBreach.Application.Ports;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Validation;

/// <summary>
/// Checks a loaded catalog before anything runs on it: the source loaded cleanly, the effect executor has a rule
/// for every kind of effect part, every trigger listens for a real event kind, every ID reference resolves, and
/// every list holds what its owner needs to work. A definition that holds another definition rather than its ID,
/// such as a unit's innate triggers, had that reference resolved by the loader, which reports one that names
/// nothing. Doctrine triggers stay with doctrines: each encounter's doctrine has its one bearer, and nothing the
/// player can be given names a doctrine trigger. Each side's Swarm summon is a unit. All problems come back in one
/// report so a single failed start lists everything that needs fixing.
/// </summary>
public sealed class ContentValidator
{
    // An event is left by picking one of its choices, so one with none could never be left.
    private const int LeastEventChoices = 1;

    // A battle is won once no enemy is left to fight, so an encounter with none would be won before it began.
    private const int LeastSpawns = 1;

    // Pulses are counted from the battle's first; an enemy due by then is on the board when the battle starts.
    private const int FirstSpawnPulse = 1;

    private readonly IReadOnlySet<Type> _supportedEffectKinds;
    private readonly IReadOnlySet<string> _knownEventKinds;

    public ContentValidator(IReadOnlySet<Type> supportedEffectKinds, IReadOnlySet<string> knownEventKinds)
    {
        _supportedEffectKinds = supportedEffectKinds ?? throw new ArgumentNullException(nameof(supportedEffectKinds));
        _knownEventKinds = knownEventKinds ?? throw new ArgumentNullException(nameof(knownEventKinds));
    }

    /// <summary>Validates against the effect executor every battle is built with and every declared event kind.</summary>
    public static ContentValidator CreateDefault() =>
        new(new EffectExecutor().SupportedKinds, DomainEventKinds.Discover());

    /// <summary>
    /// The catalog a load produced, once it validates clean. It is the one way to a loaded catalog, so nothing
    /// runs on content with a problem.
    /// </summary>
    /// <exception cref="ContentValidationException">The content has problems; the message lists every one.</exception>
    public TCatalog ValidCatalog<TCatalog>(LoadedContent<TCatalog> content)
        where TCatalog : IContentCatalog
    {
        Validate(content).ThrowIfInvalid();
        return content.Catalog;
    }

    /// <summary>Validates what a load produced: its problems come first, then the checks on its catalog.</summary>
    public ContentValidationReport Validate<TCatalog>(LoadedContent<TCatalog> content)
        where TCatalog : IContentCatalog
    {
        ArgumentNullException.ThrowIfNull(content);

        TCatalog catalog = content.Catalog;
        var checks = new ContentChecks(catalog, content.Sources, _supportedEffectKinds, _knownEventKinds);
        checks.Loaded(content.Problems);
        CheckCatalogKeys(catalog, checks);
        CheckAugments(catalog, checks);
        CheckUnits(catalog, checks);
        CheckSwarmSummons(checks);
        CheckCards(catalog, checks);
        CheckEncounters(catalog, checks);
        CheckCommanders(catalog, checks);
        CheckGrantedAugments(catalog, checks);
        CheckAnomalyEvents(catalog, checks);
        CheckDoctrines(catalog, checks);
        CheckRelics(catalog, checks);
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
        checks.KeysMatchIds(nameof(catalog.Doctrines), catalog.Doctrines, d => d.Id);
    }

    private static void CheckAugments(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (TriggerDefinition augment in Ordered(catalog.Augments.Values, a => a.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Augments), augment.Id.Value);
            checks.EventKind(at, augment);
            checks.Effects($"{at}.Effects", augment.Effects);
        }
    }

    private static void CheckUnits(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (UnitDefinition unit in Ordered(catalog.Units.Values, u => u.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Units), unit.Id.Value);

            // A critical hit multiplies the unit's damage by this, so it must be positive.
            double critMultiplier = unit.BaseStats.CritMultiplier;
            checks.InRange($"{at}.BaseStats.CritMultiplier", critMultiplier > 0, critMultiplier);
            if (unit.ActiveAbility is not null)
            {
                checks.Effects($"{at}.ActiveAbility.Effects", unit.ActiveAbility.Effects);
            }

            checks.NoManaLoop($"{at}.ActiveAbility.Effects", unit);
            checks.OptionalReference($"{at}.Tier2UnlockTriggerId", unit.Tier2UnlockTriggerId, catalog.Augments);
            checks.NotOffered($"{at}.Tier2UnlockTriggerId", unit.Tier2UnlockTriggerId);
            foreach (TriggerDefinition innate in unit.InnateTriggers)
            {
                checks.NotOffered($"{at}.InnateTriggerIds", innate);
            }
        }
    }

    // A battle summons each side's Swarm summon from the units, whichever side's synergy is in play.
    private static void CheckSwarmSummons(ContentChecks checks)
    {
        checks.SwarmSummon(Faction.Player);
        checks.SwarmSummon(Faction.Enemy);
    }

    private static void CheckCards(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (CardDefinition card in Ordered(catalog.Cards.Values, c => c.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Cards), card.Id.Value);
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

            checks.NotOffered(augmentAt, card.AugmentDefId);

            checks.OrderEffects($"{at}.OrderEffects", card);
        }
    }

    private static void CheckEncounters(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (EncounterDefinition encounter in Ordered(catalog.Encounters.Values, e => e.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Encounters), encounter.Id.Value);
            checks.InRange($"{at}.ActNumber", RunActs.IsAct(encounter.ActNumber), encounter.ActNumber);
            checks.AtLeast($"{at}.Spawns", encounter.Spawns.Count, LeastSpawns);
            checks.OptionalReference($"{at}.DoctrineId", encounter.DoctrineId, catalog.Doctrines);
            checks.DoctrineBearers(at, encounter);
            for (int i = 0; i < encounter.Spawns.Count; i++)
            {
                EnemySpawnSpec spawn = encounter.Spawns[i];
                string spawnAt = $"{at}.Spawns[{i}]";
                checks.Reference($"{spawnAt}.UnitDefId", spawn.UnitDefId, catalog.Units);
                checks.OnBoard(spawnAt, spawn);
                checks.InRange($"{spawnAt}.SpawnPulse", spawn.SpawnPulse >= FirstSpawnPulse, spawn.SpawnPulse);
            }
        }
    }

    private static void CheckCommanders(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (CommanderDefinition commander in Ordered(catalog.Commanders.Values, c => c.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Commanders), commander.Id.Value);
            checks.Reference($"{at}.UnitDefId", commander.UnitDefId, catalog.Units);
            checks.Reference($"{at}.StartingRelicId", commander.StartingRelicId, catalog.Relics);
            // A run's deck never drops below the minimum and restore refuses a save that does, so a smaller
            // starter deck would start runs whose first save cannot be loaded.
            checks.AtLeast($"{at}.StarterDeckCardIds", commander.StarterDeckCardIds.Count, RunDeck.MinimumSize);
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
            string at = checks.Owner(nameof(catalog.Enchantments), enchantment.Id.Value);
            checks.OptionalReference($"{at}.GrantedAugmentId", enchantment.GrantedAugmentId, catalog.Augments);
            checks.NotOffered($"{at}.GrantedAugmentId", enchantment.GrantedAugmentId);
        }

        foreach (ItemDefinition item in Ordered(catalog.Items.Values, i => i.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Items), item.Id.Value);
            checks.OptionalReference($"{at}.GrantedAugmentId", item.GrantedAugmentId, catalog.Augments);
            checks.NotOffered($"{at}.GrantedAugmentId", item.GrantedAugmentId);
        }
    }

    private static void CheckAnomalyEvents(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (AnomalyEventDefinition anomalyEvent in Ordered(catalog.AnomalyEvents.Values, e => e.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.AnomalyEvents), anomalyEvent.Id.Value);
            checks.AtLeast($"{at}.Choices", anomalyEvent.Choices.Count, LeastEventChoices);
        }
    }

    private static void CheckDoctrines(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (DoctrineDefinition doctrine in Ordered(catalog.Doctrines.Values, d => d.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Doctrines), doctrine.Id.Value);
            checks.DoctrineTriggers($"{at}.TriggerIds", doctrine.Triggers);
        }
    }

    // A relic's trigger stands for the player the whole battle, so it must not be a doctrine's.
    private static void CheckRelics(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (RelicDefinition relic in Ordered(catalog.Relics.Values, r => r.Id.Value))
        {
            checks.NotOffered($"{checks.Owner(nameof(catalog.Relics), relic.Id.Value)}.TriggerId", relic.Trigger);
        }
    }

    // Problems are reported in ID order so the report reads the same regardless of catalog insertion order.
    private static IEnumerable<T> Ordered<T>(IEnumerable<T> definitions, Func<T, string> idOf) =>
        definitions.OrderBy(idOf, StringComparer.Ordinal);
}
