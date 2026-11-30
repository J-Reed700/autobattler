using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Application.Ports;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Infrastructure.Catalogs.Effects;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>
/// Infrastructure Adapter loading and cross-validating declarative game content from JSON files.
/// </summary>
public sealed class JsonContentCatalog : IContentCatalog
{
    private JsonContentCatalog(
        IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments,
        IReadOnlyDictionary<UnitDefId, UnitDefinition> units,
        IReadOnlyDictionary<CardDefId, CardDefinition> cards,
        IReadOnlyDictionary<RelicDefId, RelicDefinition> relics,
        IReadOnlyDictionary<EncounterDefId, EncounterDefinition> encounters,
        IReadOnlyDictionary<CommanderDefId, CommanderDefinition> commanders,
        IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> enchantments,
        IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> anomalyEvents,
        IReadOnlyDictionary<ItemDefId, ItemDefinition> items,
        IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> cosmetics)
    {
        Augments = augments;
        Units = units;
        Cards = cards;
        Relics = relics;
        Encounters = encounters;
        Commanders = commanders;
        Enchantments = enchantments;
        AnomalyEvents = anomalyEvents;
        Items = items;
        Cosmetics = cosmetics;
    }

    public IReadOnlyDictionary<AugmentDefId, TriggerDefinition> Augments { get; }
    public IReadOnlyDictionary<UnitDefId, UnitDefinition> Units { get; }
    public IReadOnlyDictionary<CardDefId, CardDefinition> Cards { get; }
    public IReadOnlyDictionary<RelicDefId, RelicDefinition> Relics { get; }
    public IReadOnlyDictionary<EncounterDefId, EncounterDefinition> Encounters { get; }
    public IReadOnlyDictionary<CommanderDefId, CommanderDefinition> Commanders { get; }
    public IReadOnlyDictionary<EnchantmentDefId, CardEnchantmentDefinition> Enchantments { get; }
    public IReadOnlyDictionary<AnomalyEventDefId, AnomalyEventDefinition> AnomalyEvents { get; }
    public IReadOnlyDictionary<ItemDefId, ItemDefinition> Items { get; }
    public IReadOnlyDictionary<CosmeticDefId, HeroCosmeticDefinition> Cosmetics { get; }

    public UnitDefinition GetUnit(UnitDefId id) =>
        Units.TryGetValue(id, out UnitDefinition? def) ? def : throw new KeyNotFoundException($"Unknown unit '{id}'.");

    public CardDefinition GetCard(CardDefId id) =>
        Cards.TryGetValue(id, out CardDefinition? def) ? def : throw new KeyNotFoundException($"Unknown card '{id}'.");

    public TriggerDefinition GetAugment(AugmentDefId id) =>
        Augments.TryGetValue(id, out TriggerDefinition? def) ? def : throw new KeyNotFoundException($"Unknown augment '{id}'.");

    public RelicDefinition GetRelic(RelicDefId id) =>
        Relics.TryGetValue(id, out RelicDefinition? def) ? def : throw new KeyNotFoundException($"Unknown relic '{id}'.");

    public EncounterDefinition GetEncounter(EncounterDefId id) =>
        Encounters.TryGetValue(id, out EncounterDefinition? def) ? def : throw new KeyNotFoundException($"Unknown encounter '{id}'.");

    public CommanderDefinition GetCommander(CommanderDefId id) =>
        Commanders.TryGetValue(id, out CommanderDefinition? def) ? def : throw new KeyNotFoundException($"Unknown commander '{id}'.");

    public CardEnchantmentDefinition GetEnchantment(EnchantmentDefId id) =>
        Enchantments.TryGetValue(id, out CardEnchantmentDefinition? def) ? def : throw new KeyNotFoundException($"Unknown enchantment '{id}'.");

    public AnomalyEventDefinition GetAnomalyEvent(AnomalyEventDefId id) =>
        AnomalyEvents.TryGetValue(id, out AnomalyEventDefinition? def) ? def : throw new KeyNotFoundException($"Unknown anomaly event '{id}'.");

    public ItemDefinition GetItem(ItemDefId id) =>
        Items.TryGetValue(id, out ItemDefinition? def) ? def : throw new KeyNotFoundException($"Unknown item '{id}'.");

    public HeroCosmeticDefinition GetCosmetic(CosmeticDefId id) =>
        Cosmetics.TryGetValue(id, out HeroCosmeticDefinition? def) ? def : throw new KeyNotFoundException($"Unknown cosmetic '{id}'.");

    /// <summary>Loads every content file; effect problems come back with the catalog for the content validator.</summary>
    public static LoadedContent<JsonContentCatalog> LoadFromDirectory(string dataDirectory)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(dataDirectory);
        if (!Directory.Exists(dataDirectory))
        {
            throw new DirectoryNotFoundException($"Content data directory not found: {dataDirectory}");
        }

        List<TriggerDto> augmentDtos = ContentFiles.ReadList<TriggerDto>(Path.Combine(dataDirectory, ContentFiles.Augments), dto => dto.Id);
        List<UnitDto> unitDtos = ContentFiles.ReadList<UnitDto>(Path.Combine(dataDirectory, ContentFiles.Units), dto => dto.Id);
        List<CardDto> cardDtos = ContentFiles.ReadList<CardDto>(Path.Combine(dataDirectory, ContentFiles.Cards), dto => dto.Id);
        List<RelicDto> relicDtos = ContentFiles.ReadList<RelicDto>(Path.Combine(dataDirectory, ContentFiles.Relics), dto => dto.Id);
        List<EncounterDto> encounterDtos = ContentFiles.ReadList<EncounterDto>(Path.Combine(dataDirectory, ContentFiles.Encounters), dto => dto.Id);
        List<CommanderDto> commanderDtos = ContentFiles.ReadList<CommanderDto>(Path.Combine(dataDirectory, ContentFiles.Commanders), dto => dto.Id);
        List<EnchantmentDto> enchantmentDtos = ContentFiles.ReadList<EnchantmentDto>(Path.Combine(dataDirectory, ContentFiles.Enchantments), dto => dto.Id);
        List<AnomalyEventDto> eventDtos = ContentFiles.ReadList<AnomalyEventDto>(Path.Combine(dataDirectory, ContentFiles.Events), dto => dto.Id);
        List<ItemDto> itemDtos = ContentFiles.ReadList<ItemDto>(Path.Combine(dataDirectory, ContentFiles.Items), dto => dto.Id);
        string cosmeticsPath = Path.Combine(dataDirectory, ContentFiles.Cosmetics);
        List<CosmeticDto> cosmeticDtos = File.Exists(cosmeticsPath)
            ? ContentFiles.ReadList<CosmeticDto>(cosmeticsPath, dto => dto.Id)
            : [];

        var effects = new EffectJsonReader();
        Dictionary<AugmentDefId, TriggerDefinition> augments = MapAugments(augmentDtos, effects);

        var units = new Dictionary<UnitDefId, UnitDefinition>();
        foreach (UnitDto dto in unitDtos)
        {
            var id = new UnitDefId(dto.Id);
            List<TriggerDefinition>? innates = null;
            if (dto.InnateTriggerIds is { Count: > 0 })
            {
                innates = [];
                foreach (string triggerIdStr in dto.InnateTriggerIds)
                {
                    var triggerId = new AugmentDefId(triggerIdStr);
                    if (!augments.TryGetValue(triggerId, out TriggerDefinition? trigger))
                    {
                        throw new InvalidDataException($"Unit '{dto.Id}' references unknown innate trigger '{triggerIdStr}'.");
                    }

                    innates.Add(trigger);
                }
            }

            string unitAt = ContentFiles.Owner(nameof(Units), dto.Id);
            effects.ReportUnknownKeys(unitAt, dto.UnknownKeys);
            AbilityDefinition? ability = MapAbility(dto.ActiveAbility, unitAt, effects);

            var stats = new UnitStats(
                MaxHp: dto.BaseStats.MaxHp,
                Attack: dto.BaseStats.Attack,
                Flux: dto.BaseStats.Flux,
                Haste: dto.BaseStats.Haste,
                Armor: dto.BaseStats.Armor,
                MaxMana: dto.BaseStats.MaxMana,
                ManaRegen: dto.BaseStats.ManaRegen,
                CritChance: dto.BaseStats.CritChance,
                CritMultiplier: dto.BaseStats.CritMultiplier <= 0 ? 1.5 : dto.BaseStats.CritMultiplier,
                Leech: dto.BaseStats.Leech,
                Range: dto.BaseStats.Range,
                MoveTicks: dto.BaseStats.MoveTicks);

            AugmentDefId? tier2UnlockTriggerId = string.IsNullOrWhiteSpace(dto.Tier2UnlockTriggerId)
                ? null
                : new AugmentDefId(dto.Tier2UnlockTriggerId);
            if (tier2UnlockTriggerId.HasValue && !augments.ContainsKey(tier2UnlockTriggerId.Value))
            {
                throw new InvalidDataException($"Unit '{dto.Id}' references unknown Tier2UnlockTriggerId '{dto.Tier2UnlockTriggerId}'.");
            }

            units[id] = new UnitDefinition(
                Id: id,
                Name: dto.Name,
                UnitClass: dto.UnitClass,
                MovementArchetype: dto.MovementArchetype,
                TargetingPriority: dto.TargetingPriority,
                BaseStats: stats,
                Reforming: dto.Reforming,
                ActiveAbility: ability,
                InnateTriggers: innates,
                Traits: dto.Traits is { Count: > 0 } ? dto.Traits : null,
                IsLegendaryHero: dto.IsLegendaryHero,
                CommandPhaseEnergyBonus: dto.CommandPhaseEnergyBonus,
                Tier2UnlockTriggerId: tier2UnlockTriggerId,
                Tier2BonusSummary: string.IsNullOrWhiteSpace(dto.Tier2BonusSummary) ? null : dto.Tier2BonusSummary,
                Tier3BonusSummary: string.IsNullOrWhiteSpace(dto.Tier3BonusSummary) ? null : dto.Tier3BonusSummary);
        }

        var cards = new Dictionary<CardDefId, CardDefinition>();
        foreach (CardDto dto in cardDtos)
        {
            UnitDefId? deployUnitId = string.IsNullOrWhiteSpace(dto.DeployUnitDefId) ? null : new UnitDefId(dto.DeployUnitDefId);
            AugmentDefId? augmentId = string.IsNullOrWhiteSpace(dto.AugmentDefId) ? null : new AugmentDefId(dto.AugmentDefId);

            if (deployUnitId.HasValue && !units.ContainsKey(deployUnitId.Value))
            {
                throw new InvalidDataException($"Card '{dto.Id}' references unknown unit '{deployUnitId.Value}'.");
            }

            if (augmentId.HasValue && !augments.ContainsKey(augmentId.Value))
            {
                throw new InvalidDataException($"Card '{dto.Id}' references unknown augment '{augmentId.Value}'.");
            }

            string cardAt = ContentFiles.Owner(nameof(Cards), dto.Id);
            effects.ReportUnknownKeys(cardAt, dto.UnknownKeys);
            var id = new CardDefId(dto.Id);
            cards[id] = new CardDefinition(
                Id: id,
                Name: dto.Name,
                Description: dto.Description,
                CardType: dto.CardType,
                EnergyCost: dto.EnergyCost,
                TargetRule: dto.TargetRule,
                DeployUnitDefId: deployUnitId,
                AugmentDefId: augmentId,
                OrderEffects: effects.ReadOptionalSteps(dto.OrderEffects, $"{cardAt}.OrderEffects", minCount: 1),
                FactionTag: string.IsNullOrWhiteSpace(dto.FactionTag) ? "neutral" : dto.FactionTag,
                Rarity: dto.Rarity ?? CardRarity.Common,
                IsXCost: dto.IsXCost,
                ExhaustsOnPlay: dto.ExhaustsOnPlay,
                StarCost: dto.StarCost,
                StarsGranted: dto.StarsGranted);
        }

        var relics = new Dictionary<RelicDefId, RelicDefinition>();
        foreach (RelicDto dto in relicDtos)
        {
            TriggerDefinition? trigger = null;
            if (!string.IsNullOrWhiteSpace(dto.TriggerId))
            {
                var triggerId = new AugmentDefId(dto.TriggerId);
                if (!augments.TryGetValue(triggerId, out trigger))
                {
                    throw new InvalidDataException($"Relic '{dto.Id}' references unknown trigger '{dto.TriggerId}'.");
                }
            }

            RelicPassiveModifiers? modifiers = dto.Modifiers is null
                ? null
                : new RelicPassiveModifiers(
                    BonusEnergyPerPhase: dto.Modifiers.BonusEnergyPerPhase,
                    BonusDrawPerPhase: dto.Modifiers.BonusDrawPerPhase,
                    BonusMaxEnergy: dto.Modifiers.BonusMaxEnergy,
                    PreserveUnspentEnergy: dto.Modifiers.PreserveUnspentEnergy,
                    StartingCommanderShield: dto.Modifiers.StartingCommanderShield,
                    FirstKillEnergyBankPerPulse: dto.Modifiers.FirstKillEnergyBankPerPulse,
                    RefundFirstAugmentPerBattle: dto.Modifiers.RefundFirstAugmentPerBattle,
                    ShopDiscountPercent: dto.Modifiers.ShopDiscountPercent,
                    UpgradeDraftedUnits: dto.Modifiers.UpgradeDraftedUnits,
                    StartingStars: dto.Modifiers.StartingStars,
                    StartingConduit: dto.Modifiers.StartingConduit,
                    ConduitOnPolarityShift: dto.Modifiers.ConduitOnPolarityShift);

            if (trigger is null && modifiers is null)
            {
                throw new InvalidDataException($"Relic '{dto.Id}' must define either a TriggerId or Modifiers.");
            }

            var id = new RelicDefId(dto.Id);
            relics[id] = new RelicDefinition(
                Id: id,
                Name: dto.Name,
                Description: dto.Description,
                Trigger: trigger,
                Rarity: dto.Rarity ?? RelicRarity.Common,
                FactionTag: string.IsNullOrWhiteSpace(dto.FactionTag) ? "neutral" : dto.FactionTag,
                Modifiers: modifiers);
        }

        var encounters = new Dictionary<EncounterDefId, EncounterDefinition>();
        foreach (EncounterDto dto in encounterDtos)
        {
            var spawns = new List<EnemySpawnSpec>(dto.Spawns.Count);
            foreach (EnemySpawnDto spawn in dto.Spawns)
            {
                var unitId = new UnitDefId(spawn.UnitDefId);
                if (!units.ContainsKey(unitId))
                {
                    throw new InvalidDataException($"Encounter '{dto.Id}' references unknown enemy unit '{spawn.UnitDefId}'.");
                }

                if (spawn.Col < 0 || spawn.Col >= BattlefieldGrid.DefaultColumns ||
                    spawn.Row < 0 || spawn.Row >= BattlefieldGrid.DefaultRows)
                {
                    throw new InvalidDataException($"Encounter '{dto.Id}' has out-of-bounds spawn ({spawn.Col},{spawn.Row}).");
                }

                spawns.Add(new EnemySpawnSpec(unitId, spawn.Col, spawn.Row, spawn.SpawnPulse <= 0 ? 1 : spawn.SpawnPulse));
            }

            var id = new EncounterDefId(dto.Id);
            EncounterTier tier = dto.Tier ?? (dto.IsBossEncounter ? EncounterTier.Boss : EncounterTier.Skirmish);
            int actNumber = dto.ActNumber <= 0 ? 1 : dto.ActNumber;
            encounters[id] = new EncounterDefinition(id, dto.Name, dto.IsBossEncounter, spawns, tier, actNumber);
        }

        var enchantments = new Dictionary<EnchantmentDefId, CardEnchantmentDefinition>();
        foreach (EnchantmentDto dto in enchantmentDtos)
        {
            AugmentDefId? grantedAugmentId = string.IsNullOrWhiteSpace(dto.GrantedAugmentId)
                ? null
                : new AugmentDefId(dto.GrantedAugmentId);
            if (grantedAugmentId.HasValue && !augments.ContainsKey(grantedAugmentId.Value))
            {
                throw new InvalidDataException($"Enchantment '{dto.Id}' references unknown augment '{dto.GrantedAugmentId}'.");
            }

            var id = new EnchantmentDefId(dto.Id);
            enchantments[id] = new CardEnchantmentDefinition(
                Id: id,
                Name: dto.Name,
                Description: dto.Description,
                BonusMaxHp: dto.BonusMaxHp,
                BonusAttack: dto.BonusAttack,
                BonusFlux: dto.BonusFlux,
                BonusArmor: dto.BonusArmor,
                BonusHaste: dto.BonusHaste,
                BonusLeech: dto.BonusLeech,
                StartingShield: dto.StartingShield,
                GrantedAugmentId: grantedAugmentId);
        }

        var commanders = new Dictionary<CommanderDefId, CommanderDefinition>();
        foreach (CommanderDto dto in commanderDtos)
        {
            var unitDefId = new UnitDefId(dto.UnitDefId);
            if (!units.ContainsKey(unitDefId))
            {
                throw new InvalidDataException($"Commander '{dto.Id}' references unknown unit '{dto.UnitDefId}'.");
            }

            var startingRelicId = new RelicDefId(dto.StartingRelicId);
            if (!relics.ContainsKey(startingRelicId))
            {
                throw new InvalidDataException($"Commander '{dto.Id}' references unknown starting relic '{dto.StartingRelicId}'.");
            }

            if (dto.StarterDeckCardIds is null || dto.StarterDeckCardIds.Count == 0)
            {
                throw new InvalidDataException($"Commander '{dto.Id}' must define at least one starter deck card.");
            }

            var starterDeck = new List<CardDefId>(dto.StarterDeckCardIds.Count);
            foreach (string cardIdStr in dto.StarterDeckCardIds)
            {
                var cardId = new CardDefId(cardIdStr);
                if (!cards.ContainsKey(cardId))
                {
                    throw new InvalidDataException($"Commander '{dto.Id}' references unknown starter card '{cardIdStr}'.");
                }

                starterDeck.Add(cardId);
            }

            var id = new CommanderDefId(dto.Id);
            commanders[id] = new CommanderDefinition(
                Id: id,
                UnitDefId: unitDefId,
                Name: dto.Name,
                Title: dto.Title,
                FactionTag: string.IsNullOrWhiteSpace(dto.FactionTag) ? "neutral" : dto.FactionTag,
                Description: dto.Description,
                StartingRelicId: startingRelicId,
                StarterDeckCardIds: starterDeck);
        }

        var anomalyEvents = new Dictionary<AnomalyEventDefId, AnomalyEventDefinition>();
        foreach (AnomalyEventDto dto in eventDtos)
        {
            if (dto.Choices is null || dto.Choices.Count == 0)
            {
                throw new InvalidDataException($"Anomaly event '{dto.Id}' must define at least one choice.");
            }

            var choices = dto.Choices
                .Select(c => new AnomalyChoiceDefinition(
                    Label: c.Label,
                    ResultText: c.ResultText,
                    SalvageDelta: c.SalvageDelta,
                    HpDelta: c.HpDelta,
                    MaxHpDelta: c.MaxHpDelta,
                    GrantRandomRelic: c.GrantRandomRelic,
                    GrantRandomCard: c.GrantRandomCard,
                    UpgradeRandomCard: c.UpgradeRandomCard,
                    RemoveRandomCard: c.RemoveRandomCard,
                    GrantRandomItem: c.GrantRandomItem))
                .ToList();

            var id = new AnomalyEventDefId(dto.Id);
            anomalyEvents[id] = new AnomalyEventDefinition(id, dto.Title, dto.Description, choices);
        }

        var items = new Dictionary<ItemDefId, ItemDefinition>();
        foreach (ItemDto dto in itemDtos)
        {
            AugmentDefId? grantedAugmentId = string.IsNullOrWhiteSpace(dto.GrantedAugmentId)
                ? null
                : new AugmentDefId(dto.GrantedAugmentId);
            if (grantedAugmentId.HasValue && !augments.ContainsKey(grantedAugmentId.Value))
            {
                throw new InvalidDataException($"Item '{dto.Id}' references unknown augment '{dto.GrantedAugmentId}'.");
            }

            var id = new ItemDefId(dto.Id);
            items[id] = new ItemDefinition(
                Id: id,
                Name: dto.Name,
                Description: dto.Description,
                Rarity: dto.Rarity ?? ItemRarity.Common,
                BonusMaxHp: dto.BonusMaxHp,
                BonusAttack: dto.BonusAttack,
                BonusFlux: dto.BonusFlux,
                BonusArmor: dto.BonusArmor,
                BonusHaste: dto.BonusHaste,
                BonusCritChance: dto.BonusCritChance,
                BonusLeech: dto.BonusLeech,
                BonusManaRegen: dto.BonusManaRegen,
                StartingShield: dto.StartingShield,
                StartingManaPercent: dto.StartingManaPercent,
                ThornsDamage: dto.ThornsDamage,
                ExecuteThresholdPercent: dto.ExecuteThresholdPercent,
                GrantedAugmentId: grantedAugmentId);
        }

        var cosmetics = new Dictionary<CosmeticDefId, HeroCosmeticDefinition>();
        foreach (CosmeticDto dto in cosmeticDtos)
        {
            var id = new CosmeticDefId(dto.Id);
            cosmetics[id] = new HeroCosmeticDefinition(
                Id: id,
                Name: dto.Name,
                Description: dto.Description,
                Slot: dto.Slot,
                Rarity: dto.Rarity ?? CosmeticRarity.Uncommon,
                VisualStyleKey: dto.VisualStyleKey,
                PrimaryColorHex: dto.PrimaryColorHex,
                SecondaryColorHex: dto.SecondaryColorHex,
                SourceHint: string.IsNullOrWhiteSpace(dto.SourceHint) ? "Elite & Boss Trophy Drop" : dto.SourceHint);
        }

        var catalog = new JsonContentCatalog(augments, units, cards, relics, encounters, commanders, enchantments, anomalyEvents, items, cosmetics);
        return new LoadedContent<JsonContentCatalog>(catalog, effects.Problems, ContentFiles.BySection);
    }

    private static AbilityDefinition? MapAbility(AbilityDto? dto, string unitAt, EffectJsonReader effects)
    {
        if (dto is null)
        {
            return null;
        }

        string at = $"{unitAt}.ActiveAbility";
        effects.ReportUnknownKeys(at, dto.UnknownKeys);
        return new AbilityDefinition(
            new AbilityDefId(dto.Id), dto.Name, dto.Description, effects.ReadSteps(dto.Effects, $"{at}.Effects", minCount: 1));
    }

    private static Dictionary<AugmentDefId, TriggerDefinition> MapAugments(List<TriggerDto> augmentDtos, EffectJsonReader effects)
    {
        var augments = new Dictionary<AugmentDefId, TriggerDefinition>();
        foreach (TriggerDto dto in augmentDtos)
        {
            string at = ContentFiles.Owner(nameof(Augments), dto.Id);
            effects.ReportUnknownKeys(at, dto.UnknownKeys);
            var id = new AugmentDefId(dto.Id);
            augments[id] = new TriggerDefinition(
                Id: id,
                Name: dto.Name,
                Description: dto.Description,
                EventKind: dto.EventKind ?? string.Empty,
                Priority: dto.Priority,
                OwnerOnly: dto.OwnerOnly,
                AlliedOnly: dto.AlliedOnly,
                Effects: effects.ReadSteps(dto.Effects, $"{at}.Effects", minCount: 0),
                SlotCategory: string.IsNullOrWhiteSpace(dto.SlotCategory) ? "Augment" : dto.SlotCategory,
                BonusMaxHp: dto.BonusMaxHp,
                BonusAttack: dto.BonusAttack,
                BonusFlux: dto.BonusFlux,
                BonusArmor: dto.BonusArmor,
                BonusHaste: dto.BonusHaste,
                BonusLeech: dto.BonusLeech,
                BonusRange: dto.BonusRange,
                BonusThorns: dto.BonusThorns,
                GrantShieldOnAttach: dto.GrantShieldOnAttach,
                PromotesTargetOnAttach: dto.PromotesTargetOnAttach);
        }

        return augments;
    }

    // Holds the keys an entry's JSON has that its DTO lacks, so each is reported: a misspelled key would otherwise
    // load as if left out, such as an ability with no effects or a unit with no innate triggers. A missing effect
    // list stays an undefined JsonElement for the same reason.
    private abstract record KeyCheckedDto
    {
        [JsonExtensionData]
        public Dictionary<string, JsonElement>? UnknownKeys { get; init; }
    }

    private sealed record AbilityDto(
        string Id,
        string Name,
        string Description,
        [property: JsonConverter(typeof(EffectJsonConverter))] JsonElement Effects) : KeyCheckedDto;

    private sealed record TriggerDto(
        string Id,
        string Name,
        string Description,
        string EventKind = "",
        TriggerPriority Priority = TriggerPriority.Augment,
        bool OwnerOnly = false,
        bool AlliedOnly = false,
        [property: JsonConverter(typeof(EffectJsonConverter))] JsonElement Effects = default,
        string? SlotCategory = null,
        int BonusMaxHp = 0,
        int BonusAttack = 0,
        int BonusFlux = 0,
        int BonusArmor = 0,
        double BonusHaste = 0.0,
        double BonusLeech = 0.0,
        int BonusRange = 0,
        int BonusThorns = 0,
        int GrantShieldOnAttach = 0,
        bool PromotesTargetOnAttach = false) : KeyCheckedDto;

    private sealed record UnitStatsDto(
        int MaxHp,
        int Attack,
        int Flux,
        double Haste,
        int Armor,
        int MaxMana,
        double ManaRegen,
        double CritChance,
        double CritMultiplier,
        double Leech,
        int Range,
        int MoveTicks);

    private sealed record UnitDto(
        string Id,
        string Name,
        UnitClass UnitClass,
        MovementArchetype MovementArchetype,
        TargetingPriority TargetingPriority,
        bool Reforming,
        UnitStatsDto BaseStats,
        [property: JsonRequired] AbilityDto? ActiveAbility,
        List<string>? InnateTriggerIds,
        List<UnitTrait>? Traits = null,
        bool IsLegendaryHero = false,
        int CommandPhaseEnergyBonus = 0,
        string? Tier2UnlockTriggerId = null,
        string? Tier2BonusSummary = null,
        string? Tier3BonusSummary = null) : KeyCheckedDto;

    private sealed record CardDto(
        string Id,
        string Name,
        string Description,
        CardType CardType,
        int EnergyCost,
        CardTargetRule TargetRule,
        string? DeployUnitDefId,
        string? AugmentDefId,
        [property: JsonConverter(typeof(EffectJsonConverter))] JsonElement OrderEffects,
        string? FactionTag = null,
        CardRarity? Rarity = null,
        bool IsXCost = false,
        bool ExhaustsOnPlay = false,
        int StarCost = 0,
        int StarsGranted = 0) : KeyCheckedDto;

    private sealed record RelicPassiveModifiersDto(
        int BonusEnergyPerPhase = 0,
        int BonusDrawPerPhase = 0,
        int BonusMaxEnergy = 0,
        bool PreserveUnspentEnergy = false,
        int StartingCommanderShield = 0,
        int FirstKillEnergyBankPerPulse = 0,
        bool RefundFirstAugmentPerBattle = false,
        double ShopDiscountPercent = 0.0,
        bool UpgradeDraftedUnits = false,
        int StartingStars = 0,
        int StartingConduit = 0,
        int ConduitOnPolarityShift = 0);

    private sealed record RelicDto(
        string Id,
        string Name,
        string Description,
        string? TriggerId = null,
        RelicRarity? Rarity = null,
        string? FactionTag = null,
        RelicPassiveModifiersDto? Modifiers = null);

    private sealed record EnemySpawnDto(
        string UnitDefId,
        int Col,
        int Row,
        int SpawnPulse = 1);

    private sealed record EncounterDto(
        string Id,
        string Name,
        bool IsBossEncounter,
        List<EnemySpawnDto> Spawns,
        EncounterTier? Tier = null,
        int ActNumber = 1);

    private sealed record EnchantmentDto(
        string Id,
        string Name,
        string Description,
        int BonusMaxHp = 0,
        int BonusAttack = 0,
        int BonusFlux = 0,
        int BonusArmor = 0,
        double BonusHaste = 0.0,
        double BonusLeech = 0.0,
        int StartingShield = 0,
        string? GrantedAugmentId = null);

    private sealed record CommanderDto(
        string Id,
        string UnitDefId,
        string Name,
        string Title,
        string FactionTag,
        string Description,
        string StartingRelicId,
        List<string> StarterDeckCardIds);

    private sealed record AnomalyChoiceDto(
        string Label,
        string ResultText,
        int SalvageDelta = 0,
        int HpDelta = 0,
        int MaxHpDelta = 0,
        bool GrantRandomRelic = false,
        bool GrantRandomCard = false,
        bool UpgradeRandomCard = false,
        bool RemoveRandomCard = false,
        bool GrantRandomItem = false);

    private sealed record AnomalyEventDto(
        string Id,
        string Title,
        string Description,
        List<AnomalyChoiceDto> Choices);

    private sealed record ItemDto(
        string Id,
        string Name,
        string Description,
        ItemRarity? Rarity = null,
        int BonusMaxHp = 0,
        int BonusAttack = 0,
        int BonusFlux = 0,
        int BonusArmor = 0,
        double BonusHaste = 0.0,
        double BonusCritChance = 0.0,
        double BonusLeech = 0.0,
        double BonusManaRegen = 0.0,
        int StartingShield = 0,
        double StartingManaPercent = 0.0,
        int ThornsDamage = 0,
        double ExecuteThresholdPercent = 0.0,
        string? GrantedAugmentId = null);

    private sealed record CosmeticDto(
        string Id,
        string Name,
        string Description,
        CosmeticSlot Slot,
        CosmeticRarity? Rarity = null,
        string VisualStyleKey = "halo_torus",
        string PrimaryColorHex = "#E5B454",
        string SecondaryColorHex = "#62C7DC",
        string? SourceHint = null);
}
