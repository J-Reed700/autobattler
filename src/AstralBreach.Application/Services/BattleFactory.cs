using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Battle.Setup;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Services;

/// <summary>
/// Builds battle sessions from a setup. It resolves the setup's content from the catalog, creates the aggregate on
/// the standard board with its mode controller and the policies they share, and records the battle's events from
/// the first one.
/// </summary>
public sealed class BattleFactory
{
    private readonly IContentCatalog _catalog;

    public BattleFactory(IContentCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    /// <summary>
    /// The standard board layout, built once so a client can lay out its default scene before a battle exists.
    /// </summary>
    public static BattleBoardSnapshot Board { get; } = BoardFor(BattlefieldLayout.Standard7x6);

    /// <summary>The board snapshot for <paramref name="layout"/>.</summary>
    public static BattleBoardSnapshot BoardFor(BattlefieldLayout layout) => BattleBoardSnapshot.Of(CreateGrid(layout));

    public BattleSession CreateBattle(BattleSetupConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        var rng = new DeterministicRng(config.Seed);
        BattleSetup setup = CreateSetup(config);
        BattlefieldGrid grid = CreateGrid(setup.Encounter.BoardLayout);
        var pathfinder = new AStarHexPathfinder();
        var eventBus = new SynchronousDomainEventBus();
        // Registered before the aggregate exists so the setup events its constructor flushes are recorded too.
        var eventRecorder = new BattleEventRecorder();
        eventBus.RegisterListener(eventRecorder);
        var effectExecutor = new EffectExecutor();

        var battle = new BattleAggregate(
            new BattleServices(grid, new DeckAggregate(BuildCardInstances(config.Deck), rng), eventBus, rng, effectExecutor, CreateStatusHandlers()),
            setup);

        var targetingResolver = new TargetingPolicyResolver();
        var movementResolver = new MovementPolicyResolver(pathfinder);
        IBattleModeController modeController = CreateModeController(config, effectExecutor, targetingResolver, movementResolver);

        var snapshotBuilder = new BattleSnapshotBuilder(battle, targetingResolver, _catalog.Units, _catalog.Augments);
        var previewer = new BattlePreviewer(battle, targetingResolver, movementResolver, _catalog.Units);
        return new BattleSession(battle, modeController, snapshotBuilder, previewer, eventRecorder);
    }

    private static BattlefieldGrid CreateGrid(BattlefieldLayout layout) => new(layout);

    private BattleSetup CreateSetup(BattleSetupConfig config)
    {
        EncounterDefinition encounter = _catalog.GetEncounter(config.Encounter.EncounterId);
        return new(
            encounter,
            SectorOf(config.Encounter),
            new BattleCommander(
                _catalog.GetUnit(config.Commander.UnitId),
                config.Commander.CurrentHp,
                config.Commander.RunMaxHp,
                ResolveItems(config.Commander.EquippedItemIds)),
            config.RelicIds.Select(_catalog.GetRelic).ToList(),
            _catalog.Units,
            _catalog.Augments,
            encounter.DoctrineId is DoctrineDefId doctrine ? _catalog.GetDoctrine(doctrine) : null);
    }

    /// <summary>A battle is fought in one of the run's acts, which the sector's scaling is set for.</summary>
    private static BattleSector SectorOf(BattleEncounterSetup encounter) =>
        RunActs.IsAct(encounter.ActNumber)
            ? new BattleSector(encounter.ActNumber, encounter.FloorIndex, encounter.BreachDepth, encounter.SectorModifier)
            : throw new ArgumentOutOfRangeException(
                nameof(encounter), encounter.ActNumber, $"{encounter.ActNumber} is not an act; {RunActs.PlayedRange}.");

    private List<ItemDefinition> ResolveItems(IReadOnlyList<ItemDefId> itemIds) => itemIds.Select(_catalog.GetItem).ToList();

    private static IReadOnlyList<IStatusEffectHandler> CreateStatusHandlers() =>
    [
        new PlasmaBurnHandler(),
        new RiftBleedHandler(),
        new StasisHandler(),
        new OverloadHandler(),
        new BlightHandler()
    ];

    private static IBattleModeController CreateModeController(
        BattleSetupConfig config,
        IEffectExecutor effectExecutor,
        TargetingPolicyResolver targetingResolver,
        MovementPolicyResolver movementResolver)
    {
        var cardPlayService = new CardPlayService(effectExecutor);
        var tickService = new CombatTickService(targetingResolver, movementResolver, effectExecutor);

        return config.Mode switch
        {
            BattleModeKind.TacticalClash => new TacticalPulseModeController(cardPlayService, tickService, config.PulseDurationTicks),
            BattleModeKind.RealtimeBlitz => new RealtimeBlitzModeController(cardPlayService, tickService, config.PulseDurationTicks),
            _ => throw new ArgumentOutOfRangeException(nameof(config), $"Unsupported BattleModeKind: {config.Mode}")
        };
    }

    // Card instances are numbered from 1 in deck order, so a deck always deals the same ids.
    private List<CardInstance> BuildCardInstances(IReadOnlyList<BattleDeckCard> deck) =>
        deck.Select((card, index) => new CardInstance(
                new CardInstanceId(index + 1),
                _catalog.GetCard(card.CardId),
                card.UpgradeLevel,
                card.EnchantmentId.HasValue ? _catalog.GetEnchantment(card.EnchantmentId.Value) : null,
                ResolveItems(card.EquippedItemIds),
                card.StartingTier))
            .ToList();
}
