using System.Numerics;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace PixelForge.Anatomy;

/// <summary>
/// Lays a predator's body over a <see cref="QuadrupedSkeleton"/>: a deep chest tucking to a narrow loin, heavy
/// haunches, shoulder blades, a thick neck, a wedge skull with muzzle, jaw and ears, muscled legs ending in paws,
/// and a tapering tail. <c>coat</c> covers the body and <c>underside</c> the belly, throat and muzzle.
/// </summary>
public static class QuadrupedSculptor
{
    public static void Sculpt(ModelBuilder model, QuadrupedSkeleton skeleton, (MaterialSlot Coat, MaterialSlot Underside) hide)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        float k = skeleton.Size;
        skeleton.BodyFrame(model)
            .Ellipsoid(new Vector3(0f, -0.01f, 0.26f) * k, new Vector3(0.18f, 0.21f, 0.25f) * k, hide.Coat)
            .Ellipsoid(new Vector3(0f, -0.12f, 0.24f) * k, new Vector3(0.13f, 0.12f, 0.18f) * k, hide.Underside, null, 0.05f * k)
            .Ellipsoid(new Vector3(0f, 0.03f, -0.02f) * k, new Vector3(0.14f, 0.15f, 0.2f) * k, hide.Coat, null, 0.08f * k)
            .Ellipsoid(new Vector3(0f, 0.02f, -0.27f) * k, new Vector3(0.16f, 0.17f, 0.17f) * k, hide.Coat, null, 0.07f * k)
            .Pair(new EllipsoidShape(new Vector3(0.05f, 0.14f, 0.1f) * k), new Vector3(0.12f, 0.03f, 0.3f) * k, hide.Coat, Rotations.AboutX(-20f), 0.04f * k)
            .Pair(new EllipsoidShape(new Vector3(0.07f, 0.15f, 0.12f) * k), new Vector3(0.1f, -0.02f, -0.3f) * k, hide.Coat, null, 0.05f * k);
        new SculptBuilder(model).Tube(skeleton.Withers + (Vector3.Transform(new Vector3(0f, -0.04f, -0.02f), skeleton.Facing) * k), skeleton.Head - (Vector3.Transform(new Vector3(0f, 0.02f, 0.06f), skeleton.HeadRotation) * k), 0.15f * k, 0.1f * k, hide.Coat, 0.06f * k);
        Head(model, skeleton, hide);
        Tail(model, skeleton, hide.Coat);
        QuadrupedLegs legs = skeleton.Legs;
        Foreleg(model, legs.FrontRight, k, hide.Coat);
        Foreleg(model, legs.FrontLeft, k, hide.Coat);
        Hindleg(model, legs.HindRight, k, hide.Coat);
        Hindleg(model, legs.HindLeft, k, hide.Coat);
    }

    private static void Head(ModelBuilder model, QuadrupedSkeleton skeleton, (MaterialSlot Coat, MaterialSlot Underside) hide)
    {
        float k = skeleton.Size;
        skeleton.HeadFrame(model)
            .Ellipsoid(Vector3.Zero, new Vector3(0.12f, 0.11f, 0.13f) * k, hide.Coat)
            .Tube(new Vector3(0f, -0.01f, 0.06f) * k, new Vector3(0f, -0.04f, 0.25f) * k, 0.085f * k, 0.05f * k, hide.Coat, 0.04f * k)
            .Tube(new Vector3(0f, -0.075f, 0.03f) * k, new Vector3(0f, -0.09f, 0.21f) * k, 0.06f * k, 0.032f * k, hide.Underside, 0.02f * k)
            .Sphere(new Vector3(0f, -0.025f, 0.28f) * k, 0.028f * k, MaterialSlot.Abyss)
            .Pair(new RoundConeShape(Vector3.Zero, new Vector3(0.03f, 0.1f, -0.03f) * k, 0.04f * k, 0.008f * k), new Vector3(0.07f, 0.07f, -0.04f) * k, hide.Coat, null, 0.015f * k)
            .Pair(new EllipsoidShape(new Vector3(0.022f, 0.014f, 0.016f) * k), new Vector3(0.07f, 0.03f, 0.1f) * k, MaterialSlot.Energy, Rotations.AboutY(25f));
    }

    private static void Tail(ModelBuilder model, QuadrupedSkeleton skeleton, MaterialSlot coat)
    {
        float k = skeleton.Size;
        SculptBuilder body = skeleton.BodyFrame(model);
        body.SplineTube(new Vector3(0f, 0.08f, -0.4f) * k, new Vector3(0f, 0.12f, -0.62f) * k, new Vector3(0f, -0.05f, -0.8f) * k, 0.055f * k, 0.018f * k, coat, 4);
    }

    private static void Foreleg(ModelBuilder model, Limb leg, float k, MaterialSlot coat) =>
        new SculptBuilder(model)
            .Tube(leg.Root, leg.Joint, 0.085f * k, 0.055f * k, coat, 0.04f * k)
            .Ellipsoid(leg.AlongUpper(0.4f), new Vector3(0.08f, 0.11f, 0.085f) * k, coat, Rotations.AimY(leg.UpperDirection), 0.03f * k)
            .Tube(leg.Joint, leg.End, 0.052f * k, 0.038f * k, coat, 0.02f * k)
            .Ellipsoid(leg.End + new Vector3(0f, -0.03f * k, 0f) + (Horizontal(leg.LowerDirection) * 0.03f * k), new Vector3(0.05f, 0.035f, 0.065f) * k, coat, null, 0.02f * k);

    private static void Hindleg(ModelBuilder model, HindLimb leg, float k, MaterialSlot coat)
    {
        Limb thigh = leg.Thigh;
        new SculptBuilder(model)
            .Tube(thigh.Root, thigh.Joint, 0.11f * k, 0.06f * k, coat, 0.04f * k)
            .Ellipsoid(thigh.AlongUpper(0.35f), new Vector3(0.1f, 0.14f, 0.12f) * k, coat, Rotations.AimY(thigh.UpperDirection), 0.04f * k)
            .Tube(thigh.Joint, thigh.End, 0.058f * k, 0.036f * k, coat, 0.02f * k)
            .Tube(thigh.End, leg.Paw, 0.036f * k, 0.032f * k, coat, 0.015f * k)
            .Ellipsoid(leg.Paw, new Vector3(0.05f, 0.035f, 0.065f) * k, coat, null, 0.02f * k);
    }

    private static Vector3 Horizontal(Vector3 direction)
    {
        var flat = new Vector3(direction.X, 0f, direction.Z);
        return flat.LengthSquared() < 1e-6f ? Vector3.Zero : Vector3.Normalize(flat);
    }
}
