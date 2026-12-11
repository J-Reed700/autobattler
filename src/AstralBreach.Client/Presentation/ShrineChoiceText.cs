using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>The button wording on an anomaly shrine choice card.</summary>
internal static class ShrineChoiceText
{
    /// <summary>The button label when the run can take the choice.</summary>
    public const string Choose = "CHOOSE";

    /// <summary>The button label when the choice only upgrades a card and every deck card is already upgraded.</summary>
    public const string AllUpgraded = "ALL UPGRADED";

    /// <summary>The button label for <paramref name="choice"/> given its Domain <paramref name="refusal"/>.</summary>
    public static string ButtonFor(AnomalyChoiceDefinition choice, ShrineChoiceRefusal? refusal)
    {
        ArgumentNullException.ThrowIfNull(choice);
        return refusal switch
        {
            null => Choose,
            ShrineChoiceRefusal.InsufficientSalvage => "NEED " + SalvageAmountText.For(-choice.Resources.SalvageDelta),
            ShrineChoiceRefusal.CardAlreadyUpgraded => AllUpgraded,
            _ => throw new ArgumentOutOfRangeException(nameof(refusal), refusal, "Unhandled shrine choice refusal.")
        };
    }
}
