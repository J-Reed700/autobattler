using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>What a card says about where it is played, on its face and in its dossier.</summary>
public static class CardTargetRuleText
{
    /// <summary>The cue on a card's face, e.g. "DEPLOY HEX".</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rule"/> is not a defined rule.</exception>
    public static string Cue(CardTargetRule rule) => rule switch
    {
        CardTargetRule.None => "INSTANT",
        CardTargetRule.DeployOrPromoteHex => "DEPLOY / PROMOTE",
        CardTargetRule.EmptyDeployHex => "DEPLOY HEX",
        CardTargetRule.AnyAlly => "TARGET ALLY",
        CardTargetRule.AnyEnemy => "TARGET ENEMY",
        CardTargetRule.AnyUnit => "TARGET UNIT",
        CardTargetRule.AnyHex => "TARGET HEX",
        CardTargetRule.OpenHexForCommander => "MOVE COMMANDER",
        _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "Not a card target rule.")
    };

    /// <summary>The dossier's tag, e.g. "EMPTY DEPLOY HEX".</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="rule"/> is not a defined rule.</exception>
    public static string Tag(CardTargetRule rule) => rule switch
    {
        CardTargetRule.None => "INSTANT",
        CardTargetRule.DeployOrPromoteHex => "DEPLOY / PROMOTE",
        CardTargetRule.EmptyDeployHex => "EMPTY DEPLOY HEX",
        CardTargetRule.AnyAlly => "ANY ALLY",
        CardTargetRule.AnyEnemy => "ANY ENEMY",
        CardTargetRule.AnyUnit => "ANY UNIT",
        CardTargetRule.AnyHex => "ANY HEX",
        CardTargetRule.OpenHexForCommander => "OPEN HEX",
        _ => throw new ArgumentOutOfRangeException(nameof(rule), rule, "Not a card target rule.")
    };
}
