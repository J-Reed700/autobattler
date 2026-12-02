using AstralBreach.Art.Units.Profile;

namespace AstralBreach.Art.Units.Humans;

/// <summary>Reads what a humanoid carries to decide how it dresses and stands.</summary>
public static class ArchetypeClassifier
{
    public static HumanoidArchetype Classify(UnitLoadout loadout)
    {
        ArgumentNullException.ThrowIfNull(loadout);
        if (loadout.MainHand is WeaponKind.Rifle or WeaponKind.Railgun or WeaponKind.Carbine or WeaponKind.ShoulderCannon)
        {
            return HumanoidArchetype.Marksman;
        }

        if (loadout.MainHand == WeaponKind.Staff || loadout.OffHand == OffHandKind.Orb)
        {
            return HumanoidArchetype.Caster;
        }

        if (loadout.MainHand is WeaponKind.TwinBlades or WeaponKind.Claws || loadout.Head == HeadKind.Hood)
        {
            return HumanoidArchetype.Assassin;
        }

        if (loadout.OffHand is OffHandKind.Shield or OffHandKind.EnergyBarrier || loadout.MainHand == WeaponKind.Lance)
        {
            return HumanoidArchetype.Bulwark;
        }

        return loadout.MainHand is WeaponKind.Hammer or WeaponKind.Gauntlets ? HumanoidArchetype.ForgeSmith : HumanoidArchetype.Vanguard;
    }
}
