using System.Text.Json;
using System.Text.Json.Serialization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Infrastructure.Catalogs.Effects;

namespace AstralBreach.Infrastructure.Catalogs;

/// <summary>Maps units.json to the catalog's units, each holding the innate triggers it names from the augments.</summary>
internal static class UnitMapper
{
    private const string Section = nameof(IContentDefinitions.Units);

    public static Dictionary<UnitDefId, UnitDefinition> Map(ContentLoad load, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments) =>
        load.Entries<UnitDto>(Section)
            .Select(entry => ToDefinition(entry.Entry, entry.Fields, load.Effects, augments))
            .ToDictionary(unit => unit.Id);

    private static UnitDefinition ToDefinition(UnitDto unit, EntryFields fields, EffectJsonReader effects, IReadOnlyDictionary<AugmentDefId, TriggerDefinition> augments) =>
        new(
            Id: new UnitDefId(unit.Id),
            Name: fields.NonBlankText(nameof(unit.Name), unit.Name),
            Profile: new UnitProfile(
                UnitClass: fields.Stated(nameof(unit.UnitClass), unit.UnitClass),
                MovementArchetype: fields.Stated(nameof(unit.MovementArchetype), unit.MovementArchetype),
                TargetingPriority: fields.Stated(nameof(unit.TargetingPriority), unit.TargetingPriority),
                Traits: [.. unit.Traits],
                IsLegendaryHero: unit.IsLegendaryHero,
                SwarmSummonFor: unit.SwarmSummonForStated ? unit.SwarmSummonFor : null,
                Footprint: unit.Footprint)
            {
                WeaponVfx = fields.Stated(nameof(unit.WeaponVfx), unit.WeaponVfx)
            },
            // A unit whose stats are missing loads with none; the problem holds it back.
            BaseStats: fields.StatedObject(nameof(unit.BaseStats), unit.BaseStats, Stats, unloaded: default),
            Reforming: fields.Stated(nameof(unit.Reforming), unit.Reforming),
            Kit: new UnitKit(
                ActiveAbility: ActiveAbility(unit, fields, effects),
                InnateTriggers: fields.ResolveAll(nameof(unit.InnateTriggerIds), unit.InnateTriggerIds, id => new AugmentDefId(id), augments),
                CommandPhaseEnergyBonus: unit.CommandPhaseEnergyBonus,
                BossPhases: BossPhases(unit, fields, effects)),
            Promotion: new UnitPromotionPath(
                Tier2UnlockTriggerId: fields.OptionalId(nameof(unit.Tier2UnlockTriggerId), unit.Tier2UnlockTriggerId, id => new AugmentDefId(id))));

    private static UnitStats Stats(UnitStatsDto stats, EntryFields fields) => new(
        MaxHp: fields.Stated(nameof(stats.MaxHp), stats.MaxHp),
        Offense: new UnitOffense(
            Attack: fields.Stated(nameof(stats.Attack), stats.Attack),
            Flux: fields.Stated(nameof(stats.Flux), stats.Flux),
            Haste: fields.Stated(nameof(stats.Haste), stats.Haste),
            CritChance: fields.Stated(nameof(stats.CritChance), stats.CritChance),
            CritMultiplier: fields.Stated(nameof(stats.CritMultiplier), stats.CritMultiplier)),
        Armor: fields.Stated(nameof(stats.Armor), stats.Armor),
        Mana: new UnitMana(Max: fields.Stated(nameof(stats.MaxMana), stats.MaxMana), Regen: fields.Stated(nameof(stats.ManaRegen), stats.ManaRegen)),
        Leech: fields.Stated(nameof(stats.Leech), stats.Leech),
        Range: fields.Stated(nameof(stats.Range), stats.Range),
        MoveTicks: fields.Stated(nameof(stats.MoveTicks), stats.MoveTicks));

    // Null for a unit stated to have no ability.
    private static AbilityDefinition? ActiveAbility(UnitDto unit, EntryFields unitFields, EffectJsonReader effects)
    {
        AbilityDto? ability = unitFields.StatedOrNull(nameof(unit.ActiveAbility), unit.ActiveAbilityStated, unit.ActiveAbility);
        return ability is null ? null : ReadAbility(ability, unitFields.Child(nameof(unit.ActiveAbility), ability), effects);
    }

    private static AbilityDefinition ReadAbility(AbilityDto ability, EntryFields fields, EffectJsonReader effects) => new(
        new AbilityDefId(fields.NonBlankText(nameof(ability.Id), ability.Id)),
        fields.NonBlankText(nameof(ability.Name), ability.Name),
        fields.NonBlankText(nameof(ability.Description), ability.Description),
        effects.ReadSteps(ability.Effects, fields.At(nameof(ability.Effects)), minCount: 1));

    private static IReadOnlyList<BossPhaseDefinition> BossPhases(UnitDto unit, EntryFields unitFields, EffectJsonReader effects) =>
        unit.BossPhases.Count == 0
            ? []
            : unitFields.StatedObjects(
                nameof(unit.BossPhases),
                unit.BossPhases,
                (phase, fields) => BossPhase(phase, fields, effects),
                unloaded: new BossPhaseDefinition(
                    EntryFields.UnloadedName,
                    0.0,
                    default,
                    default,
                    new BossPhaseTransition(false, false, BossSquadOrder.None),
                    [],
                    PhaseAbility: null));

    private static BossPhaseDefinition BossPhase(BossPhaseDto phase, EntryFields fields, EffectJsonReader effects) => new(
        Name: fields.NonBlankText(nameof(phase.Name), phase.Name),
        HpThresholdPercent: fields.Stated(nameof(phase.HpThresholdPercent), phase.HpThresholdPercent),
        MovementArchetype: fields.Stated(nameof(phase.MovementArchetype), phase.MovementArchetype),
        TargetingPriority: fields.Stated(nameof(phase.TargetingPriority), phase.TargetingPriority),
        Transition: new BossPhaseTransition(
            SurgeNextWave: fields.Stated(nameof(phase.SurgeNextWave), phase.SurgeNextWave),
            ClearThreat: fields.Stated(nameof(phase.ClearThreat), phase.ClearThreat),
            SquadOrder: fields.Stated(nameof(phase.SquadOrder), phase.SquadOrder)),
        TransitionEffects: effects.ReadSteps(phase.TransitionEffects, fields.At(nameof(phase.TransitionEffects)), minCount: 0),
        PhaseAbility: phase.PhaseAbility is null ? null : ReadAbility(phase.PhaseAbility, fields.Child(nameof(phase.PhaseAbility), phase.PhaseAbility), effects));

    private sealed class UnitDto : ContentEntry
    {
        public string? Name { get; init; }
        public UnitClass? UnitClass { get; init; }
        public MovementArchetype? MovementArchetype { get; init; }
        public TargetingPriority? TargetingPriority { get; init; }
        public bool? Reforming { get; init; }
        public UnitStatsDto? BaseStats { get; init; }

        // Stated on every unit, as null for one without an ability. The serializer sets it only for a unit that
        // states it, so a left-out or misspelled key is told apart from none.
        public AbilityDto? ActiveAbility
        {
            get;
            init
            {
                field = value;
                ActiveAbilityStated = true;
            }
        }

        [JsonIgnore]
        public bool ActiveAbilityStated { get; private init; }

        public List<string>? InnateTriggerIds { get; init; }
        public List<UnitTrait> Traits { get; init; } = [];
        public bool IsLegendaryHero { get; init; }

        // units.json spells swarmSummonFor in camelCase ("player" / "enemy"), unlike other content enums.
        [JsonConverter(typeof(StrictCamelCaseEnumConverterFactory))]
        public Faction SwarmSummonFor
        {
            get;
            init
            {
                field = value;
                SwarmSummonForStated = true;
            }
        }

        [JsonIgnore]
        public bool SwarmSummonForStated { get; private init; }

        public UnitFootprint Footprint { get; init; } = UnitFootprint.Single;
        public WeaponVfxKind? WeaponVfx { get; init; }
        public int CommandPhaseEnergyBonus { get; init; }
        public string? Tier2UnlockTriggerId { get; init; }
        public List<BossPhaseDto?> BossPhases { get; init; } = [];
    }

    private sealed class BossPhaseDto : KeyCheckedObject
    {
        public string? Name { get; init; }
        public double? HpThresholdPercent { get; init; }
        public MovementArchetype? MovementArchetype { get; init; }
        public TargetingPriority? TargetingPriority { get; init; }
        public bool? SurgeNextWave { get; init; }
        public bool? ClearThreat { get; init; }
        public BossSquadOrder? SquadOrder { get; init; }

        [JsonConverter(typeof(EffectJsonConverter))]
        public JsonElement TransitionEffects { get; init; }
        public AbilityDto? PhaseAbility { get; init; }
    }

    private sealed class UnitStatsDto : KeyCheckedObject
    {
        public int? MaxHp { get; init; }
        public int? Attack { get; init; }
        public int? Flux { get; init; }
        public double? Haste { get; init; }
        public int? Armor { get; init; }
        public int? MaxMana { get; init; }
        public double? ManaRegen { get; init; }
        public double? CritChance { get; init; }
        public double? CritMultiplier { get; init; }
        public double? Leech { get; init; }
        public int? Range { get; init; }
        public int? MoveTicks { get; init; }
    }

    private sealed class AbilityDto : KeyCheckedObject
    {
        public string? Id { get; init; }
        public string? Name { get; init; }
        public string? Description { get; init; }

        [JsonConverter(typeof(EffectJsonConverter))]
        public JsonElement Effects { get; init; }
    }
}
