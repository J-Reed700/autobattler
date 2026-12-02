using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The words on a card in the hand.</summary>
internal static class CardFaceText
{
    /// <summary>The cue of a card that breaks when played.</summary>
    public const string Fractures = "FRACTURES";

    /// <summary>The cue of a card the player lacks the Energy for.</summary>
    public const string NoEnergy = "NO ENERGY";

    /// <summary>The cue of a card the player has the Energy but not the Stars for.</summary>
    public const string NeedStars = "NEED ★";

    /// <summary>The cue of a legendary hero's card, played once.</summary>
    public const string HeroOnce = "HERO · ONCE";

    /// <summary>The cue of a unit card whose unit is reforming.</summary>
    public const string Reforming = "REFORMING";

    /// <summary>The cue of a unit card.</summary>
    public const string PromoteOrDeploy = "PROMOTE / DEPLOY";

    /// <summary>The cue of a banner, played once.</summary>
    public const string BannerOnce = "BANNER · ONCE";

    /// <summary>The type tag of a card of <paramref name="type"/>.</summary>
    public static string TypeTag(CardType type) => type switch
    {
        CardType.Unit => "UNIT",
        CardType.Order => "ORDER",
        CardType.Augment => "AUGMENT",
        CardType.Banner => "BANNER",
        _ => type.ToString().ToUpperInvariant()
    };

    /// <summary>The type tag <paramref name="typeTag"/> of a hero's card.</summary>
    public static string HeroTag(string typeTag) => $"{typeTag} · HERO";

    /// <summary>The cue of a card whose target follows <paramref name="rule"/>.</summary>
    public static string TargetRuleHint(CardTargetRule rule) => rule switch
    {
        CardTargetRule.DeployOrPromoteHex => "DEPLOY / PROMOTE",
        CardTargetRule.EmptyDeployHex => "DEPLOY HEX",
        CardTargetRule.AnyAlly => "TARGET ALLY",
        CardTargetRule.AnyEnemy => "TARGET ENEMY",
        CardTargetRule.AnyUnit => "TARGET UNIT",
        CardTargetRule.AnyHex => "TARGET HEX",
        CardTargetRule.OpenHexForCommander => "MOVE COMMANDER",
        _ => "INSTANT"
    };

    /// <summary>A Star cost of <paramref name="stars"/>.</summary>
    public static string StarCost(int stars) => $"★{stars}";

    /// <summary>A grant of <paramref name="stars"/> Stars.</summary>
    public static string StarsGranted(int stars) => $"+★{stars}";

    /// <summary>The loadout line of a card carrying <paramref name="gearCount"/> items and no enchantment.</summary>
    public static string Gear(int gearCount) => $"GEAR ×{gearCount}";

    /// <summary>The loadout line of a card carrying <paramref name="gearCount"/> items and <paramref name="enchantment"/>.</summary>
    public static string GearAndEnchantment(int gearCount, string enchantment) =>
        $"GEAR ×{gearCount} · {enchantment}".ToUpperInvariant();

    /// <summary>The loadout line of a card carrying <paramref name="enchantment"/> and no gear.</summary>
    public static string Enchantment(string enchantment) => enchantment.ToUpperInvariant();
}
