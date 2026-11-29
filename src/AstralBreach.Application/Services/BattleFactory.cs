using AstralBreach.Application.Ports;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Battle.Modes;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Combat.ValueObjects;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Items;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Spatial;

namespace AstralBreach.Application.Services;

public sealed record BattleSetupConfig(
    EncounterDefId EncounterId,
    UnitDefId CommanderUnitId,
    int CommanderCurrentHp,
    IReadOnlyList<CardDefId> DeckCardIds,
    ulong Seed,
    BattleModeKind Mode = BattleModeKind.TacticalClash,
    IReadOnlyList<RelicDefId>? RelicIds = null,
    int PulseDurationTicks = BattleAggregate.DefaultPulseDurationTicks,
    IReadOnlyList<RunCardEntry>? RunDeckCards = null,
    int? CommanderMaxHpOverride = null,
    IReadOnlyList<ItemDefId>? CommanderEquippedItemIds = null,
    int BreachDepth = 0,
    int ActNumber = 1,
    int FloorIndex = 0,
    SectorModifier SectorModifier = SectorModifier.None);

/// <summary>
/// Composition Root helper assembling a complete BattleSession with all SOLID domain policies wired cleanly.
/// </summary>
public sealed class BattleFactory
{
    private readonly IContentCatalog _catalog;

    public BattleFactory(IContentCatalog catalog)
    {
        _catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
    }

    public BattleSession CreateBattle(BattleSetupConfig config)
    {
        ArgumentNullException.ThrowIfNull(config);

        var rng = new DeterministicRng(config.Seed);
        var grid = new BattlefieldGrid();
        var pathfinder = new AStarHexPathfinder();
        var eventBus = new SynchronousDomainEventBus();
        var effectRegistry = new AbilityEffectRegistry();

        IReadOnlyList<IStatusEffectHandler> statusHandlers =
        [
            new PlasmaBurnHandler(),
            new RiftBleedHandler(),
            new StasisHandler(),
            new OverloadHandler(),
            new BlightHandler()
        ];

        List<CardInstance> cardInstances;
        if (config.RunDeckCards is { Count: > 0 } runDeckCards)
        {
            cardInstances = new List<CardInstance>(runDeckCards.Count);
            for (int i = 0; i < runDeckCards.Count; i++)
            {
                RunCardEntry entry = runDeckCards[i];
                CardDefinition cardDef = _catalog.GetCard(entry.CardDefId);
                CardEnchantmentDefinition? enchantment = entry.EnchantmentId.HasValue
                    ? _catalog.GetEnchantment(entry.EnchantmentId.Value)
                    : null;
                IReadOnlyList<ItemDefinition>? equippedItems = entry.EquippedItemIds is { Count: > 0 }
                    ? entry.EquippedItemIds.Select(_catalog.GetItem).ToList()
                    : null;
                cardInstances.Add(new CardInstance(new CardInstanceId(i + 1), cardDef, entry.UpgradeLevel, enchantment, equippedItems));
            }
        }
        else
        {
            cardInstances = new List<CardInstance>(config.DeckCardIds.Count);
            for (int i = 0; i < config.DeckCardIds.Count; i++)
            {
                CardDefinition cardDef = _catalog.GetCard(config.DeckCardIds[i]);
                cardInstances.Add(new CardInstance(new CardInstanceId(i + 1), cardDef));
            }
        }

        var deck = new DeckAggregate(cardInstances, rng);
        EncounterDefinition encounter = _catalog.GetEncounter(config.EncounterId);
        UnitDefinition commanderDef = _catalog.GetUnit(config.CommanderUnitId);

        List<RelicDefinition>? relics = config.RelicIds?
            .Select(_catalog.GetRelic)
            .ToList();

        List<ItemDefinition>? commanderItems = config.CommanderEquippedItemIds is { Count: > 0 }
            ? config.CommanderEquippedItemIds.Select(_catalog.GetItem).ToList()
            : null;

        var battle = new BattleAggregate(
            grid: grid,
            deck: deck,
            eventBus: eventBus,
            rng: rng,
            effectRegistry: effectRegistry,
            statusHandlers: statusHandlers,
            unitCatalog: _catalog.Units,
            augmentCatalog: _catalog.Augments,
            encounter: encounter,
            commanderDef: commanderDef,
            commanderStartingHp: config.CommanderCurrentHp,
            relics: relics,
            commanderMaxHpOverride: config.CommanderMaxHpOverride,
            commanderItems: commanderItems,
            breachDepth: config.BreachDepth,
            actNumber: config.ActNumber,
            floorIndex: config.FloorIndex,
            sectorModifier: config.SectorModifier);

        var cardPlayService = new CardPlayService(effectRegistry);
        var targetingResolver = new TargetingPolicyResolver();
        var movementResolver = new MovementPolicyResolver(pathfinder);
        var tickService = new CombatTickService(targetingResolver, movementResolver, effectRegistry);

        IBattleModeController modeController = config.Mode switch
        {
            BattleModeKind.TacticalClash => new TacticalPulseModeController(cardPlayService, tickService, config.PulseDurationTicks),
            BattleModeKind.RealtimeBlitz => new RealtimeBlitzModeController(cardPlayService, tickService),
            _ => throw new ArgumentOutOfRangeException(nameof(config), $"Unsupported BattleModeKind: {config.Mode}")
        };

        return new BattleSession(battle, modeController, targetingResolver, _catalog.Units, _catalog.Augments);
    }
}
