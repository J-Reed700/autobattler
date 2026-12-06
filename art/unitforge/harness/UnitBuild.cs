using System.Numerics;
using AstralBreach.Art.Units.Profile;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Sdf;
using PixelForge.Shading;
using SharpGLTF.Schema2;

/// <summary>
/// A unit assembled the way its design brief reads: an animated skeleton, optional body, proportion edits, and authored
/// parts bound to bones (rigid) or to several bones by proximity (soft). Everything shares one skin so it animates together.
/// </summary>
public sealed class UnitBuild
{
    private readonly Dictionary<int, BoneShape> _bones = [];
    private readonly Dictionary<int, Quaternion> _tilts = [];
    private readonly Dictionary<MaterialSlot, SurfaceStyle> _styles;
    private readonly List<Mark> _marks = [];
    private readonly List<Range> _body = [];
    private int _currentGroupId = 1;
    private int _nextGroupId = 1;

    public UnitBuild(ISkeleton rig, UnitFaction faction)
    {
        Rig = rig;
        Faction = FactionLook.For(faction);
        Energy = Faction.Energy;
        Backdrop = Faction.Backdrop;
        _styles = FactionStyles(Faction);
    }

    public ISkeleton Rig { get; }

    public FactionLook Faction { get; }

    public SkinnedMesh Mesh { get; } = new();

    public float Scale { get; private set; } = 1f;

    /// <summary>The native token width and height in pixels (256 by default, 512 for Colossal bosses).</summary>
    public int TokenSize { get; private set; } = TokenFraming.Size;

    public Rgb Energy { get; private set; }

    public Rgb Backdrop { get; private set; }

    public static Rgba32 Key(MaterialSlot slot) => new(3, (byte)slot, 250, 255);

    /// <summary>The model's own skinned meshes, each material painted with the slot it is mapped to (unmapped ones are left out).</summary>
    public UnitBuild Body(params (string Material, MaterialSlot Slot)[] map) => Body([], map);

    /// <summary>As <see cref="Body(ValueTuple{string, MaterialSlot}[])"/>, leaving out triangles owned wholly by the hidden bones.</summary>
    public UnitBuild Body(string[] hide, params (string Material, MaterialSlot Slot)[] map)
    {
        var hidden = hide.Select(h => Rig[h]).ToHashSet();
        foreach (Node node in Rig.Model!.LogicalNodes.Where(n => n.Mesh is not null && n.Skin is not null))
        {
            foreach (MeshPrimitive prim in node.Mesh.Primitives)
            {
                string name = prim.Material?.Name ?? "";
                if (!map.Any(m => name.Contains(m.Material))) continue;
                Rgba32 key = Key(map.First(m => name.Contains(m.Material)).Slot);
                var pos = prim.GetVertexAccessor("POSITION").AsVector3Array();
                var nrm = prim.GetVertexAccessor("NORMAL").AsVector3Array();
                var jnt = prim.GetVertexAccessor("JOINTS_0").AsVector4Array();
                var wgt = prim.GetVertexAccessor("WEIGHTS_0").AsVector4Array();
                int first = Mesh.P.Count;
                for (int i = 0; i < pos.Count; i++)
                {
                    Vector4 w = wgt[i] / MathF.Max(1e-6f, wgt[i].X + wgt[i].Y + wgt[i].Z + wgt[i].W);
                    Mesh.Add(pos[i], nrm[i], ((int)jnt[i].X, (int)jnt[i].Y, (int)jnt[i].Z, (int)jnt[i].W), w);
                }
                int start = Mesh.Tris.Count;
                foreach (var (a, b, c) in prim.GetTriangleIndices())
                {
                    if (Owned(hidden, first + a) && Owned(hidden, first + b) && Owned(hidden, first + c)) continue;
                    Mesh.Tris.Add((first + a, first + b, first + c, key, 1));
                }
                _body.Add(start..Mesh.Tris.Count);
            }
        }
        return this;
    }

    /// <summary>
    /// Repaints the body's own triangles that belong wholly to <paramref name="bones"/> with <paramref name="slot"/>: bare
    /// hands out of a sleeve, boots, gloves. Parts riding those bones keep their own materials.
    /// </summary>
    public UnitBuild Paint(MaterialSlot slot, params string[] bones)
    {
        var owners = bones.Select(b => Rig[b]).ToHashSet();
        Rgba32 key = Key(slot);
        foreach (Range r in _body)
        {
            for (int t = r.Start.Value; t < r.End.Value; t++)
            {
                var (a, b, c, _, g) = Mesh.Tris[t];
                int owned = (Owned(owners, a) ? 1 : 0) + (Owned(owners, b) ? 1 : 0) + (Owned(owners, c) ? 1 : 0);
                if (owned >= 2) Mesh.Tris[t] = (a, b, c, key, g);
            }
        }
        return this;
    }

    internal bool ChestSquared { get; set; }

    internal bool HeadSquared { get; set; }

    /// <summary>Whether vertex <paramref name="v"/> of the body belongs mostly to one of <paramref name="bones"/>.</summary>
    private bool Owned(HashSet<int> bones, int v) => bones.Contains(Mesh.J[v].A) && Mesh.W[v].X > 0.5f;

    public UnitBuild Bone(string name, float thick, float length = 1f)
    {
        _bones[Rig[name]] = new BoneShape(thick, length);
        return this;
    }

    public UnitBuild Bones(float thick, float length, params string[] names)
    {
        foreach (string n in names) Bone(n, thick, length);
        return this;
    }

    /// <summary>A standing bend layered on every clip, in the bone's own axes (degrees): hunches, jutting heads.</summary>
    public UnitBuild Tilt(string bone, float x, float y = 0f, float z = 0f)
    {
        const float d = MathF.PI / 180f;
        _tilts[Rig[bone]] = Quaternion.CreateFromYawPitchRoll(y * d, x * d, z * d);
        return this;
    }

    /// <summary>Sets <paramref name="bone"/>'s standing bend directly, as a rotation in its own axes.</summary>
    public UnitBuild Tilt(string bone, Quaternion bend)
    {
        _tilts[Rig[bone]] = bend;
        return this;
    }

    /// <summary>The standing bend set on <paramref name="bone"/>, or none.</summary>
    public Quaternion TiltOf(string bone) => _tilts.TryGetValue(Rig[bone], out Quaternion q) ? q : Quaternion.Identity;

    public UnitBuild Scaled(float scale)
    {
        Scale = scale;
        return this;
    }

    /// <summary>Marks this unit as a Colossal boss rendered natively at <see cref="TokenFraming.ColossalSize"/> (512×512).</summary>
    public UnitBuild Colossal()
    {
        TokenSize = TokenFraming.ColossalSize;
        return this;
    }

    /// <summary>The tier the unit is drawn at. Its faces are drawn as its standard's are: the same pixels on a bigger head.</summary>
    public Tier Rank { get; private set; }

    public UnitBuild Ranked(Tier rank)
    {
        Rank = rank;
        return this;
    }

    /// <summary>Degrees the token turns toward the viewer on top of the requested view, when a design reads better that way.</summary>
    public float Facing { get; private set; }

    public UnitBuild Faced(float degrees)
    {
        Facing = degrees;
        return this;
    }

    /// <summary>The clip and phase the token stands in; held props are aimed in this pose.</summary>
    public (string Clip, float Phase)? Stance { get; private set; }

    public UnitBuild Standing(string clip, float phase)
    {
        Stance = (clip, phase);
        return this;
    }

    /// <summary>How far the whole unit stands raised off its clip's ground, in design metres (see <see cref="Lifted"/>).</summary>
    public float Lift { get; private set; }

    /// <summary>Raises the whole unit <paramref name="metres"/>: legs straightened under a crouching clip still reach the floor.</summary>
    public UnitBuild Lifted(float metres)
    {
        Lift = metres;
        return this;
    }

    /// <summary>Attaches reusable parts, in order, each assigned a distinct <c>GroupId</c> for crisp overlap seams.</summary>
    public UnitBuild With(params IPart[] parts)
    {
        int prev = _currentGroupId;
        try
        {
            foreach (IPart p in parts)
            {
                _currentGroupId = ++_nextGroupId;
                p.Attach(this);
            }
        }
        finally
        {
            _currentGroupId = prev;
        }
        return this;
    }

    public UnitBuild Style(MaterialSlot slot, SurfaceStyle style)
    {
        _styles[slot] = style;
        return this;
    }

    public UnitBuild Glow(Rgb energy)
    {
        Energy = energy;
        _styles[MaterialSlot.Energy] = SurfaceStyle.Glow(energy);
        return this;
    }

    public UnitBuild Backdropped(Rgb backdrop)
    {
        Backdrop = backdrop;
        return this;
    }

    /// <summary>A shape placed in bind space and carried rigidly by one bone.</summary>
    public UnitBuild Rigid(string bone, IEnumerable<Shape> shapes, Matrix4x4 place)
    {
        foreach (Shape s in shapes) Rigid(bone, s, place);
        return this;
    }

    public UnitBuild Pair(string leftBone, IEnumerable<Shape> shapes, Matrix4x4 place)
    {
        foreach (Shape s in shapes) Pair(leftBone, s, place);
        return this;
    }

    public UnitBuild Rigid(string bone, Shape shape, Matrix4x4 place)
    {
        int b = Rig[bone];
        AddShape(shape.Moved(place), _ => ((b, 0, 0, 0), new Vector4(1, 0, 0, 0)));
        return this;
    }

    /// <summary>A left-side shape and its mirror image on the matching right-side bone.</summary>
    public UnitBuild Pair(string leftBone, Shape shape, Matrix4x4 place)
    {
        Rigid(leftBone, shape, place);
        return Rigid(leftBone.Replace(".L", ".R"), shape, place * Matrix4x4.CreateScale(-1, 1, 1));
    }

    /// <summary>A shape weighted to the nearest of the given bones, so it bends with them (robes, capes, creature hide).</summary>
    public UnitBuild Soft(Shape shape, Matrix4x4 place, params string[] bones)
    {
        int[] ids = bones.Select(n => Rig[n]).ToArray();
        AddShape(shape.Moved(place), p => Weights(p, ids));
        return this;
    }

    public UnitBuild SoftPair(Shape shape, Matrix4x4 place, params string[] leftBones)
    {
        Soft(shape, place, leftBones);
        return Soft(shape, place * Matrix4x4.CreateScale(-1, 1, 1), leftBones.Select(b => b.Replace(".L", ".R")).ToArray());
    }

    /// <summary>A hand-drawn feature (an eye, a whole face) pinned to a bone at a bind-space point facing <paramref name="normal"/>.</summary>
    public UnitBuild Face(string bone, Vector3 at, Vector3 normal, Feature draw)
    {
        _marks.Add(new Mark(Rig[bone], at, Vector3.Normalize(normal), draw));
        return this;
    }

    /// <summary>The hand-drawn features posed exactly as <see cref="Pose"/> poses the mesh.</summary>
    public List<PlacedMark> Marks(string clip, float phase)
    {
        Matrix4x4[] skin = Skin(clip, phase);
        Matrix4x4 turn = Turn(clip);
        return _marks.Select(m =>
        {
            Matrix4x4 bone = skin[m.Bone] * turn;
            return new PlacedMark(Vector3.Transform(m.At, bone) * Scale, Vector3.Normalize(Vector3.TransformNormal(m.Normal, bone)), Scale, Scale / Rank.Size(), m.Draw);
        }).ToList();
    }

    /// <summary>Skin matrices (before the overall scale) for a clip phase, for aligning props against a reference pose.</summary>
    public Matrix4x4[] Skin(string clip, float phase) => Raised(Rig.Pose(clip, phase, _bones, _tilts));

    /// <summary>Each bone's posed transform for a clip phase, before the presentation turn (see <see cref="ISkeleton.Joints"/>).</summary>
    public Matrix4x4[] Joints(string clip, float phase) => Raised(Rig.Joints(clip, phase, _bones, _tilts));

    /// <summary>Bone transforms moved up by <see cref="Lift"/>.</summary>
    private Matrix4x4[] Raised(Matrix4x4[] transforms)
    {
        Matrix4x4 up = Matrix4x4.CreateTranslation(0f, Lift, 0f);
        for (int i = 0; i < transforms.Length; i++) transforms[i] *= up;
        return transforms;
    }

    public List<MeshTri> Pose(string clip, float phase)
    {
        Matrix4x4[] skin = Skin(clip, phase);
        Matrix4x4 turn = Turn(clip);
        for (int i = 0; i < skin.Length; i++) skin[i] *= turn;
        return Mesh.Posed(skin, Scale).ToList();
    }

    /// <summary>The presentation turn about Y that squares most of the clip's chest twist to the viewer.</summary>
    public Matrix4x4 Turn(string clip) => Matrix4x4.CreateRotationY(-ChestYaw(clip) * 0.85f);

    private readonly Dictionary<string, float> _chestYaw = [];

    /// <summary>
    /// How far a clip's opening pose turns the chest from the model's front; poses are turned back by most of it. A deep
    /// forward crouch tips the chest's front past vertical, so where that disagrees with the shoulder line by more than a
    /// right angle the yaw is taken square to the shoulders instead.
    /// </summary>
    private float ChestYaw(string clip)
    {
        if (_chestYaw.TryGetValue(clip, out float yaw)) return yaw;
        Matrix4x4[] skin = Skin(clip, 0f);
        int chest = Rig.Index.TryGetValue("spine.003", out int c) ? c : 0;
        Vector3 front = Vector3.TransformNormal(Vector3.UnitZ, skin[chest]);
        if (Rig.Index.TryGetValue("upper_arm.L", out int l) && Rig.Index.TryGetValue("upper_arm.R", out int r))
        {
            Vector3 line = Vector3.Transform(Rig.Head[l], skin[l]) - Vector3.Transform(Rig.Head[r], skin[r]);
            if ((front.X * -line.Z) + (front.Z * line.X) < 0f) front = new Vector3(-line.Z, 0f, line.X);
        }
        return _chestYaw[clip] = MathF.Atan2(front.X, front.Z);
    }

    public MeshProto.Look Look()
    {
        var map = Enum.GetValues<MaterialSlot>().ToDictionary(Key, s => s);
        return new MeshProto.Look(map, new ScenePalette(_styles, Rgb.FromHex("#0c0a14").Lerp(Backdrop, 0.3f)), Backdrop, Energy);
    }

    private void AddShape(Shape shape, Func<Vector3, ((int, int, int, int), Vector4)> bind)
    {
        Rgba32 key = Key(shape.Slot);
        for (int i = 0; i < shape.P.Count; i += 3)
        {
            int a = Vertex(i), b = Vertex(i + 1), c = Vertex(i + 2);
            Mesh.Tris.Add((a, b, c, key, _currentGroupId));
        }

        int Vertex(int k)
        {
            var (j, w) = bind(shape.P[k]);
            return Mesh.Add(shape.P[k], shape.N[k], j, w);
        }
    }

    private ((int, int, int, int), Vector4) Weights(Vector3 p, int[] bones)
    {
        var ranked = bones.Select(b => (b, w: 1f / MathF.Pow(MathF.Max(0.012f, SegmentDistance(p, Rig.Head[b], Rig.Tail[b])), 4)))
            .OrderByDescending(x => x.w).Take(3).ToArray();
        float sum = ranked.Sum(x => x.w);
        int J(int k) => k < ranked.Length ? ranked[k].b : ranked[0].b;
        float Wt(int k) => k < ranked.Length ? ranked[k].w / sum : 0f;
        return ((J(0), J(1), J(2), J(0)), new Vector4(Wt(0), Wt(1), Wt(2), 0));
    }

    private static float SegmentDistance(Vector3 p, Vector3 a, Vector3 b)
    {
        Vector3 ab = b - a;
        float t = Math.Clamp(Vector3.Dot(p - a, ab) / MathF.Max(1e-8f, ab.LengthSquared()), 0f, 1f);
        return Vector3.Distance(p, a + (ab * t));
    }

    private static Dictionary<MaterialSlot, SurfaceStyle> FactionStyles(FactionLook look) => new()
    {
        [MaterialSlot.Armor] = SurfaceStyle.Satin(look.Body.Armor),
        [MaterialSlot.Plate] = SurfaceStyle.Metal(look.Body.Plate),
        [MaterialSlot.Trim] = SurfaceStyle.Metal(look.Body.Trim),
        [MaterialSlot.Cloth] = SurfaceStyle.Matte(look.Body.Cloth),
        [MaterialSlot.Gunmetal] = SurfaceStyle.Metal(look.Body.Gunmetal),
        [MaterialSlot.Bone] = SurfaceStyle.Matte(look.Body.Organic),
        [MaterialSlot.Hide] = SurfaceStyle.Satin(look.Body.Cloth.Lerp(look.Body.Armor, 0.4f)),
        [MaterialSlot.Energy] = SurfaceStyle.Glow(look.Energy),
        [MaterialSlot.Crystal] = new SurfaceStyle(PaletteRamp.Create(look.Energy.Lerp(look.Body.Plate, 0.25f), RampStyle.Emissive), 1f, 24f, false),
        [MaterialSlot.Plinth] = SurfaceStyle.Matte(look.Backdrop.Lerp(look.Body.Gunmetal, 0.55f)),
        [MaterialSlot.PlinthTrim] = SurfaceStyle.Metal(look.Body.Trim.Lerp(look.Body.Gunmetal, 0.45f)),
        [MaterialSlot.Lava] = SurfaceStyle.Glow(Rgb.FromHex("#ff7a1a")),
        [MaterialSlot.Gold] = SurfaceStyle.Metal(Rgb.FromHex("#e0b040")),
        [MaterialSlot.Stone] = SurfaceStyle.Matte(look.Backdrop.Lerp(look.Body.Plate, 0.5f)),
        [MaterialSlot.Wood] = SurfaceStyle.Matte(Rgb.FromHex("#7a4c2e")),
        [MaterialSlot.Skin] = new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#c08a6a"), RampStyle.Material), 0.18f, 10f, false),
        [MaterialSlot.Hair] = SurfaceStyle.Satin(Rgb.FromHex("#3a2a22")),
        [MaterialSlot.Abyss] = new SurfaceStyle(PaletteRamp.Create(Rgb.FromHex("#06040c"), RampStyle.Abyss), 0f, 1f, false),
    };
}
