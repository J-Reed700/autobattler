using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// A won battle's relic and item, the spoils that exclude each other: only one of them can be claimed, unless
/// <see cref="AllowBoth"/> because the battle was an apex battle.
/// </summary>
public sealed record MajorSpoils(RelicDefId? Relic, bool RelicClaimed, ItemDefId? Item, bool ItemClaimed, bool AllowBoth)
{
    /// <summary>Whether the claims made so far keep to the relic or the item, or to both when they're allowed.</summary>
    internal bool ClaimsKeepRelicOrItem => AllowsClaims(RelicClaimed, ItemClaimed);

    /// <summary>Why the relic can't be claimed now, or <see cref="RunOperationError.None"/> when it can.</summary>
    public RunOperationError RelicRefusal => Relic is null ? RunOperationError.RelicRewardUnavailable
        : RelicClaimed ? RunOperationError.RelicAlreadyClaimed
        : !AllowsClaims(relicClaimed: true, ItemClaimed) ? RunOperationError.MajorSpoilAlreadyChosen
        : RunOperationError.None;

    /// <summary>Why the item can't be claimed now, or <see cref="RunOperationError.None"/> when it can.</summary>
    public RunOperationError ItemRefusal => Item is null ? RunOperationError.ItemRewardUnavailable
        : ItemClaimed ? RunOperationError.ItemAlreadyClaimed
        : !AllowsClaims(RelicClaimed, itemClaimed: true) ? RunOperationError.MajorSpoilAlreadyChosen
        : RunOperationError.None;

    /// <summary>Whether the battle dropped both a relic and an item.</summary>
    public bool BothOffered => Relic is not null && Item is not null;

    /// <summary>Whether the relic was forfeited because the one allowed claim went to the item.</summary>
    public bool IsRelicForfeited => RelicRefusal == RunOperationError.MajorSpoilAlreadyChosen;

    /// <summary>Whether the item was forfeited because the one allowed claim went to the relic.</summary>
    public bool IsItemForfeited => ItemRefusal == RunOperationError.MajorSpoilAlreadyChosen;

    /// <summary>Whether neither major spoil can be claimed any more, whatever the reason.</summary>
    public bool IsSettled => RelicRefusal != RunOperationError.None && ItemRefusal != RunOperationError.None;

    /// <summary>The relic-or-item rule: both major spoils may be claimed only when <see cref="AllowBoth"/>.</summary>
    private bool AllowsClaims(bool relicClaimed, bool itemClaimed) => AllowBoth || !(relicClaimed && itemClaimed);
}
