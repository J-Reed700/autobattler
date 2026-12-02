using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using AstralBreach.Domain.Tests.Combat;

namespace AstralBreach.Domain.Tests.Battle;

/// <summary>
/// Builds a battle from hand-made definitions. Everything a test does not set keeps the default below: a Commander
/// against one Champion at (5,2) in a Skirmish with no doctrine, in Act 1 on floor 0 at Breach Depth 0 with no sector
/// modifier, no relics, items, cards or status handlers, and seed 7. The grid and the bus are exposed so a test can occupy a hex or
/// record events before the battle opens.
/// </summary>
internal sealed class BattleBuilder
{
    public static readonly UnitDefId CommanderId = new("unit_net_commander");
    public static readonly UnitDefId EnemyId = new("unit_net_enemy");

    private readonly Dictionary<UnitDefId, UnitDefinition> _units = new()
    {
        [CommanderId] = new UnitDefinitionBuilder().Named(CommanderId, "Net Commander").OfClass(UnitClass.Commander).Build(),
        [EnemyId] = new UnitDefinitionBuilder().Named(EnemyId, "Net Enemy").Build()
    };

    private readonly Dictionary<AugmentDefId, TriggerDefinition> _augments = [];
    private readonly List<RelicDefinition> _relics = [];
    private readonly List<ItemDefinition> _commanderItems = [];
    private readonly List<CardInstance> _cards = [];
    private List<EnemySpawnSpec> _spawns = [new(EnemyId, 5, 2)];
    private EncounterTier _tier = EncounterTier.Skirmish;
    private bool _isBossEncounter;
    private int _actNumber = 1;
    private int _floorIndex;
    private int _breachDepth;
    private SectorModifier _sectorModifier = SectorModifier.None;
    private int _commanderHp = UnitDefinitionBuilder.DefaultMaxHp;
    private int? _commanderRunMaxHp;
    private IReadOnlyList<IStatusEffectHandler> _statusHandlers = [];
    private IRandomNumberGenerator? _rng;
    private DoctrineDefinition? _doctrine;

    public BattlefieldGrid Grid { get; } = new();

    public SynchronousDomainEventBus Bus { get; } = new();

    /// <summary>Adds <paramref name="definition"/> to the unit catalog, replacing the default unit with its id.</summary>
    public BattleBuilder WithUnit(UnitDefinition definition)
    {
        _units[definition.Id] = definition;
        return this;
    }

    public BattleBuilder WithAugment(AugmentDefId id, TriggerDefinition trigger)
    {
        _augments[id] = trigger;
        return this;
    }

    /// <summary>Replaces the encounter's spawns with <paramref name="spawns"/>.</summary>
    public BattleBuilder WithSpawns(params EnemySpawnSpec[] spawns)
    {
        _spawns = [.. spawns];
        return this;
    }

    public BattleBuilder WithRelic(RelicDefinition relic)
    {
        _relics.Add(relic);
        return this;
    }

    /// <summary>Adds a relic with only <paramref name="modifiers"/>, named by its place among the relics.</summary>
    public BattleBuilder WithRelic(RelicPassiveModifiers modifiers) =>
        WithRelic(new RelicDefinition(new RelicDefId($"relic_net_{_relics.Count}"), "Net Relic", "", FactionTags.Neutral, Modifiers: modifiers));

    public BattleBuilder WithCommanderItem(ItemDefinition item)
    {
        _commanderItems.Add(item);
        return this;
    }

    public BattleBuilder WithCards(params CardInstance[] cards)
    {
        _cards.AddRange(cards);
        return this;
    }

    public BattleBuilder InEncounter(EncounterTier tier, bool isBossEncounter)
    {
        _tier = tier;
        _isBossEncounter = isBossEncounter;
        return this;
    }

    public BattleBuilder AtSector(int actNumber, int floorIndex, int breachDepth, SectorModifier modifier)
    {
        _actNumber = actNumber;
        _floorIndex = floorIndex;
        _breachDepth = breachDepth;
        _sectorModifier = modifier;
        return this;
    }

    /// <summary>Has the commander bring <paramref name="startingHp"/> and, when given, <paramref name="runMaxHp"/> from the run.</summary>
    public BattleBuilder WithCommanderHp(int startingHp, int? runMaxHp)
    {
        _commanderHp = startingHp;
        _commanderRunMaxHp = runMaxHp;
        return this;
    }

    public BattleBuilder WithStatusHandlers(IReadOnlyList<IStatusEffectHandler> handlers)
    {
        _statusHandlers = handlers;
        return this;
    }

    /// <summary>Gives the battle <paramref name="rng"/> in place of the seeded default.</summary>
    public BattleBuilder WithRng(IRandomNumberGenerator rng)
    {
        _rng = rng;
        return this;
    }

    /// <summary>Has the encounter name <paramref name="doctrine"/>, which the spawn marked its bearer carries.</summary>
    public BattleBuilder WithDoctrine(DoctrineDefinition doctrine)
    {
        _doctrine = doctrine;
        return this;
    }

    public BattleAggregate Build()
    {
        IRandomNumberGenerator rng = _rng ?? new DeterministicRng(7UL);
        var encounter = new EncounterDefinition(
            new EncounterDefId("enc_net"), "Net Encounter", _isBossEncounter, _spawns, _tier, DoctrineId: _doctrine?.Id);
        return new BattleAggregate(
            new BattleServices(Grid, new DeckAggregate(_cards, rng), Bus, rng, new EffectExecutor(), _statusHandlers),
            new BattleSetup(
                encounter,
                new BattleSector(_actNumber, _floorIndex, _breachDepth, _sectorModifier),
                new BattleCommander(_units[CommanderId], _commanderHp, _commanderRunMaxHp, _commanderItems),
                _relics,
                _units,
                _augments,
                _doctrine));
    }
}
