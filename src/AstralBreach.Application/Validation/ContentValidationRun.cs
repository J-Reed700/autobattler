using AstralBreach.Application.Ports;
using AstralBreach.Application.Validation.Checks;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Validation;

/// <summary>
/// One validation of one loaded catalog: walks its sections in a fixed order, handing each definition to the check
/// groups, which report into the run's log. A run is used once.
/// </summary>
internal sealed class ContentValidationRun
{
    // A run starts with a commander, so a catalog with none can never start a run.
    private const int LeastCommanders = 1;

    // An event is left by picking one of its choices, so one with none could never be left.
    private const int LeastEventChoices = 1;

    // An anomaly shrine draws an event from this list, so a catalog with none cannot fill one.
    private const int LeastAnomalyEvents = 1;

    // A battle is won once no enemy is left to fight, so an encounter with none would be won before it began.
    private const int LeastSpawns = 1;

    private readonly IContentCatalog _catalog;
    private readonly ContentProblemLog _log;
    private readonly ReferenceChecks _references;
    private readonly ValueChecks _values;
    private readonly EffectChecks _effects;
    private readonly TriggerChecks _triggers;
    private readonly TierUnlockChecks _tierUnlocks;
    private readonly RosterOrderChecks _rosterOrders;
    private readonly SwarmSummonChecks _swarmSummons;
    private readonly PassiveChecks _passives;
    private readonly RunPlayabilityChecks _playability;
    private readonly BossPhaseChecks _bossPhases;
    private readonly SpawnFootprintChecks _spawnFootprints;
    private readonly CosmeticChecks _cosmetics;

    public ContentValidationRun(
        IContentCatalog catalog,
        IReadOnlyDictionary<string, string> sources,
        IReadOnlyList<ContentProblem> loadProblems,
        IReadOnlySet<Type> supportedEffectKinds)
    {
        _catalog = catalog;
        _log = new ContentProblemLog(sources, loadProblems);
        _references = new ReferenceChecks(_log);
        _values = new ValueChecks(_log);
        _effects = new EffectChecks(_log, catalog, _references, supportedEffectKinds);
        _triggers = new TriggerChecks(_log, catalog, _effects, _values);
        _tierUnlocks = new TierUnlockChecks(_log);
        _rosterOrders = new RosterOrderChecks(_log);
        _swarmSummons = new SwarmSummonChecks(_log, catalog);
        _passives = new PassiveChecks(_values);
        _playability = new RunPlayabilityChecks(_log, catalog);
        _bossPhases = new BossPhaseChecks(_log, _values, _effects);
        _spawnFootprints = new SpawnFootprintChecks(_log, catalog);
        _cosmetics = new CosmeticChecks(_log, catalog);
    }

    /// <summary>The load's problems, then the checks on its catalog.</summary>
    public ContentValidationReport Execute()
    {
        CheckCatalogKeys();
        CheckAugments();
        _tierUnlocks.OneEach(_catalog.Augments.Values);
        CheckUnits();
        CheckSwarmSummons();
        CheckCards();
        CheckEncounters();
        CheckCommanders();
        CheckOpenings();
        CheckAnomalyEvents();
        CheckDoctrines();
        CheckRelics();
        CheckCosmetics();
        return _log.ToReport();
    }

    private void CheckCatalogKeys()
    {
        _references.KeysMatchIds(nameof(_catalog.Augments), _catalog.Augments, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Units), _catalog.Units, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Cards), _catalog.Cards, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Relics), _catalog.Relics, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Encounters), _catalog.Encounters, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Commanders), _catalog.Commanders, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Enchantments), _catalog.Enchantments, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.AnomalyEvents), _catalog.AnomalyEvents, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Items), _catalog.Items, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Cosmetics), _catalog.Cosmetics, d => d.Id);
        _references.KeysMatchIds(nameof(_catalog.Doctrines), _catalog.Doctrines, d => d.Id);
    }

    private void CheckAugments()
    {
        foreach (TriggerDefinition augment in Ordered(_catalog.Augments.Values, a => a.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Augments), augment.Id.Value);
            _triggers.Reaction(at, augment);
        }
    }

    private void CheckUnits()
    {
        foreach (UnitDefinition unit in Ordered(_catalog.Units.Values, u => u.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Units), unit.Id.Value);

            CheckBaseStats($"{at}.BaseStats", unit.BaseStats);
            if (unit.Kit.ActiveAbility is not null)
            {
                _effects.Effects($"{at}.ActiveAbility.Effects", unit.Kit.ActiveAbility.Effects);
            }

            _effects.NoManaLoop($"{at}.ActiveAbility.Effects", unit);
            _values.InRange($"{at}.CommandPhaseEnergyBonus", unit.Kit.CommandPhaseEnergyBonus >= 0, unit.Kit.CommandPhaseEnergyBonus);
            if (unit.Profile.WeaponVfx is null)
            {
                _log.Report(ContentProblemKind.MissingField, $"{at}.WeaponVfx", string.Empty);
            }
            _references.OptionalReference($"{at}.Tier2UnlockTriggerId", unit.Promotion.Tier2UnlockTriggerId, _catalog.Augments);
            _triggers.NotOffered($"{at}.Tier2UnlockTriggerId", unit.Promotion.Tier2UnlockTriggerId);
            foreach (TriggerDefinition innate in unit.Kit.InnateTriggers)
            {
                _triggers.Answers($"{at}.InnateTriggerIds", innate);
                _triggers.NotOffered($"{at}.InnateTriggerIds", innate);
            }

            _bossPhases.Check(at, unit);
        }
    }

    // A unit is stated within the bounds a stat change keeps its stats in, so none shifts at its first change, a tier's
    // bonus among them: at least 1 HP; no attack, flux, armor, mana regeneration or range below none; its haste and
    // leech in their ranges; and a critical chance from 0 to 1. A critical hit multiplies the unit's damage by its
    // multiplier, so that must be at least 1: a critical hit never hits softer than a normal one.
    private void CheckBaseStats(string at, UnitStats stats)
    {
        UnitOffense offense = stats.Offense;
        _values.InRange($"{at}.MaxHp", stats.MaxHp >= 1, stats.MaxHp);
        _values.InRange($"{at}.Attack", offense.Attack >= 0, offense.Attack);
        _values.InRange($"{at}.Flux", offense.Flux >= 0, offense.Flux);
        _values.InRange($"{at}.Haste", offense.IsHasteInRange, offense.Haste);
        _values.InRange($"{at}.CritChance", offense.CritChance is >= 0 and <= 1, offense.CritChance);
        _values.InRange($"{at}.CritMultiplier", offense.CritMultiplier >= UnitOffense.MinimumCritMultiplier, offense.CritMultiplier);
        _values.InRange($"{at}.Armor", stats.Armor >= 0, stats.Armor);
        _values.InRange($"{at}.MaxMana", stats.Mana.Max >= 0, stats.Mana.Max);
        _values.InRange($"{at}.ManaRegen", stats.Mana.Regen >= 0, stats.Mana.Regen);
        _values.InRange($"{at}.Leech", stats.IsLeechInRange, stats.Leech);
        _values.InRange($"{at}.Range", stats.Range >= 0, stats.Range);
    }

    // A battle summons each side's Swarm summon from the units, whichever side's synergy is in play.
    private void CheckSwarmSummons()
    {
        _swarmSummons.ExactlyOneFor(Faction.Player);
        _swarmSummons.ExactlyOneFor(Faction.Enemy);
    }

    private void CheckCards()
    {
        foreach (CardDefinition card in Ordered(_catalog.Cards.Values, c => c.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Cards), card.Id.Value);
            string deployAt = $"{at}.DeployUnitDefId";
            string augmentAt = $"{at}.AugmentDefId";
            _values.NotNegativeCost($"{at}.EnergyCost", card.Cost.Energy);
            _values.NotNegativeCost($"{at}.EmberCost", card.Cost.Ember);
            _values.InRange($"{at}.EmbersGranted", card.Play.EmbersGranted >= 0, card.Play.EmbersGranted);

            // Unit and Banner cards deploy their unit and Augment cards attach their augment; without the
            // reference the card can never be played.
            if (card.Play.CardType is CardType.Unit or CardType.Banner)
            {
                _references.RequiredReference(deployAt, card.Play.DeployUnitDefId, _catalog.Units);
            }
            else
            {
                _references.OptionalReference(deployAt, card.Play.DeployUnitDefId, _catalog.Units);
            }

            if (card.Play.CardType == CardType.Augment)
            {
                _references.RequiredReference(augmentAt, card.Play.AugmentDefId, _catalog.Augments);
            }
            else
            {
                _references.OptionalReference(augmentAt, card.Play.AugmentDefId, _catalog.Augments);
            }

            _triggers.NotOffered(augmentAt, card.Play.AugmentDefId);
            _playability.DeployUnitValid(card, at);
            _playability.CardArtValid(card, at);

            _effects.OrderEffects($"{at}.OrderEffects", card);
        }
    }

    private void CheckEncounters()
    {
        _playability.EveryActHasEveryTier();
        foreach (EncounterDefinition encounter in Ordered(_catalog.Encounters.Values, e => e.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Encounters), encounter.Id.Value);
            _values.InRange($"{at}.ActNumber", RunActs.IsAct(encounter.ActNumber), encounter.ActNumber);
            _values.AtLeast($"{at}.Spawns", encounter.Spawns.Count, LeastSpawns);
            _references.OptionalReference($"{at}.DoctrineId", encounter.DoctrineId, _catalog.Doctrines);
            _triggers.DoctrineBearers(at, encounter);
            _playability.BossFieldsBoss(encounter, at);
            _playability.BossOnlyInBossFight(encounter, at);
            for (int i = 0; i < encounter.Spawns.Count; i++)
            {
                EnemySpawnSpec spawn = encounter.Spawns[i];
                string spawnAt = $"{at}.Spawns[{i}]";
                _references.Reference($"{spawnAt}.UnitDefId", spawn.UnitDefId, _catalog.Units);
                UnitFootprint? footprint = _catalog.Units.TryGetValue(spawn.UnitDefId, out UnitDefinition? unit)
                    ? unit.Profile.Footprint
                    : null;
                _values.OnBoard(spawnAt, spawn, encounter.BoardLayout, footprint);
                _values.InRange($"{spawnAt}.SpawnPulse", spawn.SpawnPulse >= ReinforcementWaves.OpeningPulse, spawn.SpawnPulse);
                _values.InRange(
                    $"{spawnAt}.StartingTier",
                    PromotionTiers.IsStartingTier(spawn.StartingTier),
                    spawn.StartingTier);
            }

            _spawnFootprints.CheckOverlaps(at, encounter);
        }
    }

    private void CheckCommanders()
    {
        _values.AtLeast(_log.Section(nameof(_catalog.Commanders)), _catalog.Commanders.Count, LeastCommanders);
        _rosterOrders.Unshared(_catalog.Commanders.Values);
        _playability.ShopShelvesFilled();
        foreach (CommanderDefinition commander in Ordered(_catalog.Commanders.Values, c => c.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Commanders), commander.Id.Value);
            _references.Reference($"{at}.UnitDefId", commander.UnitDefId, _catalog.Units);
            _playability.CommanderUnitValid(commander, at);
            _references.Reference($"{at}.StartingRelicId", commander.StartingKit.RelicId, _catalog.Relics);
            // A run's deck never drops below the minimum and restore refuses a save that does, so a smaller
            // starter deck would start runs whose first save cannot be loaded.
            _values.AtLeast($"{at}.StarterDeckCardIds", commander.StartingKit.DeckCardIds.Count, RunDeck.MinimumSize);
            for (int i = 0; i < commander.StartingKit.DeckCardIds.Count; i++)
            {
                _references.Reference($"{at}.StarterDeckCardIds[{i}]", commander.StartingKit.DeckCardIds[i], _catalog.Cards);
            }

            _playability.StarterDeckMatchesFactionAndRarity(commander, at);
        }
    }

    private void CheckOpenings()
    {
        foreach (CardEnchantmentDefinition enchantment in Ordered(_catalog.Enchantments.Values, e => e.Id.Value))
        {
            CheckOpening(_log.Owner(nameof(_catalog.Enchantments), enchantment.Id.Value), enchantment.Opening);
        }

        foreach (ItemDefinition item in Ordered(_catalog.Items.Values, i => i.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Items), item.Id.Value);
            CheckOpening(at, item.Opening);
            _passives.Item($"{at}.Passives", item.Passives);
            if (item.ArtKind is null)
            {
                _log.Report(ContentProblemKind.MissingField, $"{at}.ArtKind", string.Empty);
            }
        }
    }

    // What an item or an enchantment gives its unit as a battle opens: the augment it attaches is one the catalog
    // holds, and one the player can be given.
    private void CheckOpening(string at, LoadoutOpening opening)
    {
        _references.OptionalReference($"{at}.GrantedAugmentId", opening.GrantedAugmentId, _catalog.Augments);
        _triggers.NotOffered($"{at}.GrantedAugmentId", opening.GrantedAugmentId);
    }

    private void CheckAnomalyEvents()
    {
        _values.AtLeast(_log.Section(nameof(_catalog.AnomalyEvents)), _catalog.AnomalyEvents.Count, LeastAnomalyEvents);
        foreach (AnomalyEventDefinition anomalyEvent in Ordered(_catalog.AnomalyEvents.Values, e => e.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.AnomalyEvents), anomalyEvent.Id.Value);
            _values.AtLeast($"{at}.Choices", anomalyEvent.Choices.Count, LeastEventChoices);
        }
    }

    private void CheckDoctrines()
    {
        foreach (DoctrineDefinition doctrine in Ordered(_catalog.Doctrines.Values, d => d.Id.Value))
        {
            string at = _log.Owner(nameof(_catalog.Doctrines), doctrine.Id.Value);
            _triggers.DoctrineTriggers($"{at}.TriggerIds", doctrine.Triggers);
        }
    }

    // A relic's trigger stands for the player the whole battle, so it must not be a doctrine's.
    private void CheckRelics()
    {
        foreach (RelicDefinition relic in Ordered(_catalog.Relics.Values, r => r.Id.Value))
        {
            string owner = _log.Owner(nameof(_catalog.Relics), relic.Id.Value);
            _triggers.Answers($"{owner}.TriggerId", relic.Trigger);
            _triggers.NotOffered($"{owner}.TriggerId", relic.Trigger);
            _passives.Relic($"{owner}.Modifiers", relic.Modifiers);
            if (relic.ArtKind is null)
            {
                _log.Report(ContentProblemKind.MissingField, $"{owner}.ArtKind", string.Empty);
            }
            if (relic.Trigger is null
                && relic.Modifiers == RelicPassiveModifiers.None
                && !_log.LoaderReportedAt($"{owner}.TriggerId")
                && !_log.LoaderReportedAt($"{owner}.Modifiers"))
            {
                _log.Report(ContentProblemKind.RelicWithoutEffect, owner, string.Empty);
            }
        }
    }

    private void CheckCosmetics() => _cosmetics.CheckAll();

    // Problems are reported in ID order so the report reads the same regardless of catalog insertion order.
    private static IEnumerable<T> Ordered<T>(IEnumerable<T> definitions, Func<T, string> idOf) =>
        definitions.OrderBy(idOf, StringComparer.Ordinal);
}
