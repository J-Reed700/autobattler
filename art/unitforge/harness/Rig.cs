using System.Numerics;
using PixelForge.Imaging;
using SharpGLTF.Schema2;

/// <summary>A proportion edit for one bone: thickness across it and length along it, as factors of the original.</summary>
public readonly record struct BoneShape(float Thick, float Length);

/// <summary>A posable skeleton: bind-space bones with authoring frames, and skin matrices for any clip phase.</summary>
public interface ISkeleton
{
    ModelRoot? Model { get; }

    IReadOnlyDictionary<string, int> Index { get; }

    Vector3[] Head { get; }

    Vector3[] Tail { get; }

    Matrix4x4[] Frame { get; }

    int Count { get; }

    int this[string name] { get; }

    float Length(int bone);

    Matrix4x4 Place(string bone, float along, Vector3 offset);

    Matrix4x4[] Pose(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts);

    /// <summary>
    /// Each bone's posed transform in model space for a clip phase (rotation and position, without proportion edits), for
    /// turning a bone toward a target with a standing bend.
    /// </summary>
    Matrix4x4[] Joints(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts);
}

/// <summary>
/// A skinned glTF skeleton driven by our own skinning, so proportions can be edited per bone without shearing children,
/// and so authored parts (rigid or soft) ride the same bones as the body. Bind space is the model's rest pose.
/// </summary>
public sealed class Rig : ISkeleton
{
    private readonly Node[] _joints;
    private readonly Dictionary<Node, int> _jointOf;
    private readonly Matrix4x4[] _inverseBind;
    private readonly Vector3[] _axisLocal;
    private IReadOnlyDictionary<int, Quaternion> _tilts = new Dictionary<int, Quaternion>();

    public Rig(string path)
    {
        Model = ModelRoot.Load(path);
        Skin skin = Model.LogicalSkins[0];
        _joints = new Node[skin.JointsCount];
        _inverseBind = new Matrix4x4[skin.JointsCount];
        _jointOf = [];
        var index = new Dictionary<string, int>();
        for (int i = 0; i < skin.JointsCount; i++)
        {
            var (joint, ibm) = skin.GetJoint(i);
            _joints[i] = joint;
            _inverseBind[i] = ibm;
            _jointOf[joint] = i;
            index[Short(joint.Name)] = i;
        }
        Index = index;
        Head = new Vector3[_joints.Length];
        Tail = new Vector3[_joints.Length];
        Frame = new Matrix4x4[_joints.Length];
        _axisLocal = new Vector3[_joints.Length];
        for (int i = 0; i < _joints.Length; i++)
        {
            Matrix4x4.Invert(_inverseBind[i], out Matrix4x4 bind);
            Head[i] = bind.Translation;
        }
        for (int i = 0; i < _joints.Length; i++)
        {
            Tail[i] = TailOf(i);
            Vector3 along = Tail[i] - Head[i];
            _axisLocal[i] = Vector3.Normalize(Vector3.TransformNormal(along, _inverseBind[i]));
            Frame[i] = AuthoringFrame(Head[i], Vector3.Normalize(along));
        }
    }

    public ModelRoot Model { get; }

    ModelRoot? ISkeleton.Model => Model;

    public IReadOnlyDictionary<string, int> Index { get; }

    public Vector3[] Head { get; }

    public Vector3[] Tail { get; }

    /// <summary>Per bone: rows X (side), Y (along the bone), Z (front), origin at the bone head, all in bind space.</summary>
    public Matrix4x4[] Frame { get; }

    public int Count => _joints.Length;

    public int this[string name] => Index[Short(name)];

    public float Length(int bone) => Vector3.Distance(Head[bone], Tail[bone]);

    public int? Parent(int bone) => _joints[bone].VisualParent is { } p && _jointOf.TryGetValue(p, out int i) ? i : null;

    /// <summary>A bind-space placement on a bone: <paramref name="along"/> is a fraction of the bone's length, offsets are metres in its frame.</summary>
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
        var (anim, time) = Moment(clip, phase);
        return Pose(anim, time, shapes, tilts);
    }

    public Matrix4x4[] Joints(string clip, float phase, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion> tilts)
    {
        var (anim, time) = Moment(clip, phase);
        Dictionary<Node, Matrix4x4> world = Walked(anim, time, Deforms(shapes), tilts);
        return [.. _joints.Select(j => world[j])];
    }

    /// <summary>Skin matrices for a clip time with proportion edits: vertex(bind) × M[k] gives its posed model-space position.</summary>
    public Matrix4x4[] Pose(Animation? clip, float time, IReadOnlyDictionary<int, BoneShape> shapes, IReadOnlyDictionary<int, Quaternion>? tilts = null)
    {
        Matrix4x4[] deform = Deforms(shapes);
        Dictionary<Node, Matrix4x4> world = Walked(clip, time, deform, tilts);
        var skin = new Matrix4x4[_joints.Length];
        for (int i = 0; i < _joints.Length; i++) skin[i] = _inverseBind[i] * deform[i] * world[_joints[i]];
        return skin;
    }

    /// <summary>The clip a name picks ("-" is the rest pose) and the time a phase in [0, 1) falls at.</summary>
    private (Animation? Clip, float Time) Moment(string clip, float phase)
    {
        Animation? anim = clip == "-" ? null : Model.LogicalAnimations.First(a => a.Name == clip);
        return (anim, anim is null ? 0f : anim.Duration * (phase - MathF.Floor(phase)));
    }

    private Matrix4x4[] Deforms(IReadOnlyDictionary<int, BoneShape> shapes)
    {
        var deform = new Matrix4x4[_joints.Length];
        for (int i = 0; i < _joints.Length; i++) deform[i] = shapes.TryGetValue(i, out BoneShape s) ? Deform(_axisLocal[i], s) : Matrix4x4.Identity;
        return deform;
    }

    private Dictionary<Node, Matrix4x4> Walked(Animation? clip, float time, Matrix4x4[] deform, IReadOnlyDictionary<int, Quaternion>? tilts)
    {
        _tilts = tilts ?? new Dictionary<int, Quaternion>();
        var world = new Dictionary<Node, Matrix4x4>();
        foreach (Node root in Model.DefaultScene.VisualChildren) Walk(root, Matrix4x4.Identity, Matrix4x4.Identity, clip, time, deform, world);
        return world;
    }

    private void Walk(Node node, Matrix4x4 parentWorld, Matrix4x4 parentDeform, Animation? clip, float time, Matrix4x4[] deform, Dictionary<Node, Matrix4x4> world)
    {
        Matrix4x4 local = clip is null ? node.LocalMatrix : node.GetLocalTransform(clip, time).Matrix;
        if (_jointOf.TryGetValue(node, out int tj) && _tilts.TryGetValue(tj, out Quaternion tilt)) local = Matrix4x4.CreateFromQuaternion(tilt) * local;
        local.Translation = Vector3.TransformNormal(local.Translation, parentDeform);
        Matrix4x4 w = local * parentWorld;
        world[node] = w;
        Matrix4x4 mine = _jointOf.TryGetValue(node, out int j) ? deform[j] : Matrix4x4.Identity;
        foreach (Node child in node.VisualChildren) Walk(child, w, mine, clip, time, deform, world);
    }

    /// <summary>Scales across the bone by Thick and along it by Length, about the bone head, in bone-local space.</summary>
    private static Matrix4x4 Deform(Vector3 a, BoneShape s)
    {
        float t = s.Thick, d = s.Length - s.Thick;
        return new Matrix4x4(
            t + (d * a.X * a.X), d * a.X * a.Y, d * a.X * a.Z, 0,
            d * a.Y * a.X, t + (d * a.Y * a.Y), d * a.Y * a.Z, 0,
            d * a.Z * a.X, d * a.Z * a.Y, t + (d * a.Z * a.Z), 0,
            0, 0, 0, 1);
    }

    private Vector3 TailOf(int i)
    {
        int[] kids = _joints[i].VisualChildren.Where(_jointOf.ContainsKey).Select(n => _jointOf[n]).ToArray();
        string[] prefer = ["spine", "neck", "head", "upper_arm", "forearm", "hand", "f_middle", "shin", "foot", "toe"];
        int? pick = kids.Length == 1 ? kids[0] : kids.Cast<int?>().FirstOrDefault(k => prefer.Any(p => Short(_joints[k!.Value].Name).StartsWith(p)));
        if (pick is int child) return Head[child];
        int? parent = Parent(i);
        Vector3 dir = parent is int p ? Vector3.Normalize(Head[i] - Head[p]) : Vector3.UnitY;
        float len = parent is int q ? Vector3.Distance(Head[i], Head[q]) * 0.7f : 0.1f;
        if (Short(_joints[i].Name) == "head") { dir = Vector3.UnitY; len = 0.24f; }
        return Head[i] + (dir * len);
    }

    private static Matrix4x4 AuthoringFrame(Vector3 origin, Vector3 y)
    {
        Vector3 front = MathF.Abs(Vector3.Dot(y, Vector3.UnitZ)) > 0.8f ? Vector3.UnitY : Vector3.UnitZ;
        Vector3 z = Vector3.Normalize(front - (Vector3.Dot(front, y) * y));
        Vector3 x = Vector3.Cross(y, z);
        return new Matrix4x4(x.X, x.Y, x.Z, 0, y.X, y.Y, y.Z, 0, z.X, z.Y, z.Z, 0, origin.X, origin.Y, origin.Z, 1);
    }

    public static string Short(string name) => name.StartsWith("DEF-") ? name[4..] : name;
}

/// <summary>Geometry bound to the rig: bind-space vertices with up to four bone weights, and keyed triangles.</summary>
public sealed class SkinnedMesh
{
    public readonly List<Vector3> P = [];
    public readonly List<Vector3> N = [];
    public readonly List<(int A, int B, int C, int D)> J = [];
    public readonly List<Vector4> W = [];
    public readonly List<(int A, int B, int C, Rgba32 Key, int GroupId)> Tris = [];

    public int Add(Vector3 p, Vector3 n, (int, int, int, int) joints, Vector4 weights)
    {
        P.Add(p); N.Add(n); J.Add(joints); W.Add(weights);
        return P.Count - 1;
    }

    /// <summary>Posed model-space triangles for one set of skin matrices, scaled about the origin.</summary>
    public IEnumerable<MeshTri> Posed(Matrix4x4[] skin, float scale)
    {
        var pos = new Vector3[P.Count];
        var nrm = new Vector3[P.Count];
        for (int i = 0; i < P.Count; i++)
        {
            Vector3 p = Vector3.Zero, n = Vector3.Zero;
            var (a, b, c, d) = J[i];
            Vector4 w = W[i];
            Accumulate(ref p, ref n, i, skin[a], w.X);
            if (w.Y > 0) Accumulate(ref p, ref n, i, skin[b], w.Y);
            if (w.Z > 0) Accumulate(ref p, ref n, i, skin[c], w.Z);
            if (w.W > 0) Accumulate(ref p, ref n, i, skin[d], w.W);
            pos[i] = p * scale;
            nrm[i] = n.LengthSquared() > 1e-12f ? Vector3.Normalize(n) : Vector3.UnitY;
        }
        foreach (var t in Tris) yield return new MeshTri(pos[t.A], pos[t.B], pos[t.C], nrm[t.A], nrm[t.B], nrm[t.C], t.Key, t.GroupId);
    }

    private void Accumulate(ref Vector3 p, ref Vector3 n, int i, Matrix4x4 m, float w)
    {
        p += Vector3.Transform(P[i], m) * w;
        n += Vector3.TransformNormal(N[i], m) * w;
    }
}
