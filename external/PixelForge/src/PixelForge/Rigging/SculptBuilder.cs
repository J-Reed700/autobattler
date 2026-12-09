using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Rigging;

/// <summary>
/// Fluent, frame-aware 3D sculpting builder with named joint sockets so complex models read as anatomy and
/// architecture instead of raw <see cref="Vector3"/> math.
/// </summary>
public sealed class SculptBuilder
{
    private readonly ModelBuilder _model;
    private readonly Vector3 _origin;
    private readonly Quaternion _rotation;
    private readonly Dictionary<string, Vector3> _sockets;
    private readonly int _groupId;
    private readonly SurfacePattern? _pattern;

    public SculptBuilder(ModelBuilder model)
        : this(model, Vector3.Zero, Quaternion.Identity, new Dictionary<string, Vector3>(StringComparer.Ordinal), 0, null)
    {
    }

    public SculptBuilder(ModelBuilder model, Vector3 origin, Quaternion rotation)
        : this(model, origin, rotation, new Dictionary<string, Vector3>(StringComparer.Ordinal), 0, null)
    {
    }

    private SculptBuilder(ModelBuilder model, Vector3 origin, Quaternion rotation, Dictionary<string, Vector3> sockets, int groupId, SurfacePattern? pattern)
    {
        _model = model ?? throw new ArgumentNullException(nameof(model));
        _origin = origin;
        _rotation = Quaternion.Normalize(rotation);
        _sockets = sockets;
        _groupId = groupId;
        _pattern = pattern;
    }

    public ModelBuilder Inner => _model;

    public Quaternion FrameRotation => _rotation;

    public int GroupId => _groupId;

    public SurfacePattern? Pattern => _pattern;

    public Vector3 ToWorld(Vector3 local) => _origin + Vector3.Transform(local, _rotation);

    public SculptBuilder InFrame(Vector3 localOrigin, Quaternion localRotation, Action<SculptBuilder> build)
    {
        ArgumentNullException.ThrowIfNull(build);
        var child = new SculptBuilder(_model, ToWorld(localOrigin), _rotation * localRotation, _sockets, _groupId, _pattern);
        build(child);
        return this;
    }

    /// <summary>Returns a frame sharing this transform that assigns <paramref name="groupId"/> to subsequent parts.</summary>
    public SculptBuilder WithGroup(int groupId) => new(_model, _origin, _rotation, _sockets, groupId, _pattern);

    /// <summary>Returns a frame sharing this transform with a freshly allocated group id.</summary>
    public SculptBuilder NewGroup() => WithGroup(_model.AllocateGroupId());

    /// <summary>Returns a frame sharing this transform that applies <paramref name="pattern"/> to subsequent parts.</summary>
    public SculptBuilder WithPattern(SurfacePattern? pattern) => new(_model, _origin, _rotation, _sockets, _groupId, pattern);

    /// <summary>Executes <paramref name="build"/> inside a newly allocated <see cref="GroupId"/> for interior seam lines.</summary>
    public SculptBuilder SubGroup(Action<SculptBuilder> build)
    {
        ArgumentNullException.ThrowIfNull(build);
        build(NewGroup());
        return this;
    }

    /// <summary>
    /// Builds an isolated sub-model via <paramref name="build"/> so CSG cuts stay scoped to that group,
    /// then places it as a single <see cref="GroupShape"/> in this frame.
    /// </summary>
    public SculptBuilder Scoped(Vector3 localOrigin, Quaternion localRotation, Action<SculptBuilder> build, float blend = 0f, MaterialSlot fallbackMaterial = MaterialSlot.Armor)
    {
        ArgumentNullException.ThrowIfNull(build);
        var temp = new ModelBuilder();
        var sub = new SculptBuilder(temp, Vector3.Zero, Quaternion.Identity, _sockets, _model.AllocateGroupId(), _pattern);
        build(sub);
        var group = new GroupShape(temp.Build());
        _model.Add(new SdfPart(group, ToWorld(localOrigin), _rotation * localRotation, fallbackMaterial, blend)
        {
            GroupId = _groupId != 0 ? _groupId : sub.GroupId,
            Pattern = _pattern,
        });
        return this;
    }

    public SculptBuilder AimedFrame(Vector3 localOrigin, Vector3 localAim, Action<SculptBuilder> build) =>
        InFrame(localOrigin, Rotations.AimY(localAim), build);

    public SculptBuilder Mark(string socket, Vector3 localPosition)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(socket);
        _sockets[socket] = ToWorld(localPosition);
        return this;
    }

    public Vector3 Socket(string socket) =>
        _sockets.TryGetValue(socket, out Vector3 world)
            ? world
            : throw new KeyNotFoundException($"Unknown sculpt socket '{socket}'.");

    public SculptBuilder Add(ISdfShape shape, Vector3 at, MaterialSlot material, Quaternion? rotation = null, float blend = 0f)
    {
        ArgumentNullException.ThrowIfNull(shape);
        _model.Add(new SdfPart(shape, ToWorld(at), _rotation * (rotation ?? Quaternion.Identity), material, blend)
        {
            GroupId = _groupId,
            Pattern = _pattern,
        });
        return this;
    }

    public SculptBuilder Pair(ISdfShape shape, Vector3 at, MaterialSlot material, Quaternion? rotation = null, float blend = 0f)
    {
        ArgumentNullException.ThrowIfNull(shape);
        Quaternion rot = rotation ?? Quaternion.Identity;
        Add(shape, at, material, rot, blend);
        var mirroredRot = new Quaternion(rot.X, -rot.Y, -rot.Z, rot.W);
        return Add(shape.MirroredX(), at with { X = -at.X }, material, mirroredRot, blend);
    }

    public SculptBuilder BevelBox(Vector3 at, Vector3 halfExtents, float chamfer, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new BevelBoxShape(halfExtents, chamfer), at, material, rotation, blend);

    public SculptBuilder TaperedBox(Vector3 at, Vector3 halfExtents, float topScale, float rounding, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new TaperedBoxShape(halfExtents, topScale, rounding), at, material, rotation, blend);

    public SculptBuilder RoundBox(Vector3 at, Vector3 halfExtents, float rounding, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new RoundBoxShape(halfExtents, rounding), at, material, rotation, blend);

    public SculptBuilder Ellipsoid(Vector3 at, Vector3 radii, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new EllipsoidShape(radii), at, material, rotation, blend);

    public SculptBuilder Sphere(Vector3 at, float radius, MaterialSlot material, float blend = 0f) =>
        Add(new SphereShape(radius), at, material, null, blend);

    public SculptBuilder Cylinder(Vector3 at, float radius, float halfHeight, float rounding, MaterialSlot material, Quaternion? rotation = null) =>
        Add(new CylinderShape(radius, halfHeight, rounding), at, material, rotation);

    public SculptBuilder HexPrism(Vector3 at, float apothem, float halfHeight, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new HexPrismShape(apothem, halfHeight), at, material, rotation, blend);

    public SculptBuilder Torus(Vector3 at, float majorRadius, float minorRadius, MaterialSlot material, Quaternion? rotation = null) =>
        Add(new TorusShape(majorRadius, minorRadius), at, material, rotation);

    public SculptBuilder Crystal(Vector3 at, Vector3 radii, MaterialSlot material, Quaternion? rotation = null) =>
        Add(new OctahedronShape(radii), at, material, rotation);

    public SculptBuilder Tube(Vector3 from, Vector3 to, float radiusA, float radiusB, MaterialSlot material, float blend = 0f) =>
        Add(new RoundConeShape(from, to, radiusA, radiusB), Vector3.Zero, material, null, blend);

    public SculptBuilder SplineTube(Vector3 start, Vector3 control, Vector3 end, float radiusStart, float radiusEnd, MaterialSlot material, int segments = 4)
    {
        Vector3[] pts = SplineChain.SampleQuadratic(start, control, end, segments);
        for (int i = 0; i < pts.Length - 1; i++)
        {
            float rA = float.Lerp(radiusStart, radiusEnd, i / (float)segments);
            float rB = float.Lerp(radiusStart, radiusEnd, (i + 1) / (float)segments);
            Tube(pts[i], pts[i + 1], rA, rB, material, MathF.Min(rA, rB) * 0.45f);
        }

        return this;
    }

    public SculptBuilder CarveSphere(Vector3 at, float radius, float blend = 0f)
    {
        _model.Carve(new SphereShape(radius), ToWorld(at), _rotation, blend);
        return this;
    }

    /// <summary>Subtracts <paramref name="shape"/> in this frame's local space.</summary>
    public SculptBuilder Carve(ISdfShape shape, Vector3 at, Quaternion? rotation = null, float blend = 0f)
    {
        ArgumentNullException.ThrowIfNull(shape);
        _model.Carve(shape, ToWorld(at), _rotation * (rotation ?? Quaternion.Identity), blend);
        return this;
    }

    /// <summary>Adds an extruded 2D XY-plane polygon with optional Z bevel.</summary>
    public SculptBuilder Extrude(
        Vector3 at,
        ImmutableArray<Vector2> vertices,
        float halfDepth,
        MaterialSlot material,
        float bevel = 0f,
        Quaternion? rotation = null,
        float blend = 0f) =>
        Add(new PolygonExtrudeShape(vertices, halfDepth, bevel), at, material, rotation, blend);

    /// <summary>Adds a surface of revolution around the local +Y axis from a 2D (radius, y) profile.</summary>
    public SculptBuilder Lathe(
        Vector3 at,
        ImmutableArray<Vector2> profile,
        MaterialSlot material,
        float bevel = 0f,
        Quaternion? rotation = null,
        float blend = 0f) =>
        Add(new LatheShape(profile, bevel), at, material, rotation, blend);

    /// <summary>Adds a radially fluted surface of revolution for pleated capes, skirts and mantles.</summary>
    public SculptBuilder FlutedLathe(
        Vector3 at,
        ImmutableArray<Vector2> profile,
        float foldAmplitude,
        int foldCount,
        MaterialSlot material,
        float bevel = 0f,
        Quaternion? rotation = null,
        float foldPhase = 0f) =>
        Add(new LatheShape(profile, bevel, foldAmplitude, foldCount, foldPhase), at, material, rotation);

    /// <summary>Adds a hollow onion shell wrapping <paramref name="inner"/>.</summary>
    public SculptBuilder Shell(ISdfShape inner, float thickness, Vector3 at, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new ShellShape(inner, thickness), at, material, rotation, blend);

    /// <summary>Adds a cut hollow spherical bowl or dome.</summary>
    public SculptBuilder CutHollowSphere(Vector3 at, float radius, float cutHeight, float thickness, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new CutHollowSphereShape(radius, cutHeight, thickness), at, material, rotation, blend);

    /// <summary>Adds a smooth quadratic Bézier tapered tube.</summary>
    public SculptBuilder BezierTube(Vector3 a, Vector3 b, Vector3 c, float radiusStart, float radiusEnd, MaterialSlot material, float blend = 0f) =>
        Add(new QuadraticBezierShape(a, b, c, radiusStart, radiusEnd), Vector3.Zero, material, null, blend);

    /// <summary>Adds a bent or twisted shape.</summary>
    public SculptBuilder Deformed(ISdfShape inner, DeformKind kind, float amount, Vector3 at, MaterialSlot material, Quaternion? rotation = null, float blend = 0f) =>
        Add(new DeformedShape(inner, kind, amount), at, material, rotation, blend);
}
