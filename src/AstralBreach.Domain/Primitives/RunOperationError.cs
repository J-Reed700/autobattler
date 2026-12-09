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
    UnknownItem,
    UnknownEnchantment,
    RunCardNotFound,
    CardCannotEquipItems,
    CardCannotBeEnchanted,
    CardAlreadyUpgraded,
    ItemNotInStash,
    ItemSlotsFull,
    ItemNotEquipped,
    NodeNotReachable,

    /// <summary>The act's boss is already awakened, so the pact cannot be struck again.</summary>
    BossAlreadyAwakened,
    NoActiveBattle,
    BattleStillInProgress,
    NoPendingReward,
    CardAlreadyClaimed,
    RelicRewardUnavailable,
    RelicAlreadyClaimed,
    ItemRewardUnavailable,
    ItemAlreadyClaimed,

    /// <summary>The encounter allows only one of its major spoils (relic or gear), and the other was taken.</summary>
    MajorSpoilAlreadyChosen,
    CardNotOffered,
    RelicNotOffered,
    ItemNotOffered,
    NoActTransition,

    /// <summary>There is no next act, or the supplied map is not for the act that follows.</summary>
    InvalidNextAct,

    /// <summary>The current act transition offers no extraction, so the run cannot extract for victory here.</summary>
    ExtractionNotAllowed,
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
    InvalidChoiceIndex,
    CardCannotAscend,
    CardAtMaxTier,
    InsufficientHullHp,
    InvalidSacrificeCard,
    InvalidSacrificeGear,
    InvalidSacrificeRelic,
    StarterRelicProtected,
    TributeNotOffered,
}
