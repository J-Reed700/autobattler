namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The canonical battle states every effect runs in. <see cref="ArenaSetups"/> and <see cref="ArenaEdgeSetups"/>
/// hold the numbers; each summary says what the state is there to decide.
/// </summary>
internal enum ArenaLayout
{
    /// <summary>Solar. Full roster, damaged and shielded units, statuses, forges, stars and conduit, a boss.</summary>
    Crowded,

    /// <summary>Umbral. Full roster at full health without shields or statuses, casters at the apex tier, no forges yet.</summary>
    Eclipse,

    /// <summary>A few units, no boss, no stars or conduit.</summary>
    Leaderless,

    /// <summary>Solar. The player commander alone.</summary>
    Barren,

    /// <summary>Umbral. The player commander and one ally, no enemies.</summary>
    Dusk,

    /// <summary>
    /// Solar with odd conduit. Tied and shield-decided enemies; an enemy one card's hit above an execute threshold
    /// and one exactly at it; escalated enemies; a construct whose next forge promotes it; a commander with an
    /// execute threshold; and a relic that banks the first kill.
    /// </summary>
    Contest,

    /// <summary>
    /// Umbral with shields and statuses. Tied and shield-decided allies, a commander too hurt to pay a health cost
    /// but behind a shield, a weak enemy with the lower id beside a strong one, and a construct never forged.
    /// </summary>
    Vigil,

    /// <summary>Solar command phase with every trait synergy at its top tier, frail enemies, and a first-kill relic.</summary>
    Synergy,

    /// <summary>The synergy layout one clash pulse in, so energy is banked rather than spent.</summary>
    Surge,

    /// <summary>
    /// Solar with the draw pile run dry, so a draw reshuffles the discard pile. Enemies tied on health plus shield
    /// where only the later one is shielded; an enemy between two execute thresholds; a boss under the commander's
    /// execute threshold but over half of it; two constructs; and a relic that answers promotions.
    /// </summary>
    Brink
}
