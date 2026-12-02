using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The canonical text of a Godot value in a client golden. Reals are rounded to <see cref="Decimals"/> places, so
/// float noise below that precision never shows as a difference, and negative zero reads as zero. Long text and
/// packed arrays are reduced to their length and a hash, which keeps a dump readable while still catching any change;
/// a packed array of reals is hashed from its rounded text, so it is as blind to float noise as a single real.
/// Objects are described by the caller, which knows how it names nodes and resources.
/// </summary>
internal static class VariantText
{
    /// <summary>The decimal places every real is rounded to.</summary>
    public const int Decimals = 4;

    private const string RealFormat = "0.0000";
    private const string NegativeZero = "-0.0000";
    private const int MaxInlineTextLength = 120;

    public static string Format(Variant value, Func<GodotObject, string> describeObject)
    {
        ArgumentNullException.ThrowIfNull(describeObject);
        return value.VariantType switch
        {
            Variant.Type.Nil => "null",
            Variant.Type.Object => value.AsGodotObject() is { } obj ? describeObject(obj) : "null",
            Variant.Type.Array => List(value.AsGodotArray(), describeObject),
            Variant.Type.Dictionary => Map(value.AsGodotDictionary(), describeObject),
            _ => Plain(value),
        };
    }

    public static string Real(double value)
    {
        string text = value.ToString(RealFormat, CultureInfo.InvariantCulture);
        return text == NegativeZero ? RealFormat : text;
    }

    public static string Text(string value)
    {
        ArgumentNullException.ThrowIfNull(value);
        return value.Length <= MaxInlineTextLength && !value.Contains('\n', StringComparison.Ordinal)
            ? Quote(value)
            : $"text[{value.Length}] #{Hash(Encoding.UTF8.GetBytes(value))}";
    }

    public static string Vector(Vector2 v) => $"({Real(v.X)}, {Real(v.Y)})";

    public static string Vector(Vector3 v) => $"({Real(v.X)}, {Real(v.Y)}, {Real(v.Z)})";

    public static string Vector(Vector4 v) => $"({Real(v.X)}, {Real(v.Y)}, {Real(v.Z)}, {Real(v.W)})";

    public static string Colour(Color c) => $"rgba({Real(c.R)}, {Real(c.G)}, {Real(c.B)}, {Real(c.A)})";

    public static string Box(Rect2 r) => $"rect({Vector(r.Position)} {Vector(r.Size)})";

    public static string Bounds(Aabb b) => $"aabb({Vector(b.Position)} {Vector(b.Size)})";

    public static string Points(IReadOnlyList<Vector2> points)
    {
        ArgumentNullException.ThrowIfNull(points);
        return "[" + string.Join(", ", points.Select(Vector)) + "]";
    }

    /// <summary>The first 16 hex digits of the SHA-256 of <paramref name="bytes"/>.</summary>
    public static string Hash(ReadOnlySpan<byte> bytes) => Convert.ToHexString(SHA256.HashData(bytes))[..16].ToLowerInvariant();

    private static string Plain(Variant value) => value.VariantType switch
    {
        Variant.Type.Bool => value.AsBool() ? "true" : "false",
        Variant.Type.Int => value.AsInt64().ToString(CultureInfo.InvariantCulture),
        Variant.Type.Float => Real(value.AsDouble()),
        Variant.Type.String => Text(value.AsString()),
        Variant.Type.StringName => "&" + Text(value.AsStringName().ToString()),
        Variant.Type.NodePath => "^" + Text(value.AsNodePath().ToString()),
        Variant.Type.Rid => "rid",
        Variant.Type.Callable => "callable",
        Variant.Type.Signal => "signal",
        _ => Geometric(value),
    };

    private static string Geometric(Variant value) => value.VariantType switch
    {
        Variant.Type.Vector2 => Vector(value.AsVector2()),
        Variant.Type.Vector2I => value.AsVector2I().ToString(),
        Variant.Type.Vector3 => Vector(value.AsVector3()),
        Variant.Type.Vector3I => value.AsVector3I().ToString(),
        Variant.Type.Vector4 => Vector(value.AsVector4()),
        Variant.Type.Vector4I => value.AsVector4I().ToString(),
        Variant.Type.Color => Colour(value.AsColor()),
        Variant.Type.Rect2 => Box(value.AsRect2()),
        Variant.Type.Rect2I => value.AsRect2I().ToString(),
        Variant.Type.Quaternion => QuaternionText(value.AsQuaternion()),
        Variant.Type.Plane => PlaneText(value.AsPlane()),
        _ => Transform(value),
    };

    private static string Transform(Variant value) => value.VariantType switch
    {
        Variant.Type.Transform2D => Transform2DText(value.AsTransform2D()),
        Variant.Type.Basis => BasisText(value.AsBasis()),
        Variant.Type.Transform3D => Transform3DText(value.AsTransform3D()),
        Variant.Type.Projection => ProjectionText(value.AsProjection()),
        Variant.Type.Aabb => Bounds(value.AsAabb()),
        _ => Packed(value),
    };

    private static string Packed(Variant value) => value.VariantType switch
    {
        Variant.Type.PackedByteArray => Exact("bytes", value.AsByteArray()),
        Variant.Type.PackedInt32Array => Exact("int32", value.AsInt32Array()),
        Variant.Type.PackedInt64Array => Exact("int64", value.AsInt64Array()),
        Variant.Type.PackedFloat32Array => Rounded("float32", value.AsFloat32Array(), real => Real(real)),
        Variant.Type.PackedFloat64Array => Rounded("float64", value.AsFloat64Array(), Real),
        Variant.Type.PackedVector2Array => Rounded("vector2", value.AsVector2Array(), Vector),
        Variant.Type.PackedVector3Array => Rounded("vector3", value.AsVector3Array(), Vector),
        Variant.Type.PackedVector4Array => Rounded("vector4", value.AsVector4Array(), Vector),
        Variant.Type.PackedColorArray => Rounded("color", value.AsColorArray(), Colour),
        Variant.Type.PackedStringArray => Text(string.Join("\n", value.AsStringArray())),
        _ => throw new NotSupportedException($"No canonical text for a {value.VariantType} value."),
    };

    // An integer array's element kind, length and the hash of its raw element bytes, which are exact.
    private static string Exact<T>(string kind, T[] elements)
        where T : unmanaged =>
        $"{kind}[{elements.Length}] #{Hash(MemoryMarshal.AsBytes(elements.AsSpan()))}";

    // A real array's element kind, length and the hash of its elements' canonical text.
    private static string Rounded<T>(string kind, T[] elements, Func<T, string> text) =>
        $"{kind}[{elements.Length}] #{Hash(Encoding.UTF8.GetBytes(string.Join(' ', elements.Select(text))))}";

    private static string List(Godot.Collections.Array items, Func<GodotObject, string> describeObject) =>
        "[" + string.Join(", ", items.Select(item => Format(item, describeObject))) + "]";

    private static string Map(Godot.Collections.Dictionary map, Func<GodotObject, string> describeObject) =>
        "{" + string.Join(", ", map.Select(e => $"{Format(e.Key, describeObject)}: {Format(e.Value, describeObject)}")) + "}";

    private static string QuaternionText(Quaternion q) => $"quat({Real(q.X)}, {Real(q.Y)}, {Real(q.Z)}, {Real(q.W)})";

    private static string PlaneText(Plane p) => $"plane({Vector(p.Normal)}, {Real(p.D)})";

    private static string Transform2DText(Transform2D t) => $"[x:{Vector(t.X)} y:{Vector(t.Y)} o:{Vector(t.Origin)}]";

    private static string BasisText(Basis b) => $"[x:{Vector(b.X)} y:{Vector(b.Y)} z:{Vector(b.Z)}]";

    public static string Transform3DText(Transform3D t) => $"[x:{Vector(t.Basis.X)} y:{Vector(t.Basis.Y)} z:{Vector(t.Basis.Z)} o:{Vector(t.Origin)}]";

    private static string ProjectionText(Projection p) => $"[x:{Vector(p.X)} y:{Vector(p.Y)} z:{Vector(p.Z)} w:{Vector(p.W)}]";

    private static string Quote(string value) =>
        "\"" + value.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal) + "\"";
}
