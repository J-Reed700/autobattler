using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>The glossary entries the dossier's badges open.</summary>
internal static class DossierGlossaryIds
{
    /// <summary>The entry on legendary heroes.</summary>
    public const string LegendaryHero = "legendary_hero";

    /// <summary>The entry on promotion tiers.</summary>
    public const string Ascension = "ascension";

    /// <summary>The entry on reforming units.</summary>
    public const string Reforming = "reforming";

    /// <summary>The entry on thorns.</summary>
    public const string Thorns = "thorns";

    /// <summary>The entry on freezing.</summary>
    public const string Freeze = "freeze";

    /// <summary>The entry on Stars.</summary>
    public const string Stars = "stars";

    /// <summary>The entry on fractured cards.</summary>
    public const string Fracture = "fracture";

    /// <summary>The entry on the armament slot <paramref name="slotCategory"/>: weapon, armor or aura, and augment for any other.</summary>
    public static string Slot(string slotCategory)
    {
        ArgumentNullException.ThrowIfNull(slotCategory);
        return slotCategory.Trim().ToLowerInvariant() switch
        {
            "weapon" => "weapon",
            "armor" => "armor",
            "aura" => "aura",
            _ => "augment"
        };
    }

    /// <summary>The entry on <paramref name="trait"/>, e.g. "trait_aegis".</summary>
    public static string Trait(UnitTrait trait) => $"trait_{trait.ToString().ToLowerInvariant()}";

    /// <summary>The entry on <paramref name="status"/>.</summary>
    public static string Status(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => "plasma_burn",
        StatusType.RiftBleed => "rift_bleed",
        StatusType.Stasis => "stasis",
        StatusType.Overload => "overload",
        StatusType.Blight => "blight",
        _ => "stasis"
    };

    /// <summary>The entry on <paramref name="archetype"/>; a Swarm unit's opens the Swarm trait's.</summary>
    public static string Archetype(MovementArchetype archetype) => archetype switch
    {
        MovementArchetype.Bulwark => "bulwark",
        MovementArchetype.Vanguard => "vanguard",
        MovementArchetype.Skirmisher => "skirmisher",
        MovementArchetype.PhaseStalker => "phase_stalker",
        MovementArchetype.Anchor => "anchor",
        MovementArchetype.Swarm => "trait_swarm",
        _ => "vanguard"
    };
}
