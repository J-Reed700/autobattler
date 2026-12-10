using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Application.Validation.Checks;

/// <summary>
/// Checks the content a run draws on without a fallback: every act's tiers, the boss of a boss fight and no boss outside
/// one, the Void Market's shelves for each faction, and the text a map preview shows.
/// </summary>
internal sealed class RunPlayabilityChecks
{
    private readonly ContentProblemLog _log;
    private readonly IContentCatalog _catalog;

    public RunPlayabilityChecks(ContentProblemLog log, IContentCatalog catalog)
    {
        _log = log;
        _catalog = catalog;
    }

    /// <summary>Every act has an encounter of each tier its map's layout requires (<see cref="ActMapSpec.RequiredEncounterTiers"/>).</summary>
    public void EveryActHasEveryTier()
    {
        string section = _log.Section(nameof(IContentCatalog.Encounters));
        for (int act = RunActs.First; act <= RunActs.Total; act++)
        {
            CheckRequiredTiers(section, act);
        }
    }

    private void CheckRequiredTiers(string section, int act)
    {
        foreach (EncounterTier tier in ActMapLayout.ForAct(act).RequiredEncounterTiers)
        {
            if (!_catalog.Encounters.Values.Any(encounter => encounter.ActNumber == act && encounter.Tier == tier))
            {
                _log.Report(ContentProblemKind.ActWithoutTier, section, $"Act {act} {tier}");
            }
        }
    }

    /// <summary>A boss-tier encounter spawns an opening-wave unit of the boss class. A spawn of an unknown unit is the reference check's to report.</summary>
    public void BossFieldsBoss(EncounterDefinition encounter, string at)
    {
        if (!encounter.IsBoss)
        {
            return;
        }

        bool fieldsBoss = encounter.Spawns.Any(spawn =>
            !ReinforcementWaves.IsReinforcement(spawn) &&
            _catalog.Units.TryGetValue(spawn.UnitDefId, out UnitDefinition? unit) &&
            unit.Profile.UnitClass == UnitClass.Boss);
        bool unknownUnit = encounter.Spawns.Any(spawn => !_catalog.Units.ContainsKey(spawn.UnitDefId));
        if (!fieldsBoss && !unknownUnit)
        {
            _log.Report(ContentProblemKind.BossEncounterWithoutBoss, at, encounter.Name);
        }
    }

    /// <summary>
    /// Only a boss-tier encounter spawns a unit of the boss class, so every boss on a battlefield is the one its encounter
    /// features. A spawn of an unknown unit is the reference check's to report.
    /// </summary>
    public void BossOnlyInBossFight(EncounterDefinition encounter, string at)
    {
        if (encounter.IsBoss)
        {
            return;
        }

        for (int i = 0; i < encounter.Spawns.Count; i++)
        {
            UnitDefId unitId = encounter.Spawns[i].UnitDefId;
            if (_catalog.Units.TryGetValue(unitId, out UnitDefinition? unit) && unit.Profile.UnitClass == UnitClass.Boss)
            {
                _log.Report(ContentProblemKind.BossOutsideBossFight, $"{at}.Spawns[{i}]", unitId.Value);
            }
        }
    }

    /// <summary>
    /// Every card in a commander's starter deck belongs to that commander's faction or is neutral, and every starter
    /// Unit, Banner or Augment card carries <see cref="CardRarity.Starter"/> so starter chassis never dilute reward
    /// or shop pools. A missing card or a field the load already rejected is reported once there.
    /// </summary>
    public void StarterDeckMatchesFactionAndRarity(CommanderDefinition commander, string at)
    {
        bool checkFaction = !_log.LoaderReportedAt($"{at}.FactionTag");
        for (int i = 0; i < commander.StartingKit.DeckCardIds.Count; i++)
        {
            CardDefId cardId = commander.StartingKit.DeckCardIds[i];
            if (!_catalog.Cards.TryGetValue(cardId, out CardDefinition? card))
            {
                continue;
            }

            string cardOwner = _log.Owner(nameof(IContentCatalog.Cards), cardId.Value);
            string slotAt = $"{at}.StarterDeckCardIds[{i}]";
            if (checkFaction
                && !_log.LoaderReportedAt($"{cardOwner}.FactionTag")
                && !FactionTags.FitsCommander(card.FactionTag, commander.FactionTag))
            {
                _log.Report(ContentProblemKind.StarterDeckFactionMismatch, slotAt, $"{cardId.Value} ({card.FactionTag})");
            }

            if (card.Play.CardType is CardType.Unit or CardType.Banner or CardType.Augment
                && !card.IsStarter
                && !_log.LoaderReportedAt($"{cardOwner}.Rarity")
                && !_log.LoaderReportedAt($"{cardOwner}.CardType"))
            {
                _log.Report(ContentProblemKind.StarterDeckCardNotStarter, slotAt, $"{cardId.Value} ({card.Rarity})");
            }
        }
    }

    /// <summary>The card pool stocks every shelf of the Void Market for the faction of each commander.</summary>
    public void ShopShelvesFilled()
    {
        string section = _log.Section(nameof(IContentCatalog.Commanders));
        IEnumerable<string> factions = _catalog.Commanders.Values
            .Select(static commander => commander.FactionTag)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.Ordinal);
        foreach (string faction in factions)
        {
            foreach (ShopShelf shelf in ShopShelfCoverage.ShortShelves(_catalog.Cards.Values, faction))
            {
                _log.Report(ContentProblemKind.ThinShopShelf, section, $"{faction} {shelf}");
            }
        }
    }

    /// <summary>An anomaly event describes itself, as its map preview shows, and each choice states its result, as the map's toast shows.</summary>
    public void AnomalyDescribed(AnomalyEventDefinition anomaly, string at)
    {
        if (string.IsNullOrWhiteSpace(anomaly.Description))
        {
            _log.Report(ContentProblemKind.BlankAnomalyText, $"{at}.Description", anomaly.Title);
        }

        for (int i = 0; i < anomaly.Choices.Count; i++)
        {
            if (string.IsNullOrWhiteSpace(anomaly.Choices[i].ResultText))
            {
                _log.Report(ContentProblemKind.BlankAnomalyText, $"{at}.Choices[{i}].ResultText", anomaly.Choices[i].Label);
            }
        }
    }
}
