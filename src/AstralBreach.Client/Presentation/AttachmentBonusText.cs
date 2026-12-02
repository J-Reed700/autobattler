using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// What an augment adds to the unit it is attached to, as one line under its name in the unit inspector, e.g.
/// "+2 ATK · +1 RNG · PROMOTES".
/// </summary>
public static class AttachmentBonusText
{
    /// <summary>A haste or leech bonus no larger than this adds nothing worth a word.</summary>
    private const double NegligibleBonus = 1e-6;

    /// <summary>Each bonus <paramref name="attachment"/> adds, joined with " · "; null for an attachment that adds none.</summary>
    public static string? For(TriggerAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        var parts = new List<string>();
        StatModifier bonuses = attachment.StatBonuses;
        if (bonuses.MaxHp != 0) parts.Add($"+{bonuses.MaxHp} HP");
        if (bonuses.Attack != 0) parts.Add($"+{bonuses.Attack} ATK");
        if (bonuses.Flux != 0) parts.Add($"+{bonuses.Flux} FLX");
        if (bonuses.Armor != 0) parts.Add($"+{bonuses.Armor} ARM");
        if (Math.Abs(bonuses.Haste) > NegligibleBonus) parts.Add($"+{bonuses.Haste.ToString("0.0#", CultureInfo.InvariantCulture)} HST");
        if (Math.Abs(bonuses.Leech) > NegligibleBonus) parts.Add($"+{(int)Math.Round(bonuses.Leech * 100.0)}% LEECH");
        if (bonuses.Range != 0) parts.Add($"+{bonuses.Range} RNG");
        if (attachment.Thorns != 0) parts.Add($"+{attachment.Thorns} THORNS");
        if (attachment.Shield > 0) parts.Add($"+{attachment.Shield} SHD");
        if (attachment.PromotesTarget) parts.Add("PROMOTES");
        return parts.Count > 0 ? string.Join(" · ", parts) : null;
    }
}
