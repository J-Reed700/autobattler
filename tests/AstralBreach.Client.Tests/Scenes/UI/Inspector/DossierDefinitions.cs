using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Tests.Scenes.UI.Inspector;

/// <summary>Definitions of the units the dossier is shown for, built by hand so their stats are round.</summary>
internal static class DossierDefinitions
{
    /// <summary>
    /// The railgunner as a Vanguard champion with 20 HP, 20 Attack, 10 Flux, 2 Armor, 1.0 Haste and a range of 1, with no
    /// kit and no words of its own on its tiers.
    /// </summary>
    public static UnitDefinition Plain => new(
        new UnitDefId("railgunner"),
        "Test Unit",
        new UnitProfile(UnitClass.Champion, MovementArchetype.Vanguard, TargetingPriority.Nearest),
        new UnitStats(
            MaxHp: 20,
            new UnitOffense(Attack: 20, Flux: 10, Haste: 1.0, CritChance: 0.0, CritMultiplier: 1.5),
            Armor: 2,
            new UnitMana(Max: 0, Regen: 0.0),
            Leech: 0.0,
            Range: 1,
            MoveTicks: 10),
        Reforming: false,
        new UnitKit([]));

    /// <summary><paramref name="definition"/> casting an ability named <paramref name="name"/>.</summary>
    public static UnitDefinition Casting(this UnitDefinition definition, string name, string description) => definition with
    {
        Kit = definition.Kit with { ActiveAbility = new AbilityDefinition(new AbilityDefId("ab_test"), name, description, []) }
    };

    /// <summary><paramref name="definition"/> listening with innate triggers named <paramref name="names"/>, each described as "Does {name}."</summary>
    public static UnitDefinition ListeningWith(this UnitDefinition definition, params string[] names) => definition with
    {
        Kit = definition.Kit with { InnateTriggers = [.. names.Select(Innate)] }
    };

    private static TriggerDefinition Innate(string name) => new(
        new AugmentDefId("innate_test"),
        name,
        $"Does {name}.",
        new TriggerReaction(string.Empty, TriggerPriority.Innate, OwnerOnly: true, AlliedOnly: false, []),
        new TriggerAttachment());
}
