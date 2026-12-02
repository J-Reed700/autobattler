using System.Numerics;
using SharpGLTF.Schema2;

/// <summary>
/// A procedural four-legged skeleton with hound proportions, facing +Z, and hand-tuned procedural clips:
/// "Idle" (a low, snarling stalk), "Run" (a bounding gallop) and "Attack" (crouch, lunge, bite, recover).
/// Bind orientation is the world frame for every bone, so a joint rotation is a bend in plain world axes.
/// </summary>
public sealed class BeastRig : ISkeleton
{
    private readonly int[] _parent;
    private readonly Matrix4x4[] _inverseBind;
    private readonly Vector3[] _axis;

    public BeastRig()
    {
        var spec = new List<(string Name, string? Parent, Vector3 Head, Vector3? Tail)>
        {
            ("root", null, new(0, 0, 0), new(0, 0.1f, 0)),
            ("pelvis", "root", new(0, 0.8f, -0.4f), null),
            ("spine1", "pelvis", new(0, 0.83f, -0.17f), null),
            ("spine2", "spine1", new(0, 0.86f, 0.06f), null),
            ("chest", "spine2", new(0, 0.88f, 0.28f), null),
            ("neck1", "chest", new(0, 0.92f, 0.42f), null),
            ("neck2", "neck1", new(0, 0.96f, 0.52f), null),
            ("head", "neck2", new(0, 0.99f, 0.62f), new(0, 0.93f, 0.92f)),
            ("jaw", "head", new(0, 0.945f, 0.66f), new(0, 0.89f, 0.89f)),
            ("tail1", "pelvis", new(0, 0.84f, -0.52f), null),
            ("tail2", "tail1", new(0, 0.8f, -0.7f), null),
            ("tail3", "tail2", new(0, 0.73f, -0.86f), null),
            ("tail4", "tail3", new(0, 0.64f, -0.99f), new(0, 0.55f, -1.08f)),
        };
        foreach (string side in new[] { "L", "R" })
        {
            float sx = side == "L" ? 1f : -1f;
            Vector3 M(float x, float y, float z) => new(x * sx, y, z);
            spec.Add(($"scap.{side}", "chest", M(0.1f, 0.92f, 0.33f), null));
            spec.Add(($"humerus.{side}", $"scap.{side}", M(0.13f, 0.68f, 0.4f), null));
            spec.Add(($"radius.{side}", $"humerus.{side}", M(0.13f, 0.44f, 0.31f), null));
            spec.Add(($"fpaw.{side}", $"radius.{side}", M(0.13f, 0.1f, 0.33f), M(0.13f, 0.03f, 0.43f)));
            spec.Add(($"femur.{side}", "pelvis", M(0.12f, 0.8f, -0.38f), null));
            spec.Add(($"tibia.{side}", $"femur.{side}", M(0.13f, 0.5f, -0.25f), null));
            spec.Add(($"meta.{side}", $"tibia.{side}", M(0.13f, 0.25f, -0.45f), null));
            spec.Add(($"hpaw.{side}", $"meta.{side}", M(0.13f, 0.06f, -0.41f), M(0.13f, 0.02f, -0.31f)));
        }
        int n = spec.Count;
        var index = new Dictionary<string, int>();
        for (int i = 0; i < n; i++) index[spec[i].Name] = i;
        Index = index;
        _parent = spec.Select(j => j.Parent is null ? -1 : index[j.Parent]).ToArray();
        Head = spec.Select(j => j.Head).ToArray();
        Tail = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            int child = Array.FindIndex(_parent, p => p == i);
            Tail[i] = spec[i].Tail ?? (child >= 0 ? Head[child] : Head[i] + new Vector3(0, 0.1f, 0));
        }
        _inverseBind = Head.Select(h => Matrix4x4.CreateTranslation(-h)).ToArray();
        _axis = Enumerable.Range(0, n).Select(i => Vector3.Normalize(Tail[i] - Head[i])).ToArray();
        Frame = Enumerable.Range(0, n).Select(i => FrameOf(Head[i], _axis[i])).ToArray();
    }

    public ModelRoot? Model => null;

    public IReadOnlyDictionary<string, int> Index { get; }

    public Vector3[] Head { get; }

    public Vector3[] Tail { get; }

    public Matrix4x4[] Frame { get; }

    public int Count => Head.Length;

    public int this[string name] => Index[name];

    public float Length(int bone) => Vector3.Distance(Head[bone], Tail[bone]);

    public Matrix4x4 Place(string bone, float along, Vector3 offset)
    {
        int b = this[bone];
        Matrix4x4 f = Frame[b];
        Vector3 x = new(f.M11, f.M12, f.M13), y = new(f.M21, f.M22, f.M23), z = new(f.M31, f.M32, f.M33);
        f.Translation = Head[b] + (y * (Length(b) * along)) + (x * offset.X) + (y * offset.Y) + (z * offset.Z);
        return f;
    }

    public Matrix4x4[] Pose(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        var (_, skin) = Posed(clip, phase, shapes, tilts);
        Matrix4x4 plant = Plant(skin);
        return [.. skin.Select(s => s * plant)];
    }

    public Matrix4x4[] Joints(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        var (world, skin) = Posed(clip, phase, shapes, tilts);
        Matrix4x4 plant = Plant(skin);
        return [.. world.Select(w => w * plant)];
    }

    /// <summary>Drops or lifts the whole pose so the lowest paw toe tip stands on the ground.</summary>
    private Matrix4x4 Plant(Matrix4x4[] skin) => Matrix4x4.CreateTranslation(0, -Paws.Min(paw => Vector3.Transform(Tail[paw], skin[paw]).Y), 0);

    private (Matrix4x4[] World, Matrix4x4[] Skin) Posed(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        var bend = new Vector3[Count];
        float p = phase - MathF.Floor(phase);
        (Vector3 lift, Vector3 lean) = clip switch
        {
            "Run" => Run(p, bend),
            "Attack" => Attack(p, bend),
            _ => Idle(p, bend),
        };
        var world = new Matrix4x4[Count];
        var deform = new Matrix4x4[Count];
        var skin = new Matrix4x4[Count];
        for (int i = 0; i < Count; i++)
        {
            deform[i] = shapes.TryGetValue(i, out BoneShape s) ? Deform(_axis[i], s) : Matrix4x4.Identity;
            Quaternion q = Quaternion.CreateFromYawPitchRoll(bend[i].Y, bend[i].X, bend[i].Z);
            if (tilts.TryGetValue(i, out Quaternion t)) q = t * q;
            int parent = _parent[i];
            Vector3 offset = parent < 0 ? lift : Vector3.TransformNormal(Head[i] - Head[parent], deform[parent]);
            Matrix4x4 local = Matrix4x4.CreateFromQuaternion(parent < 0 ? Quaternion.CreateFromYawPitchRoll(lean.Y, lean.X, lean.Z) * q : q) * Matrix4x4.CreateTranslation(offset);
            world[i] = parent < 0 ? local : local * world[parent];
            skin[i] = _inverseBind[i] * deform[i] * world[i];
        }
        return (world, skin);
    }

    /// <summary>The paw bones, whose lowest toe tip is planted on the ground in every pose.</summary>
    private int[] Paws => [this["fpaw.L"], this["fpaw.R"], this["hpaw.L"], this["hpaw.R"]];

    private void Legs(Vector3[] bend, float t, string side, bool front, float swing, float fold)
    {
        float s = MathF.Sin(t), back = MathF.Max(0f, -MathF.Cos(t));
        if (front)
        {
            bend[this[$"scap.{side}"]].X = swing * 0.55f * s;
            bend[this[$"humerus.{side}"]].X = swing * 0.6f * s;
            bend[this[$"radius.{side}"]].X = fold * 0.7f * back;
            bend[this[$"fpaw.{side}"]].X = fold * 1.3f * back * back;
        }
        else
        {
            bend[this[$"femur.{side}"]].X = swing * 0.9f * s;
            bend[this[$"tibia.{side}"]].X = fold * 0.6f * back;
            bend[this[$"meta.{side}"]].X = -fold * 0.75f * back;
            bend[this[$"hpaw.{side}"]].X = fold * 0.7f * back;
        }
    }

    private (Vector3, Vector3) Run(float p, Vector3[] bend)
    {
        float a = MathF.Tau * p;
        Legs(bend, a, "L", true, 0.75f, 1f);
        Legs(bend, a + 0.55f, "R", true, 0.75f, 1f);
        Legs(bend, a + MathF.PI, "L", false, 0.75f, 1f);
        Legs(bend, a + MathF.PI + 0.55f, "R", false, 0.75f, 1f);
        bend[this["spine1"]].X = 0.1f * MathF.Sin(a);
        bend[this["chest"]].X = -0.1f * MathF.Sin(a);
        bend[this["neck1"]].X = 0.12f + (0.1f * MathF.Sin(a));
        bend[this["head"]].X = -0.08f - (0.06f * MathF.Sin(a));
        bend[this["jaw"]].X = 0.22f + (0.06f * MathF.Sin(2 * a));
        Wag(bend, a, 0.25f, 0.2f);
        return (Vector3.Zero, new Vector3(0.07f * MathF.Sin(a), 0, 0));
    }

    private (Vector3, Vector3) Idle(float p, Vector3[] bend)
    {
        float a = MathF.Tau * p;
        foreach (string side in new[] { "L", "R" })
        {
            bend[this[$"humerus.{side}"]].X = -0.12f;
            bend[this[$"radius.{side}"]].X = 0.2f;
            bend[this[$"fpaw.{side}"]].X = -0.08f;
            bend[this[$"femur.{side}"]].X = -0.05f;
            bend[this[$"tibia.{side}"]].X = 0.25f;
            bend[this[$"meta.{side}"]].X = -0.32f;
            bend[this[$"hpaw.{side}"]].X = 0.1f;
        }
        bend[this["chest"]].X = 0.1f;
        bend[this["spine2"]].X = 0.02f * MathF.Sin(a);
        bend[this["neck1"]].X = 0.32f + (0.03f * MathF.Sin(a));
        bend[this["neck2"]].X = -0.05f;
        bend[this["head"]].X = -0.22f;
        bend[this["head"]].Y = 0.1f * MathF.Sin(a);
        bend[this["jaw"]].X = 0.28f + (0.05f * MathF.Sin(6 * a));
        Wag(bend, a, 0.45f, 0.18f);
        return (Vector3.Zero, new Vector3(0.05f, 0, 0));
    }

    private (Vector3, Vector3) Attack(float p, Vector3[] bend)
    {
        float crouch = Smooth(p / 0.35f) * (1 - Smooth((p - 0.35f) / 0.12f));
        float lunge = Smooth((p - 0.35f) / 0.15f) * (1 - Smooth((p - 0.6f) / 0.4f));
        float bite = Smooth((p - 0.38f) / 0.08f) * (1 - Smooth((p - 0.5f) / 0.08f));
        foreach (string side in new[] { "L", "R" })
        {
            bend[this[$"humerus.{side}"]].X = (0.3f * crouch) - (1.0f * lunge);
            bend[this[$"radius.{side}"]].X = (0.45f * crouch) - (0.25f * lunge);
            bend[this[$"fpaw.{side}"]].X = (-0.2f * crouch) - (0.4f * lunge);
            bend[this[$"femur.{side}"]].X = (-0.25f * crouch) + (0.7f * lunge);
            bend[this[$"tibia.{side}"]].X = (0.5f * crouch) - (0.25f * lunge);
            bend[this[$"meta.{side}"]].X = (-0.6f * crouch) + (0.35f * lunge);
        }
        bend[this["chest"]].X = (0.12f * crouch) - (0.1f * lunge);
        bend[this["neck1"]].X = 0.25f + (0.25f * crouch) - (0.45f * lunge);
        bend[this["head"]].X = -0.15f - (0.15f * crouch) - (0.2f * lunge);
        bend[this["jaw"]].X = 0.2f + (0.75f * bite) - (0.15f * crouch);
        Wag(bend, MathF.Tau * p, 0.35f - (0.25f * lunge), 0.1f);
        var lift = new Vector3(0, (-0.08f * crouch) + (0.07f * lunge), (-0.1f * crouch) + (0.38f * lunge));
        var lean = new Vector3((0.12f * crouch) - (0.16f * lunge), 0, 0);
        return (lift, lean);
    }

    private void Wag(Vector3[] bend, float a, float raise, float sway)
    {
        bend[this["tail1"]].X = raise;
        for (int k = 1; k <= 4; k++)
        {
            bend[this[$"tail{k}"]].Y = sway * MathF.Sin(a - (k * 0.7f));
            if (k > 1) bend[this[$"tail{k}"]].X += 0.12f;
        }
    }

    private static float Smooth(float x)
    {
        x = Math.Clamp(x, 0f, 1f);
        return x * x * (3 - (2 * x));
    }

    private static Matrix4x4 Deform(Vector3 a, BoneShape s)
    {
        float t = s.Thick, d = s.Length - s.Thick;
        return new Matrix4x4(
            t + (d * a.X * a.X), d * a.X * a.Y, d * a.X * a.Z, 0,
            d * a.Y * a.X, t + (d * a.Y * a.Y), d * a.Y * a.Z, 0,
            d * a.Z * a.X, d * a.Z * a.Y, t + (d * a.Z * a.Z), 0,
            0, 0, 0, 1);
    }

    private static Matrix4x4 FrameOf(Vector3 origin, Vector3 y)
    {
        Vector3 front = MathF.Abs(Vector3.Dot(y, Vector3.UnitZ)) > 0.8f ? Vector3.UnitY : Vector3.UnitZ;
        Vector3 z = Vector3.Normalize(front - (Vector3.Dot(front, y) * y));
        Vector3 x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, origin.X, origin.Y, origin.Z, 1);
    }
}
