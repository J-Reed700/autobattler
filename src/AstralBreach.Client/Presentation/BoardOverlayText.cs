using System.Globalization;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>The words the board's overlay draws over its hexes: predicted strikes, breaches, hover cues, and floating callouts.</summary>
public static class BoardOverlayText
{
    /// <summary>The badge shown beside a player unit's bars when incoming enemy damage is fatal.</summary>
    public const string Lethal = "LETHAL";

    /// <summary>The status chip label shown on frozen units.</summary>
    public const string FrozenChip = "FRZ";

    /// <summary>The hover cue when nothing is selected and the hovered unit can be dragged.</summary>
    public const string DragOrMove = "DRAG / MOVE";

    public const string PromoteCue = "PROMOTE ★";
    public const string StepHereCue = "STEP HERE";
    public const string MoveHereCue = "MOVE HERE";
    public const string SwapCue = "SWAP";
    public const string DeployCue = "DEPLOY";
    public const string CastCue = "CAST";
    public const string AnchorCue = "ANCHOR";

    public const string ShieldBroken = "SHIELD BROKEN!";
    public const string Frozen = "FROZEN!";

    public static string EquipCue(string slotBadge) => $"EQUIP {slotBadge}";

    public static string CriticalDamage(int amount) => string.Create(CultureInfo.InvariantCulture, $"CRIT! -{amount}");

    public static string ShieldAbsorbed(int amount) => string.Create(CultureInfo.InvariantCulture, $"(-{amount} SHD)");

    public static string Damage(int amount) => string.Create(CultureInfo.InvariantCulture, $"-{amount}");

    public static string ShieldGained(int amount) => string.Create(CultureInfo.InvariantCulture, $"+{amount} SHD");

    public static string Healed(int amount) => string.Create(CultureInfo.InvariantCulture, $"+{amount} HP");

    public static string Promoted(int newTier) => string.Create(CultureInfo.InvariantCulture, $"PROMOTED ★{newTier}!");

    public static string PhaseShift(int phaseNumber) => string.Create(CultureInfo.InvariantCulture, $"PHASE {phaseNumber}!");

    /// <summary>The badge of a strike that deals <paramref name="damage"/>, e.g. "12 DMG".</summary>
    public static string ForStrike(int damage) => string.Create(CultureInfo.InvariantCulture, $"{damage} DMG");

    /// <summary>The badge of an ability that deals <paramref name="damage"/>, e.g. "CAST 12".</summary>
    public static string ForAbility(int damage) => string.Create(CultureInfo.InvariantCulture, $"CAST {damage}");

    /// <summary>The badge of an enemy intent with <paramref name="reason"/> dealing <paramref name="damage"/>.</summary>
    public static string ForIntent(TargetReason reason, int damage, bool willCastAbilitySoon)
    {
        if (reason == TargetReason.Role)
        {
            return willCastAbilitySoon ? ForAbility(damage) : ForStrike(damage);
        }

        string core = reason switch
        {
            TargetReason.Guarded => string.Create(CultureInfo.InvariantCulture, $"GUARD {damage}"),
            TargetReason.Taunted => string.Create(CultureInfo.InvariantCulture, $"TAUNT {damage}"),
            TargetReason.Threat => string.Create(CultureInfo.InvariantCulture, $"AGGRO {damage}"),
            TargetReason.CommanderHunt => string.Create(CultureInfo.InvariantCulture, $"HUNT {damage}"),
            TargetReason.CommanderDefense => string.Create(CultureInfo.InvariantCulture, $"DEFEND {damage}"),
            _ => throw new ArgumentOutOfRangeException(nameof(reason), reason, "Unhandled target reason."),
        };
        return willCastAbilitySoon ? $"CAST · {core}" : core;
    }

    /// <summary>The badge of a breach that opens at pulse <paramref name="spawnPulse"/>, e.g. "BREACH P2".</summary>
    public static string ForBreach(int spawnPulse) => string.Create(CultureInfo.InvariantCulture, $"BREACH P{spawnPulse}");
}
