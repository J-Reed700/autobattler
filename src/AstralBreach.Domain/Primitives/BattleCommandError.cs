namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Why the battle rejected a command. The domain decides the reason and the client words it: every value the
/// wording needs is either the command's own input or on the battle snapshot the player is looking at.
/// </summary>
public enum BattleCommandError
{
    /// <summary>The command was carried out.</summary>
    None = 0,

    // When a card can be played and what it costs.
    BattleEnded,
    CardsOnlyInCommandPhase,
    CardNotInHand,
    XCostNeedsEnergy,
    NotEnoughEnergy,
    NotEnoughStars,
    InsufficientEnergyOrStars,
    CommanderHpTooLow,

    // Where a unit, banner or augment can go.
    UnitCardNeedsTargetHex,
    HexHeldByOtherUnit,
    HexOutsideDeployZone,
    UnitDeployFailed,
    BannerNeedsTargetHex,
    HexNotOpenDeployHex,
    BannerDeployFailed,
    AugmentNeedsTarget,
    AugmentNeedsLivingAlly,
    AugmentAttachFailed,

    // What an order can target.
    OrderNeedsLivingAlly,
    CannotSacrificeCommander,
    OrderNeedsLivingEnemy,
    OrderNeedsLivingUnit,
    OrderNeedsBoardHex,
    OrderNeedsOpenHexForCommander,

    // The board and pacing commands.
    CommanderStepNotAllowed,
    RepositionNotAllowed,
    ClashPulseNotAllowed,
    NegativeTickCount,
}
