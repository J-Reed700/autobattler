using AstralBreach.Domain.Content;
using AstralBreach.Domain.Content.Stats;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// What an augment adds to the unit it is attached to, as one line under its name in the unit inspector, e.g.
/// "+2 ATK · +1 RNG · PROMOTES".
/// </summary>
public static class AttachmentBonusText
{
    /// <summary>Each bonus <paramref name="attachment"/> adds, joined with " · "; null for an attachment that adds none.</summary>
    public static string? For(TriggerAttachment attachment)
    {
        ArgumentNullException.ThrowIfNull(attachment);
        var parts = new List<string>();
        StatModifier bonuses = attachment.StatBonuses;
        StatModifierText.AppendCore(parts, bonuses);
        StatModifierText.AddDecimal(parts, bonuses.Haste, "HST");
        StatModifierText.AddPercent(parts, bonuses.Leech, "LEECH");
        StatModifierText.AddInt(parts, bonuses.Range, "RNG");
        StatModifierText.AddInt(parts, attachment.Thorns, "THORNS");
        if (attachment.Shield > 0) StatModifierText.AddInt(parts, attachment.Shield, "SHD");
        if (attachment.PromotesTarget) parts.Add("PROMOTES");
        return parts.Count > 0 ? string.Join(" · ", parts) : null;
    }
}
