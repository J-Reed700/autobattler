using AstralBreach.Domain.Content;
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

    /// <summary>The entry on Ember.</summary>
    public const string Ember = "ember";

    /// <summary>The entry on Polarity.</summary>
    public const string Polarity = "polarity";

    /// <summary>The entry on fractured cards.</summary>
    public const string Fracture = "fracture";

    /// <summary>The entry on the armament slot <paramref name="slot"/>.</summary>
    public static string Slot(ArmamentSlot slot) => slot switch
    {
        ArmamentSlot.Augment => "augment",
        ArmamentSlot.Weapon => "weapon",
        ArmamentSlot.Plating => "plating",
        ArmamentSlot.Module => "module",
        _ => throw new ArgumentOutOfRangeException(nameof(slot), slot, "The slot has no glossary entry.")
    };

    /// <summary>The entry on <paramref name="trait"/>, e.g. "trait_aegis".</summary>
    public static string Trait(UnitTrait trait) => trait switch
    {
        UnitTrait.Aegis => "trait_aegis",
        UnitTrait.Flux => "trait_flux",
        UnitTrait.Swarm => "trait_swarm",
        UnitTrait.Blight => "trait_blight",
        UnitTrait.Chrono => "trait_chrono",
        UnitTrait.Reaper => "trait_reaper",
        UnitTrait.Forge => "trait_forge",
        UnitTrait.Eclipse => "trait_eclipse",
        UnitTrait.Kinetic => "trait_kinetic",
        _ => throw new ArgumentOutOfRangeException(nameof(trait), trait, "The trait has no glossary entry.")
    };

    /// <summary>The entry on <paramref name="status"/>.</summary>
    public static string Status(StatusType status) => status switch
    {
        StatusType.PlasmaBurn => "plasma_burn",
        StatusType.RiftBleed => "rift_bleed",
        StatusType.Stasis => "stasis",
        StatusType.Overload => "overload",
        StatusType.Blight => "blight",
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, "The status has no glossary entry.")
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
        _ => throw new ArgumentOutOfRangeException(nameof(archetype), archetype, "The archetype has no glossary entry.")
    };
}
