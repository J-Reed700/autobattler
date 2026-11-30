namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Why a run operation was rejected. <see cref="None"/> means it succeeded. Codes carry no payload:
/// the caller knows which operation it asked for, and the Client owns any wording.
/// </summary>
public enum RunOperationError
{
    None = 0,

    /// <summary>The operation is not allowed in the run's current phase.</summary>
    WrongPhase,
    UnknownBattleMode,
    UnknownCard,
    UnknownItem,
    UnknownEnchantment,
    UnknownAnomalyEvent,
    RunCardNotFound,
    CardCannotEquipItems,
    CardCannotBeEnchanted,
    CardAlreadyUpgraded,
    ItemNotInStash,
    ItemSlotsFull,
    ItemNotEquipped,
    NodeNotReachable,
    UnsupportedNodeType,
    NoActiveBattle,
    BattleStillInProgress,
    NoPendingReward,
    CardAlreadyClaimed,
    RelicRewardUnavailable,
    RelicAlreadyClaimed,
    ItemRewardUnavailable,
    ItemAlreadyClaimed,
    CosmeticRewardUnavailable,
    CosmeticAlreadyClaimed,

    /// <summary>The encounter allows only one of its major spoils (relic or gear), and the other was taken.</summary>
    MajorSpoilAlreadyChosen,
    CardNotOffered,
    RelicNotOffered,
    ItemNotOffered,
    NoActTransition,

    /// <summary>There is no next act, or the supplied map is not for the act that follows.</summary>
    InvalidNextAct,
    NoActiveVault,
    VaultItemUnavailable,
    VaultRelicUnavailable,
    NoActiveArmory,
    NoActiveShop,
    InvalidOfferIndex,
    OfferAlreadyPurchased,
    InsufficientSalvage,
    CardRemovalAlreadyUsed,
    DeckAtMinimumSize,

    /// <summary>The anomaly event supplied is not the one the run is waiting on.</summary>
    AnomalyEventMismatch,
    InvalidChoiceIndex,
}
