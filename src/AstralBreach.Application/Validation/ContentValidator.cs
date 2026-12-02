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
    // A run starts with a commander, so a catalog with none can never start a run.
    private const int LeastCommanders = 1;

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
        CheckOpenings(catalog, checks);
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
            checks.Effects($"{at}.Effects", augment.Reaction.Effects);
        }
    }

    private static void CheckUnits(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (UnitDefinition unit in Ordered(catalog.Units.Values, u => u.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Units), unit.Id.Value);

            CheckBaseStats($"{at}.BaseStats", unit.BaseStats, checks);
            if (unit.Kit.ActiveAbility is not null)
            {
                checks.Effects($"{at}.ActiveAbility.Effects", unit.Kit.ActiveAbility.Effects);
            }

            checks.NoManaLoop($"{at}.ActiveAbility.Effects", unit);
            checks.OptionalReference($"{at}.Tier2UnlockTriggerId", unit.Promotion.Tier2UnlockTriggerId, catalog.Augments);
            checks.NotOffered($"{at}.Tier2UnlockTriggerId", unit.Promotion.Tier2UnlockTriggerId);
            foreach (TriggerDefinition innate in unit.Kit.InnateTriggers)
            {
                checks.NotOffered($"{at}.InnateTriggerIds", innate);
            }
        }
    }

    // A unit is stated within the bounds a stat change keeps its stats in, so none shifts at its first change, a tier's
    // bonus among them: at least 1 HP; no attack, flux, armor, mana regeneration or range below none; its haste and
    // leech in their ranges; and a critical chance from 0 to 1. A critical hit multiplies the unit's damage by its
    // multiplier, so that must be positive.
    private static void CheckBaseStats(string at, UnitStats stats, ContentChecks checks)
    {
        UnitOffense offense = stats.Offense;
        checks.InRange($"{at}.MaxHp", stats.MaxHp >= 1, stats.MaxHp);
        checks.InRange($"{at}.Attack", offense.Attack >= 0, offense.Attack);
        checks.InRange($"{at}.Flux", offense.Flux >= 0, offense.Flux);
        checks.InRange($"{at}.Haste", offense.IsHasteInRange, offense.Haste);
        checks.InRange($"{at}.CritChance", offense.CritChance is >= 0 and <= 1, offense.CritChance);
        checks.InRange($"{at}.CritMultiplier", offense.CritMultiplier > 0, offense.CritMultiplier);
        checks.InRange($"{at}.Armor", stats.Armor >= 0, stats.Armor);
        checks.InRange($"{at}.ManaRegen", stats.Mana.Regen >= 0, stats.Mana.Regen);
        checks.InRange($"{at}.Leech", stats.IsLeechInRange, stats.Leech);
        checks.InRange($"{at}.Range", stats.Range >= 0, stats.Range);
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
            checks.NotNegativeCost($"{at}.EnergyCost", card.Cost.Energy);
            checks.NotNegativeCost($"{at}.StarCost", card.Cost.Stars);

            // Unit and Banner cards deploy their unit and Augment cards attach their augment; without the
            // reference the card can never be played.
            if (card.Play.CardType is CardType.Unit or CardType.Banner)
            {
                checks.RequiredReference(deployAt, card.Play.DeployUnitDefId, catalog.Units);
            }
            else
            {
                checks.OptionalReference(deployAt, card.Play.DeployUnitDefId, catalog.Units);
            }

            if (card.Play.CardType == CardType.Augment)
            {
                checks.RequiredReference(augmentAt, card.Play.AugmentDefId, catalog.Augments);
            }
            else
            {
                checks.OptionalReference(augmentAt, card.Play.AugmentDefId, catalog.Augments);
            }

            checks.NotOffered(augmentAt, card.Play.AugmentDefId);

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
        checks.AtLeast(checks.Section(nameof(catalog.Commanders)), catalog.Commanders.Count, LeastCommanders);
        foreach (CommanderDefinition commander in Ordered(catalog.Commanders.Values, c => c.Id.Value))
        {
            string at = checks.Owner(nameof(catalog.Commanders), commander.Id.Value);
            checks.Reference($"{at}.UnitDefId", commander.UnitDefId, catalog.Units);
            checks.Reference($"{at}.StartingRelicId", commander.StartingKit.RelicId, catalog.Relics);
            // A run's deck never drops below the minimum and restore refuses a save that does, so a smaller
            // starter deck would start runs whose first save cannot be loaded.
            checks.AtLeast($"{at}.StarterDeckCardIds", commander.StartingKit.DeckCardIds.Count, RunDeck.MinimumSize);
            for (int i = 0; i < commander.StartingKit.DeckCardIds.Count; i++)
            {
                checks.Reference($"{at}.StarterDeckCardIds[{i}]", commander.StartingKit.DeckCardIds[i], catalog.Cards);
            }
        }
    }

    private static void CheckOpenings(IContentCatalog catalog, ContentChecks checks)
    {
        foreach (CardEnchantmentDefinition enchantment in Ordered(catalog.Enchantments.Values, e => e.Id.Value))
        {
            CheckOpening(checks.Owner(nameof(catalog.Enchantments), enchantment.Id.Value), enchantment.Opening, catalog, checks);
        }

        foreach (ItemDefinition item in Ordered(catalog.Items.Values, i => i.Id.Value))
        {
            CheckOpening(checks.Owner(nameof(catalog.Items), item.Id.Value), item.Opening, catalog, checks);
        }
    }

    // What an item or an enchantment gives its unit as a battle opens: the augment it attaches is one the catalog
    // holds, and one the player can be given.
    private static void CheckOpening(string at, LoadoutOpening opening, IContentCatalog catalog, ContentChecks checks)
    {
        checks.OptionalReference($"{at}.GrantedAugmentId", opening.GrantedAugmentId, catalog.Augments);
        checks.NotOffered($"{at}.GrantedAugmentId", opening.GrantedAugmentId);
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
