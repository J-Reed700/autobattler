using System.Numerics;
using PixelForge.Anatomy;
using PixelForge.Rigging;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Humans;

/// <summary>
/// Armour pieces that follow a <see cref="HumanSkeleton"/>'s bones: shells a little larger than the limb or torso
/// they cover, placed with hard seams so each plate reads as a separate piece over the body.
/// </summary>
public static class ArmourKit
{
    /// <summary>
    /// A breastplate shaped like the ribcage it covers, broad across the chest and drawn in at the waist, with flat
    /// bevelled faces that take hard cel bands, a raised keel down the centre and a reactor gem.
    /// </summary>
    public static void Cuirass(ModelBuilder model, HumanSkeleton skeleton, (MaterialSlot Shell, MaterialSlot Keel, float Size) style, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth * style.Size;
        float span = g * skeleton.Build.Proportions.Shoulders;
        skeleton.TorsoFrame(model).NewGroup().WithPattern(pattern)
            .TaperedBox(new Vector3(0f, 0.015f, 0f) * h, new Vector3(0.145f * span, 0.185f, 0.1f * g) * h, 1.3f, 0.06f * h, style.Shell)
            .WithPattern(null)
            .Tube(new Vector3(0f, 0.16f, 0.127f * g) * h, new Vector3(0f, -0.12f, 0.104f * g) * h, 0.012f * h, 0.012f * h, style.Keel)
            .Crystal(new Vector3(0f, 0.06f, 0.125f * g) * h, new Vector3(0.03f, 0.042f, 0.018f) * h, MaterialSlot.Energy);
    }

    /// <summary>Overlapping lames around the waist, then a belt.</summary>
    public static void Faulds(ModelBuilder model, HumanSkeleton skeleton, MaterialSlot lames, MaterialSlot belt)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float w = skeleton.Build.Breadth;
        Spine spine = skeleton.Spine;
        new SculptBuilder(model).NewGroup()
            .Ellipsoid(spine.Waist + (new Vector3(0f, 0.02f, 0f) * h), new Vector3(0.15f * w, 0.04f, 0.115f * w) * h, lames, spine.TorsoRotation)
            .Ellipsoid(spine.Waist - (new Vector3(0f, 0.06f, 0f) * h), new Vector3(0.16f * w, 0.04f, 0.12f * w) * h, lames, spine.TorsoRotation);
        Belt(model, skeleton, belt);
    }

    public static void Belt(ModelBuilder model, HumanSkeleton skeleton, MaterialSlot belt)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float w = skeleton.Build.Breadth;
        skeleton.PelvisFrame(model).NewGroup()
            .Ellipsoid(new Vector3(0f, 0.065f, 0f) * h, new Vector3(0.165f * w, 0.032f, 0.115f * w) * h, belt)
            .RoundBox(new Vector3(0f, 0.065f, 0.112f * w) * h, new Vector3(0.03f, 0.026f, 0.012f) * h, 0.008f * h, MaterialSlot.Trim);
    }

    /// <summary>Layered shoulder caps, each lower one wider and tipped further out.</summary>
    public static void Pauldron(ModelBuilder model, HumanSkeleton skeleton, Limb arm, (MaterialSlot Plate, MaterialSlot Edge, float Size) style)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(arm);
        float h = skeleton.Build.Height * style.Size;
        float side = MathF.Sign(arm.Root.X - skeleton.Spine.Chest.X);
        Quaternion torso = skeleton.Spine.TorsoRotation;
        Vector3 Out(float x, float y) => arm.Root + Vector3.Transform(new Vector3(x * side, y, 0f) * h, torso);
        new SculptBuilder(model).NewGroup()
            .Ellipsoid(Out(0.015f, 0.03f), new Vector3(0.1f, 0.075f, 0.1f) * h, style.Plate, torso * Rotations.AboutZ(-20f * side))
            .Ellipsoid(Out(0.04f, -0.03f), new Vector3(0.095f, 0.05f, 0.095f) * h, style.Plate, torso * Rotations.AboutZ(-30f * side))
            .Ellipsoid(Out(0.05f, -0.07f), new Vector3(0.085f, 0.035f, 0.085f) * h, style.Edge, torso * Rotations.AboutZ(-35f * side));
    }

    /// <summary>Plate over the upper arm, a round elbow cop and a forearm vambrace.</summary>
    public static void ArmHarness(ModelBuilder model, HumanSkeleton skeleton, Limb arm, (MaterialSlot Plate, MaterialSlot Joint, float Size) style)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(arm);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth * style.Size;
        new SculptBuilder(model)
            .Tube(arm.AlongUpper(0.14f), arm.AlongUpper(0.9f), 0.068f * g * h, 0.056f * g * h, style.Plate)
            .Sphere(arm.Joint, 0.054f * g * h, style.Joint);
        new SculptBuilder(model).Tube(arm.AlongLower(0.2f), arm.End, 0.056f * g * h, 0.045f * g * h, style.Plate);
    }

    public static void Vambrace(ModelBuilder model, HumanSkeleton skeleton, Limb arm, MaterialSlot plate)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(arm);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        new SculptBuilder(model).Tube(arm.AlongLower(0.2f), arm.End, 0.056f * g * h, 0.045f * h, plate);
    }

    /// <summary>An armoured fist over the hand, with a flared cuff at the wrist.</summary>
    public static void Gauntlet(ModelBuilder model, HumanSkeleton skeleton, Limb arm, MaterialSlot plate)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(arm);
        float u = skeleton.Build.HandUnit;
        new SculptBuilder(model)
            .RoundBox(arm.Beyond(HandGrip.FistOffset * u), new Vector3(0.042f, 0.047f, 0.036f) * u, 0.02f * u, plate, Rotations.AimY(arm.LowerDirection))
            .Tube(arm.AlongLower(0.78f), arm.Beyond(0.005f * u), 0.04f * u, 0.046f * u, plate);
    }

    /// <summary>
    /// A cuisse over the thigh, a knee cop and a greave down to the ankle. The cuisse sits a little forward of the bone
    /// and full enough to swallow the thigh's muscle belly, which would otherwise push through it as a dark patch.
    /// </summary>
    public static void LegHarness(ModelBuilder model, HumanSkeleton skeleton, Limb leg, (MaterialSlot Plate, MaterialSlot Joint, float Size) style)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(leg);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth * style.Size;
        var forward = new Vector3(0f, 0f, 0.012f * h);
        new SculptBuilder(model)
            .Tube(leg.AlongUpper(0.12f) + forward, leg.AlongUpper(0.9f) + forward, 0.112f * g * h, 0.075f * g * h, style.Plate)
            .Ellipsoid(leg.Joint + (new Vector3(0f, 0.01f, 0.04f) * h), new Vector3(0.06f, 0.055f, 0.045f) * g * h, style.Joint);
        Greave(model, skeleton, leg, style.Plate);
    }

    /// <summary>A greave shaped to the calf, full below the knee and drawn in to the ankle, over a boot.</summary>
    public static void Greave(ModelBuilder model, HumanSkeleton skeleton, Limb leg, MaterialSlot plate)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(leg);
        float h = skeleton.Build.Height;
        float g = skeleton.Build.Girth;
        new SculptBuilder(model)
            .Tube(leg.AlongLower(0.08f), leg.AlongLower(0.38f), 0.06f * g * h, 0.066f * g * h, plate)
            .Tube(leg.AlongLower(0.38f), leg.End, 0.066f * g * h, 0.047f * h, plate, 0.02f * h);
        Boot(model, skeleton, leg, plate);
    }

    /// <summary>
    /// A boot or sabaton pointing where the knee does: a sole block that swallows the whole foot, so no toe or heel
    /// of the body beneath pokes through as a crease, and a shaft drawn in at the ankle.
    /// </summary>
    public static void Boot(ModelBuilder model, HumanSkeleton skeleton, Limb leg, MaterialSlot material)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        ArgumentNullException.ThrowIfNull(leg);
        float h = skeleton.Build.Height;
        float f = skeleton.Build.FootUnit;
        Vector3 toes = HumanSkeleton.ToesOf(leg);
        Vector3 sole = (leg.End + (toes * 0.055f * f)) with { Y = 0.046f * f };
        new SculptBuilder(model)
            .RoundBox(sole, new Vector3(0.056f, 0.046f, 0.124f) * f, 0.03f * f, material, Rotations.Heading(toes))
            .Tube(leg.AlongLower(0.6f), leg.End + (new Vector3(0f, -0.02f, 0f) * h), 0.05f * h, 0.046f * h, material, 0.015f * h);
    }

    /// <summary>
    /// A tabard's fall below the belt: a front and a back panel, open at the sides. Each hangs from the belt and swings
    /// out just past whichever thigh reaches furthest its way, so a leg in a stance passes beside the cloth instead of
    /// pushing through it.
    /// </summary>
    public static void Tabard(ModelBuilder model, HumanSkeleton skeleton, float length, MaterialSlot material)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(skeleton);
        TabardPanel(model, skeleton, (length, 1f), material);
        TabardPanel(model, skeleton, (length, -1f), material);
    }

    /// <summary>A robe's skirt flaring from the hips with pleated drapery folds, for a figure standing with its feet together.</summary>
    public static void Skirt(ModelBuilder model, HumanSkeleton skeleton, (float Length, float Flare) cut, MaterialSlot material, SurfacePattern? pattern = null)
    {
        ArgumentNullException.ThrowIfNull(skeleton);
        float h = skeleton.Build.Height;
        float w = skeleton.Build.Breadth;
        float top = 0.17f * w;
        float hem = top + cut.Flare;
        float length = cut.Length;
        float mid = float.Lerp(hem, top, 0.55f);
        Vector2 P(float radius, float y) => new Vector2(radius, y) * h;
        skeleton.PelvisFrame(model).NewGroup().WithPattern(pattern).FlutedLathe(
            new Vector3(0f, 0.08f - length, 0f) * h,
            [P(hem, 0f), P(mid, length * 0.45f), P(top, length), P(top - 0.03f, length), P(mid - 0.03f, length * 0.45f), P(hem - 0.03f, 0f)],
            0.016f * h,
            8,
            material,
            0.008f * h);
    }

    private static void TabardPanel(ModelBuilder model, HumanSkeleton skeleton, (float Length, float Side) cut, MaterialSlot material)
    {
        const float ThighClearance = 0.1f;
        float h = skeleton.Build.Height;
        float w = skeleton.Build.Breadth;
        Vector3 top = skeleton.Spine.Pelvis + (new Vector3(0f, 0.07f, 0.115f * w * cut.Side) * h);
        float hemY = top.Y - (cut.Length * h);
        float right = ThighDepthAt(skeleton.RightLeg, hemY);
        float left = ThighDepthAt(skeleton.LeftLeg, hemY);
        float outermost = cut.Side > 0f ? MathF.Max(right, left) : MathF.Min(right, left);
        var hem = new Vector3(0f, hemY, outermost + (cut.Side * ThighClearance * h));
        Vector3 along = top - hem;
        var panel = new TaperedBoxShape(new Vector3(0.115f * w * h, along.Length() * 0.5f, 0.012f * h), 0.82f, 0.008f * h);
        model.Add(new SdfPart(panel, (top + hem) * 0.5f, Rotations.Broadside(along, Vector3.UnitZ * cut.Side), material));
    }

    /// <summary>How far forward the thigh's bone runs at a given height: the depth a tabard panel must clear.</summary>
    private static float ThighDepthAt(Limb leg, float y)
    {
        float drop = leg.Root.Y - leg.Joint.Y;
        float t = drop > 1e-4f ? Math.Clamp((leg.Root.Y - y) / drop, 0f, 1f) : 0f;
        return float.Lerp(leg.Root.Z, leg.Joint.Z, t);
    }
}
