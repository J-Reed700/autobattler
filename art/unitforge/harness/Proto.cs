using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Rendering;
using PixelForge.Rigging;
using PixelForge.Sdf;
using PixelForge.Shading;

// Prototype: anatomical human + conformal armour. Skin = Hide slot, Hair = Bone slot for now.
public static class Proto
{
    const MaterialSlot Skin = MaterialSlot.Bone;
    const MaterialSlot Hair = MaterialSlot.Stone;

    public sealed record Skel(
        Vector3 Head, Vector3 Neck, Vector3 Chest, Vector3 Waist, Vector3 Pelvis,
        Vector3 RShoulder, Vector3 RElbow, Vector3 RWrist, Vector3 LShoulder, Vector3 LElbow, Vector3 LWrist,
        Vector3 RHip, Vector3 RKnee, Vector3 RAnkle, Vector3 LHip, Vector3 LKnee, Vector3 LAnkle);

    static readonly Vector3 ToCam = Vector3.Normalize(new Vector3(0.45f, 0.25f, 0.9f));
    public static Quaternion Facing(Vector3 y)
    {
        y = Vector3.Normalize(y);
        Vector3 z = Vector3.Normalize(ToCam - (Vector3.Dot(ToCam, y) * y));
        Vector3 x = Vector3.Cross(y, z);
        return Quaternion.CreateFromRotationMatrix(new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, 0, 0, 0, 1));
    }

    public static Skel Pose(Vector3 rHand, Vector3 lHand, Vector3 rFoot, Vector3 lFoot, float twistDeg)
    {
        Quaternion tw = Quaternion.CreateFromAxisAngle(Vector3.UnitY, twistDeg * MathF.PI / 180f);
        Vector3 T(Vector3 v) => Vector3.Transform(v, tw);
        var rs = T(new Vector3(0.20f, 1.56f, 0f)); var ls = T(new Vector3(-0.20f, 1.56f, 0f));
        var (re, rw) = InverseKinematics.SolveTwoBone(rs, rHand, 0.31f, 0.27f, new Vector3(0.6f, -0.3f, -0.6f));
        var (le, lw) = InverseKinematics.SolveTwoBone(ls, lHand, 0.31f, 0.27f, new Vector3(-0.6f, -0.3f, -0.6f));
        var rh = new Vector3(0.10f, 1.0f, 0f); var lh = new Vector3(-0.10f, 1.0f, 0f);
        var (rk, ra) = InverseKinematics.SolveTwoBone(rh, rFoot + new Vector3(0, 0.07f, 0), 0.47f, 0.46f, new Vector3(0.1f, 0, 1));
        var (lk, la) = InverseKinematics.SolveTwoBone(lh, lFoot + new Vector3(0, 0.07f, 0), 0.47f, 0.46f, new Vector3(-0.1f, 0, 1));
        return new Skel(T(new(0, 1.86f, 0.02f)), T(new(0, 1.70f, 0)), T(new(0, 1.42f, 0)), T(new(0, 1.22f, 0)), new(0, 1.04f, 0),
            rs, re, rw, ls, le, lw, rh, rk, ra, lh, lk, la);
    }

    public static void Body(ModelBuilder m, Skel s, float muscle, MaterialSlot bodyMat = Skin)
    {
        var b = new SculptBuilder(m);
        float k = 1f + (muscle * 0.15f);
        // torso
        b.Ellipsoid(s.Chest, new Vector3(0.165f * k, 0.18f, 0.11f), bodyMat)
         .Ellipsoid(s.Chest + new Vector3(0, 0.05f, 0.04f), new Vector3(0.15f * k, 0.09f, 0.08f), bodyMat, null, 0.04f)
         .Ellipsoid(s.Waist, new Vector3(0.125f, 0.12f, 0.09f), bodyMat, null, 0.06f)
         .Ellipsoid(s.Pelvis, new Vector3(0.15f, 0.10f, 0.10f), bodyMat, null, 0.05f)
         .Tube(s.Neck - new Vector3(0, 0.06f, 0), s.Neck + new Vector3(0, 0.08f, 0), 0.052f, 0.045f, bodyMat, 0.04f)
         .Tube(s.Neck + new Vector3(0, -0.04f, -0.02f), s.RShoulder, 0.05f * k, 0.045f, bodyMat, 0.05f)
         .Tube(s.Neck + new Vector3(0, -0.04f, -0.02f), s.LShoulder, 0.05f * k, 0.045f, bodyMat, 0.05f);
        Limb(b, s.RShoulder, s.RElbow, s.RWrist, 0.058f * k, 0.036f, true, bodyMat);
        Limb(b, s.LShoulder, s.LElbow, s.LWrist, 0.058f * k, 0.036f, true, bodyMat);
        Limb(b, s.RHip, s.RKnee, s.RAnkle, 0.088f * k, 0.042f, false, bodyMat);
        Limb(b, s.LHip, s.LKnee, s.LAnkle, 0.088f * k, 0.042f, false, bodyMat);
        b.Sphere(s.RShoulder, 0.068f * k, bodyMat, 0.04f).Sphere(s.LShoulder, 0.068f * k, bodyMat, 0.04f);
        Hand(b, s.RElbow, s.RWrist, bodyMat); Hand(b, s.LElbow, s.LWrist, bodyMat);
        Foot(b, s.RAnkle, bodyMat); Foot(b, s.LAnkle, bodyMat);
    }

    static void Limb(SculptBuilder b, Vector3 a, Vector3 mid, Vector3 end, float r0, float r2, bool arm, MaterialSlot bodyMat)
    {
        float r1 = float.Lerp(r0, r2, 0.55f);
        b.Tube(a, mid, r0, r1, bodyMat, 0.03f).Tube(mid, end, r1 * 1.02f, r2, bodyMat, 0.03f);
        // muscle bellies: biceps / quads front-upper, forearm / calf upper-back
        Vector3 up = Vector3.Lerp(a, mid, 0.45f) + (arm ? new Vector3(0, 0, 0.012f) : new Vector3(0, 0, 0.02f));
        b.Ellipsoid(up, new Vector3(r0 * 0.95f, Vector3.Distance(a, mid) * 0.3f, r0 * 0.95f), bodyMat, Rotations.AimY(mid - a), 0.03f);
        Vector3 lo = Vector3.Lerp(mid, end, 0.3f) + (arm ? Vector3.Zero : new Vector3(0, 0, -0.025f));
        b.Ellipsoid(lo, new Vector3(r1 * 1.05f, Vector3.Distance(mid, end) * 0.25f, r1 * 1.05f), bodyMat, Rotations.AimY(end - mid), 0.03f);
    }

    static void Hand(SculptBuilder b, Vector3 elbow, Vector3 wrist, MaterialSlot bodyMat)
    {
        Vector3 dir = Vector3.Normalize(wrist - elbow);
        b.Ellipsoid(wrist + (dir * 0.05f), new Vector3(0.038f, 0.055f, 0.022f), bodyMat, Rotations.AimY(dir), 0.02f);
    }

    static void Foot(SculptBuilder b, Vector3 ankle, MaterialSlot bodyMat)
    {
        b.Ellipsoid(new Vector3(ankle.X, 0.04f, ankle.Z + 0.06f), new Vector3(0.045f, 0.04f, 0.11f), bodyMat, null, 0.03f);
    }

    public static void Face(SculptBuilder h, Vector3 c)
    {
        // cranium, jaw, cheekbones, brow, nose, ears, eye sockets
        h.Ellipsoid(c, new Vector3(0.095f, 0.115f, 0.11f), Skin)
         .Ellipsoid(c + new Vector3(0, -0.07f, 0.035f), new Vector3(0.07f, 0.06f, 0.075f), Skin, null, 0.04f)
         .Ellipsoid(c + new Vector3(0, -0.105f, 0.07f), new Vector3(0.03f, 0.025f, 0.03f), Skin, null, 0.03f)
         .Ellipsoid(c + new Vector3(0, 0.02f, 0.085f), new Vector3(0.075f, 0.02f, 0.03f), Skin, null, 0.02f)
         .Add(new RoundConeShape(new Vector3(0, 0.0f, 0.105f), new Vector3(0, -0.045f, 0.125f), 0.008f, 0.016f), c, Skin, null, 0.015f)
         .Pair(new EllipsoidShape(new Vector3(0.015f, 0.03f, 0.02f)), c + new Vector3(0.095f, -0.01f, 0f), Skin, null, 0.01f);
        h.Pair(new EllipsoidShape(new Vector3(0.02f, 0.013f, 0.012f)), c + new Vector3(0.037f, -0.004f, 0.102f), MaterialSlot.Abyss)
         .Ellipsoid(c + new Vector3(0, 0.022f, 0.10f), new Vector3(0.06f, 0.008f, 0.012f), Hair);
    }

    public static void Knight(ModelBuilder m, Skel s)
    {
        Body(m, s, 0.6f, MaterialSlot.Gunmetal);
        var b = new SculptBuilder(m);
        // cuirass hugging ribcage, abdomen lames, fauld
        b.Ellipsoid(s.Chest + new Vector3(0, 0.01f, 0.005f), new Vector3(0.20f, 0.20f, 0.135f), MaterialSlot.Armor)
         .Ellipsoid(s.Chest + new Vector3(0, 0.03f, 0.05f), new Vector3(0.17f, 0.15f, 0.11f), MaterialSlot.Armor, null, 0.03f)
         .Tube(s.Chest + new Vector3(0, 0.15f, 0.13f), s.Chest + new Vector3(0, -0.12f, 0.13f), 0.012f, 0.012f, MaterialSlot.Trim)
         .Ellipsoid(s.Waist + new Vector3(0, 0.02f, 0), new Vector3(0.15f, 0.04f, 0.115f), MaterialSlot.Plate)
         .Ellipsoid(s.Waist + new Vector3(0, -0.06f, 0), new Vector3(0.16f, 0.04f, 0.12f), MaterialSlot.Plate)
         .Add(new LatheShape([new(0.22f, 0f), new(0.20f, 0.10f), new(0.17f, 0.24f), new(0.14f, 0.24f), new(0.17f, 0.10f), new(0.19f, 0f)], 0.008f), s.Pelvis + new Vector3(0, -0.20f, 0), MaterialSlot.Cloth)
         .Ellipsoid(s.Pelvis + new Vector3(0, 0.06f, 0), new Vector3(0.175f, 0.035f, 0.125f), MaterialSlot.Trim);
        // gorget + pauldrons (layered caps)
        b.Tube(s.Neck - new Vector3(0, 0.05f, 0), s.Neck + new Vector3(0, 0.02f, 0), 0.08f, 0.06f, MaterialSlot.Plate);
        foreach (var (sh, side) in new[] { (s.RShoulder, 1f), (s.LShoulder, -1f) })
        {
            b.Ellipsoid(sh + new Vector3(0.015f * side, 0.03f, 0), new Vector3(0.10f, 0.075f, 0.10f), MaterialSlot.Plate, Rotations.AboutZ(-20f * side))
             .Ellipsoid(sh + new Vector3(0.04f * side, -0.03f, 0), new Vector3(0.095f, 0.05f, 0.095f), MaterialSlot.Plate, Rotations.AboutZ(-30f * side))
             .Ellipsoid(sh + new Vector3(0.05f * side, -0.07f, 0), new Vector3(0.085f, 0.035f, 0.085f), MaterialSlot.Trim, Rotations.AboutZ(-35f * side));
        }
        Armlimb(b, s.RShoulder, s.RElbow, s.RWrist); Armlimb(b, s.LShoulder, s.LElbow, s.LWrist);
        Leglimb(b, s.RHip, s.RKnee, s.RAnkle); Leglimb(b, s.LHip, s.LKnee, s.LAnkle);
        // sallet helm with visor slit, plume
        b.Ellipsoid(s.Head + new Vector3(0, 0.01f, -0.005f), new Vector3(0.115f, 0.13f, 0.13f), MaterialSlot.Armor)
         .Ellipsoid(s.Head + new Vector3(0, -0.06f, 0.04f), new Vector3(0.10f, 0.08f, 0.10f), MaterialSlot.Plate, null, 0.02f)
         .Tube(s.Head + new Vector3(0, 0.12f, 0.08f), s.Head + new Vector3(0, 0.15f, -0.12f), 0.012f, 0.012f, MaterialSlot.Trim)
         .RoundBox(s.Head + new Vector3(0, 0.005f, 0.115f), new Vector3(0.085f, 0.009f, 0.03f), 0.006f, MaterialSlot.Energy, Rotations.AboutY(0))
         .Add(new RoundConeShape(Vector3.Zero, new Vector3(0, 0.08f, -0.22f), 0.035f, 0.02f), s.Head + new Vector3(0, 0.13f, -0.02f), MaterialSlot.Cloth, null, 0.03f);
        // sword + kite shield
        Vector3 rdir = Vector3.Normalize(s.RWrist - s.RElbow);
        Vector3 grip = s.RWrist + rdir * 0.05f;
        Vector3 bladeDir = Vector3.Normalize(new Vector3(0.15f, 1f, 0.25f));
        b.Tube(grip - bladeDir * 0.08f, grip + bladeDir * 0.06f, 0.018f, 0.018f, MaterialSlot.Gunmetal)
         .Add(new RoundBoxShape(new Vector3(0.10f, 0.014f, 0.022f), 0.008f), grip + bladeDir * 0.07f, MaterialSlot.Trim, Rotations.AimY(bladeDir))
         .Add(new PolygonExtrudeShape([new(-0.03f, 0f), new(0.03f, 0f), new(0.026f, 0.62f), new(0f, 0.70f), new(-0.026f, 0.62f)], 0.008f, 0.004f), grip + bladeDir * 0.08f, MaterialSlot.Plate, Facing(bladeDir))
         .Sphere(grip - bladeDir * 0.10f, 0.025f, MaterialSlot.Trim);
        Vector3 lw = s.LWrist + new Vector3(-0.02f, 0.0f, 0.07f);
        b.Add(new PolygonExtrudeShape([new(-0.17f, 0.18f), new(0.17f, 0.18f), new(0.16f, -0.08f), new(0f, -0.32f), new(-0.16f, -0.08f)], 0.018f, 0.012f), lw, MaterialSlot.Armor, Rotations.AboutY(-25f))
         .Add(new PolygonExtrudeShape([new(-0.13f, 0.14f), new(0.13f, 0.14f), new(0.12f, -0.06f), new(0f, -0.25f), new(-0.12f, -0.06f)], 0.022f, 0.008f), lw + Vector3.Transform(new Vector3(0, 0, 0.01f), Rotations.AboutY(-25f)), MaterialSlot.Plate, Rotations.AboutY(-25f))
         .Crystal(lw + Vector3.Transform(new Vector3(0, 0.02f, 0.035f), Rotations.AboutY(-25f)), new Vector3(0.04f, 0.06f, 0.02f), MaterialSlot.Energy, Rotations.AboutY(-25f));
    }

    static void Armlimb(SculptBuilder b, Vector3 a, Vector3 mid, Vector3 end)
    {
        b.Tube(Vector3.Lerp(a, mid, 0.25f), Vector3.Lerp(a, mid, 0.9f), 0.066f, 0.056f, MaterialSlot.Armor)
         .Sphere(mid, 0.056f, MaterialSlot.Trim)
         .Tube(Vector3.Lerp(mid, end, 0.15f), end, 0.058f, 0.046f, MaterialSlot.Plate)
         .Ellipsoid(end + Vector3.Normalize(end - mid) * 0.05f, new Vector3(0.045f, 0.06f, 0.035f), MaterialSlot.Gunmetal, Rotations.AimY(end - mid));
    }

    static void Leglimb(SculptBuilder b, Vector3 a, Vector3 mid, Vector3 end)
    {
        b.Tube(Vector3.Lerp(a, mid, 0.15f), Vector3.Lerp(a, mid, 0.92f), 0.10f, 0.07f, MaterialSlot.Armor)
         .Ellipsoid(mid + new Vector3(0, 0.01f, 0.04f), new Vector3(0.06f, 0.055f, 0.045f), MaterialSlot.Trim)
         .Tube(Vector3.Lerp(mid, end, 0.08f), end, 0.07f, 0.052f, MaterialSlot.Plate)
         .Add(new RoundBoxShape(new Vector3(0.05f, 0.035f, 0.10f), 0.025f), new Vector3(end.X, 0.04f, end.Z + 0.05f), MaterialSlot.Plate);
    }

    public static void Mage(ModelBuilder m, Skel s)
    {
        Body(m, s, 0f);
        var b = new SculptBuilder(m);
        Face(b, s.Head);
        // hair: swept back
        b.Ellipsoid(s.Head + new Vector3(0, 0.04f, -0.02f), new Vector3(0.105f, 0.10f, 0.115f), Hair)
         .Add(new RoundConeShape(Vector3.Zero, new Vector3(0, -0.22f, -0.06f), 0.09f, 0.05f), s.Head + new Vector3(0, 0.0f, -0.05f), Hair, null, 0.03f);
        b.CarveSphere(s.Head + new Vector3(0, -0.06f, 0.16f), 0.12f, 0.02f);
        // robe: fitted bodice + flared skirt + sleeves + sash + mantle
        b.Ellipsoid(s.Chest, new Vector3(0.175f, 0.19f, 0.12f), MaterialSlot.Cloth)
         .Ellipsoid(s.Waist, new Vector3(0.135f, 0.13f, 0.10f), MaterialSlot.Cloth, null, 0.06f)
         .Add(new LatheShape([new(0.34f, 0.02f), new(0.26f, 0.40f), new(0.17f, 0.85f), new(0.14f, 1.12f), new(0.10f, 1.12f), new(0.13f, 0.85f), new(0.22f, 0.40f), new(0.30f, 0.02f)], 0.01f), new Vector3(0, 0.0f, 0), MaterialSlot.Cloth)
         .Ellipsoid(s.Waist + new Vector3(0, -0.05f, 0), new Vector3(0.15f, 0.03f, 0.115f), MaterialSlot.Trim)
         .TaperedBox(s.Waist + new Vector3(0, -0.40f, 0.14f), new Vector3(0.06f, 0.36f, 0.02f), 0.7f, 0.006f, MaterialSlot.Armor, Rotations.AboutX(-7f))
         .Add(new LatheShape([new(0.30f, -0.02f), new(0.24f, 0.08f), new(0.09f, 0.14f), new(0.06f, 0.14f), new(0.20f, 0.06f), new(0.27f, -0.02f)], 0.01f), s.Neck + new Vector3(0, -0.16f, -0.01f), MaterialSlot.Armor);
        Sleeve(b, s.RShoulder, s.RElbow, s.RWrist); Sleeve(b, s.LShoulder, s.LElbow, s.LWrist);
        // staff
        Vector3 g = s.RWrist + Vector3.Normalize(s.RWrist - s.RElbow) * 0.05f;
        b.Tube(new Vector3(g.X + 0.03f, 0.02f, g.Z), g + new Vector3(-0.02f, 0.62f, 0), 0.016f, 0.014f, MaterialSlot.Wood)
         .Torus(g + new Vector3(-0.02f, 0.70f, 0), 0.06f, 0.012f, MaterialSlot.Trim, Rotations.AboutX(90f))
         .Crystal(g + new Vector3(-0.02f, 0.70f, 0), new Vector3(0.035f, 0.06f, 0.035f), MaterialSlot.Energy);
        b.Sphere(s.LWrist + new Vector3(0, 0.09f, 0.04f), 0.035f, MaterialSlot.Energy);
    }

    public static void Ranger(ModelBuilder m, Skel s)
    {
        Body(m, s, 1f);
        var b = new SculptBuilder(m);
        Face(b, s.Head);
        b.Ellipsoid(s.Head + new Vector3(0, 0.05f, -0.02f), new Vector3(0.1f, 0.085f, 0.11f), Hair)
         .Ellipsoid(s.Head + new Vector3(0, -0.075f, 0.05f), new Vector3(0.075f, 0.055f, 0.06f), Hair, null, 0.01f);
        b.CarveSphere(s.Head + new Vector3(0, -0.02f, 0.17f), 0.085f, 0.01f);
        // leather vest, belt, trousers, boots, bracers, scarf
        b.Ellipsoid(s.Chest + new Vector3(0, 0.0f, 0), new Vector3(0.20f, 0.21f, 0.14f), MaterialSlot.Cloth)
         .Ellipsoid(s.Waist, new Vector3(0.15f, 0.13f, 0.115f), MaterialSlot.Cloth, null, 0.05f)
         .Ellipsoid(s.Pelvis, new Vector3(0.165f, 0.11f, 0.115f), MaterialSlot.Wood, null, 0.03f)
         .Sphere(s.RShoulder, 0.085f, MaterialSlot.Cloth, 0.04f).Sphere(s.LShoulder, 0.085f, MaterialSlot.Cloth, 0.04f)
         .Tube(s.RShoulder, Vector3.Lerp(s.RShoulder, s.RElbow, 0.45f), 0.075f, 0.07f, MaterialSlot.Cloth, 0.03f)
         .Tube(s.LShoulder, Vector3.Lerp(s.LShoulder, s.LElbow, 0.45f), 0.075f, 0.07f, MaterialSlot.Cloth, 0.03f)
         .Ellipsoid(s.Pelvis + new Vector3(0, 0.07f, 0), new Vector3(0.165f, 0.035f, 0.115f), MaterialSlot.Gunmetal)
         .RoundBox(s.Pelvis + new Vector3(0.1f, 0.02f, 0.09f), new Vector3(0.04f, 0.05f, 0.025f), 0.01f, MaterialSlot.Gunmetal)
         .Tube(s.Neck + new Vector3(0, -0.04f, 0), s.Neck + new Vector3(0, -0.02f, 0), 0.085f, 0.075f, MaterialSlot.Armor, 0.02f)
         .Tube(s.Neck + new Vector3(-0.06f, -0.05f, -0.05f), s.Waist + new Vector3(-0.22f, -0.05f, -0.12f), 0.035f, 0.02f, MaterialSlot.Armor, 0.02f);
        foreach (var (h, k, a) in new[] { (s.RHip, s.RKnee, s.RAnkle), (s.LHip, s.LKnee, s.LAnkle) })
        {
            b.Tube(h, k, 0.108f, 0.078f, MaterialSlot.Wood, 0.02f).Ellipsoid(Vector3.Lerp(h, k, 0.45f), new Vector3(0.1f, 0.16f, 0.1f), MaterialSlot.Wood, Rotations.AimY(k - h), 0.02f).Tube(k, Vector3.Lerp(k, a, 0.45f), 0.08f, 0.068f, MaterialSlot.Wood, 0.02f)
             .Tube(Vector3.Lerp(k, a, 0.4f), a, 0.066f, 0.056f, MaterialSlot.Gunmetal)
             .Add(new RoundBoxShape(new Vector3(0.052f, 0.038f, 0.105f), 0.028f), new Vector3(a.X, 0.04f, a.Z + 0.05f), MaterialSlot.Gunmetal);
        }
        foreach (var (e, w) in new[] { (s.RElbow, s.RWrist), (s.LElbow, s.LWrist) })
            b.Tube(Vector3.Lerp(e, w, 0.4f), w, 0.05f, 0.045f, MaterialSlot.Gunmetal);
        // rifle held across body
        Vector3 aim = Vector3.Normalize(new Vector3(-0.9f, 0.2f, 0.35f));
        Vector3 g = s.RWrist + new Vector3(0, -0.01f, 0.03f);
        b.Add(new PolygonExtrudeShape([new(-0.045f, -0.24f), new(0.035f, -0.22f), new(0.04f, -0.04f), new(-0.08f, -0.02f), new(-0.06f, 0.04f), new(0.05f, 0.08f), new(0.06f, 0.36f), new(0.035f, 0.40f), new(0.025f, 0.66f), new(-0.025f, 0.66f), new(-0.035f, 0.16f)], 0.022f, 0.008f),
            g, MaterialSlot.Gunmetal, Facing(aim))
         .Tube(g + aim * 0.10f + new Vector3(0, 0.05f, 0), g + aim * 0.26f + new Vector3(0, 0.05f, 0), 0.02f, 0.02f, MaterialSlot.Gunmetal)
         .Sphere(g + aim * 0.64f, 0.015f, MaterialSlot.Energy);
    }

    static void Sleeve(SculptBuilder b, Vector3 a, Vector3 mid, Vector3 end)
    {
        b.Tube(a, mid, 0.07f, 0.065f, MaterialSlot.Cloth, 0.02f)
         .Tube(mid, Vector3.Lerp(mid, end, 0.85f), 0.065f, 0.085f, MaterialSlot.Cloth, 0.02f)
         .Ellipsoid(a + new Vector3(0, 0.03f, 0), new Vector3(0.085f, 0.06f, 0.085f), MaterialSlot.Cloth, null, 0.02f);
    }

    public static ScenePalette Palette(FactionLook look, Rgb? hairColor = null)
    {
        ScenePalette basePal = UnitPaletteFactory.Create(look);
        var d = new Dictionary<MaterialSlot, SurfaceStyle>();
        foreach (MaterialSlot slot in Enum.GetValues<MaterialSlot>()) if (slot != MaterialSlot.None) d[slot] = basePal[slot];
        d[Skin] = new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#d8a07c"), RampStyle.Material), 0.15f, false);
        d[Hair] = new SurfaceStyle(PaletteRamp.Create(hairColor ?? Rgb.FromHex("#e8e0d0"), RampStyle.Material), 0.3f, false);
        return new ScenePalette(d, basePal.Ink);
    }

    public static PixelCanvas Render(SdfModel model, FactionLook look, int size, Rgb? hairColor = null)
    {
        OrthoCamera cam = CameraFraming.Fit(model, CameraAngle.ThreeQuarter, size, size, new FrameMargins(3, 3, 3, 3));
        return PortraitComposer.Compose(SpriteRenderer.Render(model, cam, Palette(look, hairColor), LightRig.Portrait(look.Energy)), look.Backdrop, look.Energy);
    }
}
