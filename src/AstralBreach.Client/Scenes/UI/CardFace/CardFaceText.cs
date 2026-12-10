using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.CardFace;

/// <summary>The words on a card in the hand.</summary>
internal static class CardFaceText
{
    /// <summary>The cue of a card that breaks when played.</summary>
    public const string Fractures = "FRACTURES";

    /// <summary>The cue of a card the player lacks the Energy for.</summary>
    public const string NoEnergy = "NO ENERGY";

    /// <summary>The cue of a card the player has the Energy but not the Ember for.</summary>
    public const string NeedEmber = EmberText.Need;

    /// <summary>The cue of a legendary hero's card, played once.</summary>
    public const string HeroOnce = "HERO · ONCE";

    /// <summary>The cue of a unit card whose unit is reforming.</summary>
    public const string Reforming = "REFORMING";

    /// <summary>The cue of a unit card.</summary>
    public const string PromoteOrDeploy = "PROMOTE / DEPLOY";

    /// <summary>The cue of a banner, played once.</summary>
    public const string BannerOnce = "BANNER · ONCE";

    /// <summary>The type tag <paramref name="typeTag"/> of a hero's card.</summary>
    public static string HeroTag(string typeTag) => $"{typeTag} · HERO";

    /// <summary>The type tag <paramref name="baseTag"/> of <paramref name="card"/>, including hero and promoted star badges.</summary>
    public static string TypeTag(CardSnapshot card, string baseTag)
    {
        ArgumentNullException.ThrowIfNull(card);
        string tag = card.Profile.IsHero ? HeroTag(baseTag) : baseTag;
        return CardStartingTierText.WithBadge(tag, card.Loadout.StartingTier);
    }

    /// <summary>An Ember cost of <paramref name="embers"/>.</summary>
    public static string EmberCost(int embers) => EmberText.Cost(embers);

    /// <summary>A grant of <paramref name="embers"/> Ember.</summary>
    public static string EmbersGranted(int embers) => EmberText.Granted(embers);

    /// <summary>The loadout line of a card carrying <paramref name="gearCount"/> items and no enchantment.</summary>
    public static string Gear(int gearCount) => $"GEAR ×{gearCount}";

    /// <summary>The loadout line of a card carrying <paramref name="gearCount"/> items and <paramref name="enchantment"/>.</summary>
    public static string GearAndEnchantment(int gearCount, string enchantment) =>
        $"GEAR ×{gearCount} · {enchantment}".ToUpperInvariant();

    /// <summary>The loadout line of a card carrying <paramref name="enchantment"/> and no gear.</summary>
    public static string Enchantment(string enchantment) => enchantment.ToUpperInvariant();
}
