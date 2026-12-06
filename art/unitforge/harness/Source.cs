using System.Numerics;
using PixelForge.Imaging;

/// <summary>Something that can be posed at a clip phase and shaded: a raw glTF spec or an authored unit build.</summary>
public sealed record Source(Func<float, List<MeshTri>> Pose, Func<float, List<PlacedMark>> Marks, MeshProto.Look Look, float Phase, bool Ao)
{
    /// <summary>Optional authored unit identifier when parsed from a <c>u:</c> spec.</summary>
    public string? UnitId { get; init; }

    /// <summary>Optional authored tier when parsed from a <c>u:</c> spec.</summary>
    public Tier UnitTier { get; init; }

    /// <summary>Native token canvas width and height in pixels (256 by default; 512 for Colossal bosses).</summary>
    public int TokenSize { get; init; } = TokenFraming.Size;

    /// <summary>"u:design:clip:phase" for an authored build, otherwise a MeshSpec string.</summary>
    public static Source Parse(string spec)
    {
        if (spec.StartsWith("u:"))
        {
            string[] p = spec.Split(':');
            string[] idParts = p[1].Split('@');
            Tier tier = idParts.Length > 1 ? Enum.Parse<Tier>(idParts[1], ignoreCase: true) : Tier.Standard;
            UnitBuild build = Designs.Get(p[1]);
            Matrix4x4 yaw = Matrix4x4.CreateRotationY(((p.Length > 4 ? float.Parse(p[4]) : 0f) + build.Facing) * MathF.PI / 180f);
            return new Source(ph => Turned(build.Pose(p[2], ph), yaw), ph => build.Marks(p[2], ph).Select(m => m.Moved(yaw)).ToList(), build.Look(), p.Length > 3 ? float.Parse(p[3]) : 0f, true)
            {
                UnitId = idParts[0],
                UnitTier = tier,
                TokenSize = build.TokenSize,
            };
        }
        var ms = MeshSpec.Parse(spec);
        List<MeshTri> first = MeshProto.Load(ms);
        return new Source(ph => MeshProto.Load(ms with { Phase = ph }), _ => [], MeshProto.BuildLook(first, ms), ms.Phase, ms.Opts.ContainsKey("ao"));
    }

    /// <summary>A posed unit turned about the vertical axis for presentation (portraits); designs always face +Z.</summary>
    internal static List<MeshTri> Turned(List<MeshTri> tris, Matrix4x4 yaw) => yaw.IsIdentity ? tris : tris.Select(t => t with
    {
        A = Vector3.Transform(t.A, yaw), B = Vector3.Transform(t.B, yaw), C = Vector3.Transform(t.C, yaw),
        NA = Vector3.TransformNormal(t.NA, yaw), NB = Vector3.TransformNormal(t.NB, yaw), NC = Vector3.TransformNormal(t.NC, yaw),
    }).ToList();
}
