using System.Numerics;
using SharpGLTF.Schema2;

/// <summary>
/// The shared body of a hand-written skeleton (structures, walkers, floaters): named bones from <see cref="BoneSpec"/>s,
/// forward kinematics with proportion edits and standing bends, and one ground rule per body plan. Every bone's bind
/// orientation is the world frame, so a standing bend (<see cref="UnitBuild.Tilt(string, float, float, float)"/>) is a turn
/// in plain world axes about the bone's head. The bind pose is the standing pose itself: these bodies are posed, never
/// animated, so their one clip, <see cref="Idle"/>, adds no bends of its own and every phase is the same still.
/// </summary>
public abstract class ProceduralRig : ISkeleton
{
    /// <summary>The one clip: the body standing as it was built, with the design's standing bends.</summary>
    public const string Idle = "Idle";

    private readonly int[] _parent;
    private readonly Matrix4x4[] _inverseBind;
    private readonly Vector3[] _axis;

    protected ProceduralRig(IReadOnlyList<BoneSpec> spec)
    {
        int n = spec.Count;
        var index = new Dictionary<string, int>();
        for (int i = 0; i < n; i++) index.Add(spec[i].Name, i);
        Index = index;
        _parent = spec.Select(b => b.Parent is null ? -1 : index[b.Parent]).ToArray();
        for (int i = 0; i < n; i++)
        {
            if (_parent[i] >= i) throw new ArgumentException($"Bone {spec[i].Name} is listed before its parent.", nameof(spec));
        }
        Head = spec.Select(b => b.Head).ToArray();
        Tail = new Vector3[n];
        for (int i = 0; i < n; i++)
        {
            int child = Array.FindIndex(_parent, p => p == i);
            Tail[i] = spec[i].Tail ?? (child >= 0 ? Head[child] : Head[i] + new Vector3(0, 0.1f, 0));
            if (Vector3.DistanceSquared(Head[i], Tail[i]) < 1e-10f) throw new ArgumentException($"Bone {spec[i].Name} has no length.", nameof(spec));
        }
        _inverseBind = Head.Select(h => Matrix4x4.CreateTranslation(-h)).ToArray();
        _axis = Enumerable.Range(0, n).Select(i => Vector3.Normalize(Tail[i] - Head[i])).ToArray();
        Frame = Enumerable.Range(0, n).Select(i => FrameOf(Head[i], _axis[i])).ToArray();
    }

    public ModelRoot? Model => null;

    public IReadOnlyDictionary<string, int> Index { get; }

    public Vector3[] Head { get; }

    public Vector3[] Tail { get; }

    /// <summary>Per bone: rows X (side), Y (along the bone), Z (front), origin at the bone head, all in bind space.</summary>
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

    /// <summary>
    /// The standing bend that swings <paramref name="bone"/> up about its head by <paramref name="degrees"/>, round the level
    /// axis across it: a leg raised off the ground, a limb lifted to strike. Pass it to <see cref="UnitBuild.Tilt(string, Quaternion)"/>.
    /// </summary>
    public Quaternion Lift(string bone, float degrees)
    {
        int b = this[bone];
        Vector3 reach = Vector3.Normalize((Tail[b] - Head[b]) with { Y = 0 });
        return Quaternion.CreateFromAxisAngle(Vector3.Normalize(Vector3.Cross(reach, Vector3.UnitY)), degrees * MathF.PI / 180f);
    }

    /// <summary>Skin matrices for the standing pose; the phase is ignored, since the pose never moves.</summary>
    public Matrix4x4[] Pose(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        var (_, skin) = Posed(clip, shapes, tilts);
        Matrix4x4 ground = Ground(skin);
        return [.. skin.Select(s => s * ground)];
    }

    /// <summary>Each bone's posed transform in model space for the standing pose; the phase is ignored, as in <see cref="Pose"/>.</summary>
    public Matrix4x4[] Joints(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        var (world, skin) = Posed(clip, shapes, tilts);
        Matrix4x4 ground = Ground(skin);
        return [.. world.Select(w => w * ground)];
    }

    /// <summary>
    /// The move that sets the posed body on the board, from its skin matrices: walkers plant their lowest toe, structures
    /// stand where they were built, floaters hover where they were built.
    /// </summary>
    protected abstract Matrix4x4 Ground(Matrix4x4[] skin);

    /// <summary>Drops or lifts the whole pose so the lowest of the given bones' tails (toe tips) stands on the ground.</summary>
    protected Matrix4x4 PlantedOn(Matrix4x4[] skin, IEnumerable<int> feet) =>
        Matrix4x4.CreateTranslation(0, -feet.Min(f => Vector3.Transform(Tail[f], skin[f]).Y), 0);

    private (Matrix4x4[] World, Matrix4x4[] Skin) Posed(string clip, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        if (clip != Idle) throw new ArgumentException($"{GetType().Name} stands in one pose, \"{Idle}\", not \"{clip}\".", nameof(clip));
        var world = new Matrix4x4[Count];
        var deform = new Matrix4x4[Count];
        var skin = new Matrix4x4[Count];
        for (int i = 0; i < Count; i++)
        {
            deform[i] = shapes.TryGetValue(i, out BoneShape s) ? Deform(_axis[i], s) : Matrix4x4.Identity;
            Quaternion bend = tilts.TryGetValue(i, out Quaternion t) ? t : Quaternion.Identity;
            int parent = _parent[i];
            Vector3 offset = parent < 0 ? Head[i] : Vector3.TransformNormal(Head[i] - Head[parent], deform[parent]);
            Matrix4x4 local = Matrix4x4.CreateFromQuaternion(bend) * Matrix4x4.CreateTranslation(offset);
            world[i] = parent < 0 ? local : local * world[parent];
            skin[i] = _inverseBind[i] * deform[i] * world[i];
        }
        return (world, skin);
    }

    /// <summary>Scales across the bone by Thick and along it by Length, about the bone head.</summary>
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
