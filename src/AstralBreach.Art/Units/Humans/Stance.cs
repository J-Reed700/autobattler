using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Anatomy;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// A combat stance built from what the figure carries. The main-hand weapon sets the body and the weapon arm;
/// the off-hand item sets the other arm unless both fists share the haft, <see cref="OffHandOnHaft"/> along it
/// from the main fist. <see cref="WeaponDirection"/> is the way the haft or barrel should point, which the grip
/// then fits to the forearm. Long weapons lean out to the side rather than up, so they widen the frame instead
/// of shrinking the figure to fit their height.
/// </summary>
public sealed record Stance(HumanPose Pose, Vector3 WeaponDirection, float OffHandOnHaft)
{
    /// <summary>The way a second blade in the off hand points, for the stances that carry one; null leaves that fist free.</summary>
    public Vector3? OffHandBlade { get; init; }

    public bool TwoHanded => OffHandOnHaft != 0f;

    public static Stance For(WeaponKind weapon, OffHandKind offHand, int variant = 0)
    {
        Stance stance = ForWeapon(weapon, Math.Abs(variant) % 3);
        return stance.TwoHanded ? stance : stance.WithOffHand(offHand);
    }

    private static Stance ForWeapon(WeaponKind weapon, int variant) => weapon switch
    {
        WeaponKind.Sword => SwordStance(variant),
        WeaponKind.Lance => LanceStance(variant),
        WeaponKind.Hammer => HammerStance(variant),
        WeaponKind.Staff => StaffStance(variant),
        WeaponKind.Greatsword => GreatswordStance(variant),
        WeaponKind.Scythe => ScytheStance(variant),
        WeaponKind.Rifle or WeaponKind.Railgun or WeaponKind.Carbine => RifleStance(variant),
        WeaponKind.TwinBlades => TwinBladeStance(variant),
        WeaponKind.Gauntlets or WeaponKind.Claws => GauntletStance(variant),
        _ => new(Guard, Vector3.UnitY, 0f),
    };

    private static Stance HammerStance(int variant) => new(
        Guard with { RightHand = new(0.42f, 1.3f, 0.1f), RightElbow = new(0.7f, -0.7f, -0.1f), TwistDegrees = variant == 1 ? 16f : variant == 2 ? -6f : 12f },
        new(0.18f, 1f, -0.05f),
        0f);

    private static Stance GreatswordStance(int variant) => new(
        Braced with { RightHand = new(0.3f, 1.12f, 0.26f), TwistDegrees = variant == 1 ? 16f : 12f },
        new(0.45f, 1f, -0.3f),
        -0.15f);

    private static Stance ScytheStance(int variant) => new(
        Braced with { RightHand = new(0.3f, 1.2f, 0.2f), Crouch = variant == 1 ? 0.24f : 0.14f },
        new(0.4f, 1f, -0.15f),
        -0.32f);

    private static Stance GauntletStance(int variant) => new(
        BoxingGuard with { Crouch = variant == 1 ? 0.24f : 0.14f, TwistDegrees = variant == 2 ? -10f : 10f },
        Vector3.UnitY,
        0f);

    private static Stance SwordStance(int variant) => variant switch
    {
        1 => new(Guard with { RightHand = new(0.34f, 1.36f, 0.26f), RightElbow = new(0.6f, -0.6f, -0.2f), TwistDegrees = 16f }, new(0.55f, 0.78f, 0.15f), 0f),
        2 => new(Guard with { RightHand = new(0.46f, 1.04f, 0.20f), RightElbow = new(0.4f, -0.8f, -0.4f), Crouch = 0.20f, TwistDegrees = -8f }, new(0.28f, 0.96f, 0.12f), 0f),
        _ => new(Guard with { RightHand = new(0.44f, 1.14f, 0.14f), RightElbow = new(0.5f, -0.8f, -0.35f) }, new(0.32f, 1f, -0.06f), 0f),
    };

    private static Stance LanceStance(int variant) => variant switch
    {
        1 => new(Guard with { RightHand = new(0.38f, 1.24f, 0.24f), RightElbow = new(0.6f, -0.7f, -0.2f), Crouch = 0.18f }, new(0.75f, 0.55f, 0.22f), 0f),
        _ => new(Guard with { RightHand = new(0.36f, 1.12f, 0.16f), RightElbow = new(0.6f, -0.8f, -0.1f) }, new(0.62f, 0.78f, 0.12f), 0f),
    };

    private static Stance StaffStance(int variant) => variant switch
    {
        1 => new(Upright with { RightHand = new(0.32f, 1.38f, 0.26f), RightElbow = new(0.7f, -0.6f, -0.1f), LeftHand = new(-0.26f, 1.34f, 0.28f), TwistDegrees = 14f }, new(0.18f, 1f, 0.12f), 0f),
        2 => new(Upright with { RightHand = new(0.42f, 1.12f, 0.18f), Crouch = 0.12f, TwistDegrees = -8f }, new(-0.12f, 1f, 0.10f), 0f),
        _ => new(Upright with { RightHand = new(0.38f, 1.2f, 0.16f), RightElbow = new(0.6f, -0.8f, 0f) }, new(0.1f, 1f, 0.06f), 0f),
    };

    private static Stance RifleStance(int variant) => variant switch
    {
        1 => new(PortArms with { Crouch = 0.24f, TwistDegrees = 16f, RightHand = new(0.24f, 1.06f, 0.30f) }, new(-0.55f, 0.80f, 0.22f), 0.3f),
        2 => new(PortArms with { TwistDegrees = 10f, RightHand = new(0.20f, 1.24f, 0.28f) }, new(-0.78f, 0.52f, 0.28f), 0.3f),
        _ => new(PortArms, new(-0.65f, 0.72f, 0.2f), 0.3f),
    };

    private static Stance TwinBladeStance(int variant) => variant switch
    {
        1 => new(Prowl with { Crouch = 0.28f, LeanDegrees = 12f, TwistDegrees = -14f }, new(0.55f, 0.55f, 0.62f), 0f) { OffHandBlade = new(-0.45f, 0.78f, -0.30f) },
        _ => new(Prowl, new(0.55f, 0.35f, 0.75f), 0f) { OffHandBlade = new(-0.4f, 0.8f, -0.3f) },
    };

    private Stance WithOffHand(OffHandKind offHand) => offHand switch
    {
        OffHandKind.Shield or OffHandKind.EnergyBarrier => this with { Pose = Pose with { LeftHand = new(0.02f, 1.2f, 0.36f), LeftElbow = new(-0.8f, -0.5f, 0.1f) } },
        OffHandKind.Orb => this with { Pose = Pose with { LeftHand = new(-0.34f, 1.32f, 0.3f), LeftElbow = new(-0.6f, -0.7f, -0.2f) } },
        _ => this,
    };

    /// <summary>Off foot leading, weight settled, the free fist forward to balance the weapon arm.</summary>
    private static HumanPose Guard { get; } = new HumanPose(new(0.4f, 1.1f, 0.1f), new(-0.26f, 1.16f, 0.2f), new(0.2f, 0f, -0.12f), new(-0.17f, 0f, 0.18f))
    {
        Crouch = 0.12f, TwistDegrees = 12f, LeanDegrees = 4f, HeadTurnDegrees = 2f,
        LeftElbow = new(-0.25f, -0.35f, -1f), RightKnee = new(0.6f, 0f, 0.8f),
    };

    /// <summary>Standing tall beside a planted staff, feet together, the free hand ready to cast.</summary>
    private static HumanPose Upright { get; } = new HumanPose(new(0.38f, 1.2f, 0.16f), new(-0.3f, 1.12f, 0.16f), new(0.14f, 0f, 0.04f), new(-0.13f, 0f, -0.04f))
    {
        Crouch = 0.04f, TwistDegrees = 8f, HeadTurnDegrees = 0f,
        LeftElbow = new(-0.3f, -0.4f, -1f),
    };

    /// <summary>Wide and low behind a two-handed haft carried at the hip and sloped back over the shoulder.</summary>
    private static HumanPose Braced { get; } = new HumanPose(new(0.3f, 1.12f, 0.26f), new(0.1f, 1.04f, 0.32f), new(0.24f, 0f, -0.14f), new(-0.2f, 0f, 0.2f))
    {
        Crouch = 0.16f, TwistDegrees = 15f, LeanDegrees = 5f,
        RightElbow = new(0.7f, -0.6f, -0.2f), LeftElbow = new(-0.4f, -0.8f, 0.2f), RightKnee = new(0.7f, 0f, 0.7f),
    };

    /// <summary>A rifle carried across the chest, muzzle high, trigger hand at the hip and support hand on the fore-grip.</summary>
    private static HumanPose PortArms { get; } = new HumanPose(new(0.22f, 1.14f, 0.28f), new(0f, 1.3f, 0.36f), new(0.19f, 0f, -0.1f), new(-0.17f, 0f, 0.14f))
    {
        Crouch = 0.08f, TwistDegrees = 14f, HeadTurnDegrees = -2f,
        RightElbow = new(0.7f, -0.5f, -0.3f), LeftElbow = new(-0.5f, -0.8f, 0.1f), RightKnee = new(0.5f, 0f, 0.85f),
    };

    /// <summary>Low and coiled, one blade thrust forward and the other held back high.</summary>
    private static HumanPose Prowl { get; } = new HumanPose(new(0.36f, 0.92f, 0.36f), new(-0.22f, 1.26f, 0.3f), new(0.26f, 0f, 0.22f), new(-0.24f, 0f, -0.24f))
    {
        Crouch = 0.4f, LeanDegrees = 16f, TwistDegrees = -8f,
        RightElbow = new(0.6f, -0.4f, -0.6f), LeftElbow = new(-0.7f, -0.6f, -0.2f),
    };

    /// <summary>Fists up at the chin, chin tucked, weight forward.</summary>
    private static HumanPose BoxingGuard { get; } = new HumanPose(new(0.18f, 1.44f, 0.32f), new(-0.1f, 1.48f, 0.38f), new(0.2f, 0f, -0.12f), new(-0.17f, 0f, 0.16f))
    {
        Crouch = 0.15f, TwistDegrees = 10f, LeanDegrees = 6f,
        RightElbow = new(0.5f, -0.8f, -0.1f), LeftElbow = new(-0.5f, -0.8f, 0f), RightKnee = new(0.6f, 0f, 0.8f),
    };
}
