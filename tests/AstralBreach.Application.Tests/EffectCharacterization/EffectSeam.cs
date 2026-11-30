using AstralBreach.Application.Ports;
using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Abilities;
using AstralBreach.Domain.Combat.Abilities.Effects;
using AstralBreach.Domain.Combat.Policies;
using AstralBreach.Domain.Combat.Statuses;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Deck;
using AstralBreach.Domain.Events;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Spatial;
using static System.FormattableString;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The only harness code that reads how effects are stored and executed, and builds the services that execute
/// them; <see cref="TriggerSeam"/> does the same for triggers. A rewrite of the effect model adapts these two and
/// nothing else, so the arena, scenarios, recording and golden file stay as they are, and a matching golden
/// proves the new model reproduces the old behavior effect by effect.
/// </summary>
internal static class EffectSeam
{
    /// <summary>The tick service, wired as the battle factory wires it.</summary>
    public static ICombatTickService NewTickService() =>
        new CombatTickService(new TargetingPolicyResolver(), new MovementPolicyResolver(new AStarHexPathfinder()), NewExecutor());

    /// <summary>
    /// A battle against the arena's encounter, wired as the battle factory wires one: its own event bus, the
    /// effect executor its triggers run through, and every status handler.
    /// </summary>
    public static BattleAggregate NewBattle(
        IContentCatalog catalog,
        DeckAggregate deck,
        IRandomNumberGenerator rng,
        int commanderHp,
        IReadOnlyList<RelicDefinition> relics,
        IReadOnlyList<ItemDefinition> commanderItems)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        return new BattleAggregate(
            grid: new BattlefieldGrid(),
            deck: deck,
            eventBus: new SynchronousDomainEventBus(),
            rng: rng,
            effectRegistry: NewExecutor(),
            statusHandlers: [new PlasmaBurnHandler(), new RiftBleedHandler(), new StasisHandler(), new OverloadHandler(), new BlightHandler()],
            unitCatalog: catalog.Units,
            augmentCatalog: catalog.Augments,
            encounter: catalog.GetEncounter(ArenaUnits.EncounterId),
            commanderDef: catalog.GetUnit(ArenaUnits.Commander),
            commanderStartingHp: commanderHp,
            relics: relics,
            commanderMaxHpOverride: null,
            commanderItems: commanderItems,
            breachDepth: 0,
            actNumber: 1,
            floorIndex: 0,
            sectorModifier: SectorModifier.None);
    }

    /// <summary>Plays a card from the hand through the card play service, as the battle screen and the bot do.</summary>
    public static void PlayCard(BattleAggregate battle, CardInstanceId card, HexCoord? targetHex, PlayNotes notes)
    {
        HarnessFaultException.ThrowIfNull(notes);
        CardPlayOutcome outcome = new CardPlayService(NewExecutor()).PlayCard(battle, card, targetHex);
        string unit = outcome.AffectedUnitId is UnitId id ? Invariant($"{id.Value}") : "-";
        notes.Add(Invariant($"{outcome.Error} promoted={outcome.WasPromotion} unit={unit}"));
    }

    public static IReadOnlyList<EffectAddress> AllEffects(IContentCatalog catalog)
    {
        ArgumentNullException.ThrowIfNull(catalog);
        var addresses = new List<EffectAddress>();
        foreach (KeyValuePair<AugmentDefId, TriggerDefinition> augment in catalog.Augments.OrderBy(a => a.Key.Value, StringComparer.Ordinal))
        {
            AddAll(addresses, EffectOwner.Augment, augment.Key.Value, augment.Value.Effects.Count);
        }

        foreach (KeyValuePair<UnitDefId, UnitDefinition> unit in catalog.Units.OrderBy(u => u.Key.Value, StringComparer.Ordinal))
        {
            AddAll(addresses, EffectOwner.Unit, unit.Key.Value, unit.Value.ActiveAbility?.Effects.Count ?? 0);
        }

        foreach (KeyValuePair<CardDefId, CardDefinition> card in catalog.Cards.OrderBy(c => c.Key.Value, StringComparer.Ordinal))
        {
            AddAll(addresses, EffectOwner.Card, card.Key.Value, card.Value.OrderEffects?.Count ?? 0);
        }

        return addresses;
    }

    public static void Execute(IContentCatalog catalog, EffectAddress address, EffectInvocation invocation)
    {
        HarnessFaultException.ThrowIfNull(invocation);
        var context = new EffectExecutionContext(
            Battle: invocation.Battle,
            SourceUnit: invocation.Source,
            SourceFaction: invocation.SourceFaction,
            PrimaryTarget: invocation.PrimaryTarget,
            TargetHex: invocation.TargetHex,
            IsAbilityEffect: true,
            SourceHex: invocation.SourceHex,
            XValue: invocation.XValue);
        NewExecutor().ExecuteEffects([Find(catalog, address)], context);
    }

    // The executor the battle factory builds, for a battle's triggers, the tick service and the card play service.
    private static AbilityEffectRegistry NewExecutor() => new();

    private static EffectSpec Find(IContentCatalog catalog, EffectAddress address) => address.Owner switch
    {
        EffectOwner.Augment => catalog.GetAugment(new AugmentDefId(address.OwnerId)).Effects[address.Index],
        EffectOwner.Unit => catalog.GetUnit(new UnitDefId(address.OwnerId)).ActiveAbility!.Effects[address.Index],
        EffectOwner.Card => catalog.GetCard(new CardDefId(address.OwnerId)).OrderEffects![address.Index],
        _ => throw new HarnessFaultException($"The harness has no owner kind {address.Owner}.")
    };

    private static void AddAll(List<EffectAddress> addresses, EffectOwner owner, string ownerId, int count)
    {
        for (int i = 0; i < count; i++)
        {
            addresses.Add(new EffectAddress(owner, ownerId, i));
        }
    }
}
