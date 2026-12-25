using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;
using AstralBreach.Domain.Run.Picking;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of an in-progress run (<see cref="RunMemento"/>). Kept separate from the memento so a
/// Domain refactor can't silently change the save format; members are declared in file order.
/// </summary>
internal sealed class RunDto
{
    public required RunId RunId { get; init; }
    public required ulong Seed { get; init; }
    public required CommanderDefId CommanderId { get; init; }
    public required BattleModeKind Mode { get; init; }
    public required int ActNumber { get; init; }
    public required int CurrentHp { get; init; }
    public required int MaxHp { get; init; }
    public required int Salvage { get; init; }
    public required RunCardId NextRunCardId { get; init; }
    public required int StepCounter { get; init; }
    public required int BattlesWon { get; init; }
    public required int ElitesDefeated { get; init; }
    public required MapNodeId? CurrentNodeId { get; init; }
    public required IReadOnlyList<MapNodeId> VisitedNodeIds { get; init; }
    public required RunPhase Phase { get; init; }
    public required IReadOnlyList<RunCardDto?> Deck { get; init; }
    public required IReadOnlyList<RelicDefId> Relics { get; init; }
    public required BattleRewardDto? PendingReward { get; init; }
    public required ShopDto? ActiveShop { get; init; }
    public required AnomalyEventDefId? ActiveEventId { get; init; }
    public required RoomOutcomeDto? LastOutcome { get; init; }
    public required IReadOnlyList<ItemDefId> ItemStash { get; init; }
    public required IReadOnlyList<ItemDefId> CommanderEquippedItemIds { get; init; }
    public required ActTransitionDto? PendingActTransition { get; init; }
    public required int BreachDepth { get; init; }
    public required int RarePityOffset { get; init; }
    public required VaultCacheDto? ActiveVault { get; init; }
    public required ArmoryRelayDto? ActiveArmory { get; init; }
    public required ForgeCampDto? ActiveForge { get; init; }
    public required IReadOnlyList<CardDefId> RecentlyOfferedCardIds { get; init; }

    public static RunDto FromDomain(RunMemento memento)
    {
        ArgumentNullException.ThrowIfNull(memento);
        return new RunDto
        {
            RunId = memento.Identity.RunId,
            Seed = memento.Identity.Seed,
            CommanderId = memento.Identity.CommanderId,
            Mode = memento.Identity.Mode,
            ActNumber = memento.Position.ActNumber,
            CurrentHp = memento.Resources.CurrentHp,
            MaxHp = memento.Resources.MaxHp,
            Salvage = memento.Resources.Salvage,
            NextRunCardId = memento.Deck.NextRunCardId,
            StepCounter = memento.Progress.StepCounter,
            BattlesWon = memento.Progress.BattlesWon,
            ElitesDefeated = memento.Progress.ElitesDefeated,
            CurrentNodeId = memento.Position.CurrentNodeId,
            VisitedNodeIds = memento.Position.VisitedNodeIds,
            Phase = memento.Position.Phase,
            Deck = [.. memento.Deck.Cards.Select(RunCardDto.FromDomain)],
            Relics = memento.Loadout.Relics,
            PendingReward = memento.Position.Room.PendingReward is null ? null : BattleRewardDto.FromDomain(memento.Position.Room.PendingReward),
            ActiveShop = memento.Position.Room.Stops.Shop is null ? null : ShopDto.FromDomain(memento.Position.Room.Stops.Shop),
            ActiveEventId = memento.Position.Room.ActiveEventId,
            LastOutcome = memento.Position.Room.LastOutcome is null ? null : RoomOutcomeDto.FromDomain(memento.Position.Room.LastOutcome),
            ItemStash = memento.Loadout.ItemStash,
            CommanderEquippedItemIds = memento.Loadout.CommanderItems,
            PendingActTransition = memento.Position.Room.PendingActTransition is null ? null : ActTransitionDto.FromDomain(memento.Position.Room.PendingActTransition),
            BreachDepth = memento.Identity.BreachDepth,
            RarePityOffset = memento.Offers.RarePityOffset,
            ActiveVault = memento.Position.Room.Stops.Vault is null ? null : VaultCacheDto.FromDomain(memento.Position.Room.Stops.Vault),
            ActiveArmory = memento.Position.Room.Stops.Armory is null ? null : ArmoryRelayDto.FromDomain(memento.Position.Room.Stops.Armory),
            ActiveForge = memento.Position.Room.Stops.Forge is null ? null : ForgeCampDto.FromDomain(memento.Position.Room.Stops.Forge),
            RecentlyOfferedCardIds = memento.Offers.RecentlyOffered
        };
    }

    /// <exception cref="InvalidDataException">The deck or a shop offer list contains a null entry.</exception>
    public RunMemento ToDomain() => new(
        new RunIdentity(RunId, Seed, CommanderId, Mode, BreachDepth),
        new RunResources(CurrentHp, MaxHp, Salvage),
        new RunProgress(BattlesWon, ElitesDefeated, StepCounter),
        new RunDeck([.. SaveDtoLists.ToDomain(Deck, static card => card.ToDomain(), "deck")], NextRunCardId),
        new RunLoadout([.. Relics], [.. ItemStash], [.. CommanderEquippedItemIds]),
        new CardOfferHistory(RarePityOffset, [.. RecentlyOfferedCardIds]),
        new RunPositionMemento(
            ActNumber,
            CurrentNodeId,
            VisitedNodeIds,
            Phase,
            new RunRoomMemento(
                PendingReward?.ToDomain(),
                ActiveEventId,
                LastOutcome?.ToDomain(),
                PendingActTransition?.ToDomain(),
                new RunRoomStops(
                    ActiveShop?.ToDomain(),
                    ActiveVault?.ToDomain(),
                    ActiveArmory?.ToDomain(),
                    ActiveForge?.ToDomain()))));
}
