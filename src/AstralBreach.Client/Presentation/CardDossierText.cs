using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>The unit inspector's words for a card: its armament eyebrow, its Stars and target rule tags, and its enchantment.</summary>
public static class CardDossierText
{
    /// <summary>The tag of a card that breaks when played.</summary>
    public const string Fractured = "FRACTURED";

    /// <summary>The body of an enchantment the catalog does not describe.</summary>
    public const string EnchantmentFallback = "Forge-enchanted unit chassis.";

    /// <summary>The eyebrow of an augment card filling the armament slot <paramref name="slot"/>, e.g. "ARMAMENT · WEAPON".</summary>
    public static string ArmamentEyebrow(string slot) => $"ARMAMENT · {slot}";

    /// <summary>The badge of a card whose play grants Stars, after the grant <paramref name="grant"/> itself, e.g. "+★2 STARS".</summary>
    public static string StarsBadge(string grant) => $"{grant} STARS";

    /// <summary>The tag naming where a card following <paramref name="rule"/> is played, e.g. "ANY ALLY".</summary>
    public static string TargetRuleTag(CardTargetRule rule) => TargetRuleName(rule).ToUpperInvariant();

    /// <summary>The title of the card showing the card's enchantment, <paramref name="name"/>.</summary>
    public static string Enchantment(string name) => $"ENCHANT · {name}";

    private static string TargetRuleName(CardTargetRule rule) => rule switch
    {
        CardTargetRule.DeployOrPromoteHex => "Deploy / Promote",
        CardTargetRule.EmptyDeployHex => "Empty Deploy Hex",
        CardTargetRule.AnyAlly => "Any Ally",
        CardTargetRule.AnyEnemy => "Any Enemy",
        CardTargetRule.AnyUnit => "Any Unit",
        CardTargetRule.AnyHex => "Any Hex",
        CardTargetRule.OpenHexForCommander => "Open Hex",
        _ => "Instant"
    };
}
