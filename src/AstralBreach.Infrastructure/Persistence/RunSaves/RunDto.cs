using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Infrastructure.Persistence.RunSaves;

/// <summary>
/// Save-file shape of an in-progress run (<see cref="RunMemento"/>). Kept separate from the memento so a
/// Domain refactor can't silently change the save format; members are declared in file order.
/// </summary>
internal sealed class RunDto
{
    public required string RunId { get; init; }
    public required ulong Seed { get; init; }
    public required CommanderDefId CommanderId { get; init; }
    public required BattleModeKind Mode { get; init; }
    public required int ActNumber { get; init; }
    public required int CurrentHp { get; init; }
    public required int MaxHp { get; init; }
    public required int Salvage { get; init; }
    public required int NextRunCardId { get; init; }
    public required int StepCounter { get; init; }
    public required int BattlesWon { get; init; }
    public required int ElitesDefeated { get; init; }
    public required MapNodeId? CurrentNodeId { get; init; }
    public required IReadOnlyList<MapNodeId> VisitedNodeIds { get; init; }
    public required RunPhase Phase { get; init; }
    public required IReadOnlyList<RunCardDto> Deck { get; init; }
    public required IReadOnlyList<RelicDefId> Relics { get; init; }
    public required BattleRewardDto? PendingReward { get; init; }
    public required ShopDto? ActiveShop { get; init; }
    public required AnomalyEventDefId? ActiveEventId { get; init; }
    public required string? LastEventSummary { get; init; }
    public required IReadOnlyList<ItemDefId> ItemStash { get; init; }
    public required IReadOnlyList<ItemDefId> CommanderEquippedItemIds { get; init; }
    public required ActTransitionDto? PendingActTransition { get; init; }
    public required int BreachDepth { get; init; }
    public required int RarePityOffset { get; init; }
    public required VaultCacheDto? ActiveVault { get; init; }
    public required ArmoryRelayDto? ActiveArmory { get; init; }
    public required IReadOnlyList<CardDefId> RecentlyOfferedCardIds { get; init; }
    public required CosmeticDefId? VictoryCosmeticReward { get; init; }

    public static RunDto FromDomain(RunMemento memento)
    {
        ArgumentNullException.ThrowIfNull(memento);
        return new RunDto
        {
            RunId = memento.RunId,
            Seed = memento.Seed,
            CommanderId = memento.CommanderId,
            Mode = memento.Mode,
            ActNumber = memento.ActNumber,
            CurrentHp = memento.CurrentHp,
            MaxHp = memento.MaxHp,
            Salvage = memento.Salvage,
            NextRunCardId = memento.NextRunCardId,
            StepCounter = memento.StepCounter,
            BattlesWon = memento.BattlesWon,
            ElitesDefeated = memento.ElitesDefeated,
            CurrentNodeId = memento.CurrentNodeId,
            VisitedNodeIds = memento.VisitedNodeIds,
            Phase = memento.Phase,
            Deck = [.. memento.Deck.Select(RunCardDto.FromDomain)],
            Relics = memento.Relics,
            PendingReward = memento.PendingReward is null ? null : BattleRewardDto.FromDomain(memento.PendingReward),
            ActiveShop = memento.ActiveShop is null ? null : ShopDto.FromDomain(memento.ActiveShop),
            ActiveEventId = memento.ActiveEventId,
            LastEventSummary = memento.LastEventSummary,
            ItemStash = memento.ItemStash ?? [],
            CommanderEquippedItemIds = memento.CommanderEquippedItemIds ?? [],
            PendingActTransition = memento.PendingActTransition is null ? null : ActTransitionDto.FromDomain(memento.PendingActTransition),
            BreachDepth = memento.BreachDepth,
            RarePityOffset = memento.RarePityOffset,
            ActiveVault = memento.ActiveVault is null ? null : VaultCacheDto.FromDomain(memento.ActiveVault),
            ActiveArmory = memento.ActiveArmory is null ? null : ArmoryRelayDto.FromDomain(memento.ActiveArmory),
            RecentlyOfferedCardIds = memento.RecentlyOfferedCardIds ?? [],
            VictoryCosmeticReward = memento.VictoryCosmeticReward
        };
    }

    /// <exception cref="InvalidDataException">The deck or a shop offer list contains a null entry.</exception>
    public RunMemento ToDomain() => new(
        RunId,
        Seed,
        CommanderId,
        Mode,
        ActNumber,
        CurrentHp,
        MaxHp,
        Salvage,
        NextRunCardId,
        StepCounter,
        BattlesWon,
        ElitesDefeated,
        CurrentNodeId,
        VisitedNodeIds,
        Phase,
        SaveDtoLists.ToDomain(Deck, static card => card.ToDomain(), "deck"),
        Relics,
        PendingReward?.ToDomain(),
        ActiveShop?.ToDomain(),
        ActiveEventId,
        LastEventSummary,
        ItemStash,
        CommanderEquippedItemIds,
        PendingActTransition?.ToDomain(),
        BreachDepth,
        RarePityOffset,
        ActiveVault?.ToDomain(),
        ActiveArmory?.ToDomain(),
        RecentlyOfferedCardIds,
        VictoryCosmeticReward);
}
