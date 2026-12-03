using AstralBreach.Art.Sheet;
using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Palette;
using PixelForge.Rendering;

/// <summary>
/// A unit on the board: foot position (screen-aligned formation units), facing in degrees relative to the viewer
/// (0 faces the camera, +90 and -90 face across the board), clip loops per reel, its art source, and whether its sprite
/// is mirrored, as a 2D token is flipped to face the other way.
/// </summary>
public sealed record Placement(Vector3 Foot, float Yaw, int Reps, float Size, Source Src, bool Mirror)
{
    /// <summary>"x,z,yaw,reps[,lift[,size[,mirror]]]=spec" where spec is a Source string (which may itself contain '@').</summary>
    public static Placement Parse(string text)
    {
        int at = text.IndexOf('=');
        float[] p = text[..at].Split(',').Select(float.Parse).ToArray();
        return new Placement(new Vector3(p[0], p.Length > 4 ? p[4] : 0f, p[1]), p[2], (int)p[3], p.Length > 5 ? p[5] : 1f, Source.Parse(text[(at + 1)..]), p.Length > 6 && p[6] != 0f);
    }
}

/// <summary>Battle-scene proof: every unit at one shared pixel scale on a procedurally drawn board, one camera, painter-sorted.</summary>
public static class Arena
{
    private const int SpriteSize = 200;
    private const float HalfW = 7.2f, HalfD = 4.2f, Thick = 0.7f, Tile = 1.25f;
    private const int Sky = -1, FrontFace = -2, SideFace = -3;
    private static ReadOnlySpan<float> Bayer => [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    public static void Render(string outDir, int width, int height, int scale, int frames, float pws, IReadOnlyList<Placement> units)
    {
        CameraAngle angle = CameraAngle.ThreeQuarter;
        var cam = new OrthoCamera(new Vector3(0f, 1.1f, 0f), angle.YawDegrees, angle.PitchDegrees, pws, width, height);
        PixelCanvas stage = Stage(cam);
        // Formation coordinates are screen-aligned: X along the screen's right, Z toward the viewer; lift stays world-up.
        Vector3 across = Vector3.Normalize(cam.Right with { Y = 0f }), toward = Vector3.Normalize(-cam.Forward with { Y = 0f });
        float facing = MathF.Atan2(toward.X, toward.Z) * 180f / MathF.PI;
        units = units.Select(u => u with { Foot = (across * u.Foot.X) + (toward * u.Foot.Z) + (Vector3.UnitY * u.Foot.Y), Yaw = facing + u.Yaw }).ToList();
        var order = units.OrderByDescending(u => Vector3.Dot(u.Foot, cam.Forward)).ToList();
        foreach (Placement u in order) Shadow(stage, Projection.Project(cam, u.Foot with { Y = 0f }), pws);
        var reels = order.Select(u => Reel(u, frames, pws)).ToList();
        Directory.CreateDirectory(outDir);
        for (int i = 0; i < frames; i++)
        {
            PixelCanvas frame = stage.Clone();
            for (int k = 0; k < order.Count; k++)
            {
                Vector2 foot = Projection.Project(cam, order[k].Foot);
                frame.Blit(reels[k].Frames[i], (int)MathF.Round(foot.X - reels[k].Anchor.X), (int)MathF.Round(foot.Y - reels[k].Anchor.Y));
            }
            File.WriteAllBytes(Path.Combine(outDir, $"f_{i:000}.png"), PngEncoder.Encode(frame.Upscale(scale)));
        }
    }

    private sealed record ReelData(List<PixelCanvas> Frames, Vector2 Anchor);

    private static ReelData Reel(Placement u, int frames, float pws)
    {
        CameraAngle angle = CameraAngle.ThreeQuarter;
        var cam = new OrthoCamera(new Vector3(0f, 1.2f, 0f), angle.YawDegrees, angle.PitchDegrees, pws, SpriteSize, SpriteSize);
        var list = new List<PixelCanvas>();
        for (int i = 0; i < frames; i++)
        {
            float phase = (u.Src.Phase + (i * u.Reps / (float)frames)) % 1f;
            List<MeshTri> tris = Turn(u.Src.Pose(phase), u.Yaw, u.Size);
            Matrix4x4 turn = Matrix4x4.CreateRotationY(u.Yaw * MathF.PI / 180f);
            List<PlacedMark> marks = u.Src.Marks(phase).Select(m => m.Moved(turn, u.Size)).ToList();
            PixelCanvas sprite = MeshProto.Render(tris, cam, u.Src.Look, u.Src.Ao, marks);
            list.Add(u.Mirror ? sprite.FlipHorizontal() : sprite);
        }
        Vector2 anchor = Projection.Project(cam, Vector3.Zero);
        return new ReelData(list, u.Mirror ? anchor with { X = SpriteSize - 1 - anchor.X } : anchor);
    }

    private static List<MeshTri> Turn(List<MeshTri> tris, float degrees, float size)
    {
        Matrix4x4 r = Matrix4x4.CreateScale(size) * Matrix4x4.CreateRotationY(degrees * MathF.PI / 180f);
        Vector3 P(Vector3 v) => Vector3.Transform(v, r);
        Vector3 N(Vector3 v) => Vector3.Normalize(Vector3.TransformNormal(v, r));
        return tris.Select(t => t with { A = P(t.A), B = P(t.B), C = P(t.C), NA = N(t.NA), NB = N(t.NB), NC = N(t.NC) }).ToList();
    }

    private static void Shadow(PixelCanvas c, Vector2 at, float pws)
    {
        float rx = 0.62f / pws, ry = rx * 0.3f;
        float inkHue = Oklch.FromRgb(Rgb.FromHex("#0c0a14")).H;
        for (int y = (int)(at.Y - ry) - 1; y <= at.Y + ry + 1; y++)
        {
            for (int x = (int)(at.X - rx) - 1; x <= at.X + rx + 1; x++)
            {
                if (!c.Contains(x, y)) continue;
                float dx = (x - at.X) / rx, dy = (y - at.Y) / ry, d = (dx * dx) + (dy * dy);
                if (d > 1f) continue;
                Rgba32 p = c[x, y];
                Oklch lch = Oklch.FromRgb(new Rgb(p.R / 255f, p.G / 255f, p.B / 255f));
                float delta = ((inkHue - lch.H + 540f) % 360f) - 180f;
                float hue = (lch.H + Math.Clamp(delta, -14f, 14f) + 360f) % 360f;
                float lDrop = d < 0.5f ? 0.16f : 0.09f;
                c[x, y] = new Oklch(Math.Clamp(lch.L - lDrop, 0.04f, 0.98f), lch.C * 0.90f, hue).ToRgb().ToRgba32() with { A = p.A };
            }
        }
    }

    /// <summary>Ray-casts the board box per pixel through the same orthographic camera as the units; sky where it misses.</summary>
    private static PixelCanvas Stage(OrthoCamera cam)
    {
        int w = cam.Width, h = cam.Height;
        var ids = new int[w, h];
        var hits = new Vector3[w, h];
        Vector3 min = new(-HalfW, -Thick, -HalfD), max = new(HalfW, 0f, HalfD);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f - (w * 0.5f)) * cam.PixelWorldSize, v = ((h * 0.5f) - (y + 0.5f)) * cam.PixelWorldSize;
                Vector3 o = cam.Target + (cam.Right * u) + (cam.Up * v) - (cam.Forward * 60f);
                (float t, int axis) = Hit(o, cam.Forward, min, max);
                if (t < 0f) { ids[x, y] = Sky; continue; }
                Vector3 p = o + (cam.Forward * t);
                hits[x, y] = p;
                ids[x, y] = axis == 1 ? Cell(p) : axis == 2 ? FrontFace : SideFace;
            }
        }
        var c = new PixelCanvas(w, h);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++) c[x, y] = Shade(ids, hits, x, y, w, h);
        }
        return c;
    }

    private static int Cell(Vector3 p) => ((int)MathF.Floor((p.X / Tile) + 100f) * 1000) + (int)MathF.Floor((p.Z / Tile) + 100f);

    private static Rgba32 Shade(int[,] ids, Vector3[,] hits, int x, int y, int w, int h)
    {
        int id = ids[x, y];
        float dither = Bayer[((y & 3) * 4) + (x & 3)] / 16f;
        if (id == Sky) return SkyColor(x, y, w, h, dither);
        Vector3 p = hits[x, y];
        int right = x + 1 < w ? ids[x + 1, y] : id, below = y + 1 < h ? ids[x, y + 1] : id, above = y > 0 ? ids[x, y - 1] : id;
        if (id == FrontFace || id == SideFace)
        {
            bool lip = above >= 0;
            Rgb side = id == FrontFace ? Rgb.FromHex("#1a2136") : Rgb.FromHex("#10152a");
            float fade = Band(Math.Clamp(-p.Y / Thick, 0f, 1f), dither, 3);
            return lip ? Rgb.FromHex("#56648f").ToRgba32() : Mix(side, Rgb.FromHex("#080a14"), fade * 0.7f).ToRgba32();
        }
        bool ally = p.X < 0f;
        int ix = (id / 1000) - 100, iz = (id % 1000) - 100;
        Rgb a = ally ? Rgb.FromHex("#1d2b47") : Rgb.FromHex("#311d3c"), b = ally ? Rgb.FromHex("#22324f") : Rgb.FromHex("#382144");
        Rgb baseColor = ((ix + iz) & 1) == 0 ? a : b;
        float far = Band(Math.Clamp((HalfD - p.Z) / (2f * HalfD), 0f, 1f), dither, 4);
        baseColor = Mix(baseColor, Rgb.FromHex("#0c0f1e"), far * 0.55f);
        if (above == Sky) return Rgb.FromHex("#6b7bb0").ToRgba32();
        bool edge = (right >= 0 && right != id) || (below >= 0 && below != id);
        if (!edge) return baseColor.ToRgba32();
        bool centre = right >= 0 && (((right / 1000) - 100) * ix) <= 0 && (right / 1000) != (id / 1000) && MathF.Abs(p.X) < Tile * 0.6f;
        return centre ? Rgb.FromHex("#b46cff").ToRgba32() : Mix(baseColor, Rgb.FromHex("#7d8cc4"), 0.32f).ToRgba32();
    }

    private static Rgba32 SkyColor(int x, int y, int w, int h, float dither)
    {
        float t = Band(Math.Clamp(y / (h * 0.62f), 0f, 1f), dither, 6);
        Rgb sky = Mix(Rgb.FromHex("#04050d"), Rgb.FromHex("#1b1033"), t);
        uint hash = (uint)((x * 73856093) ^ (y * 19349663));
        hash ^= hash >> 13; hash *= 0x5bd1e995; hash ^= hash >> 15;
        float r = (hash & 0xffff) / 65535f;
        if (r < 0.0016f) return Rgb.FromHex("#e8ecff").ToRgba32();
        if (r < 0.006f) return Mix(sky, Rgb.FromHex("#8a94c8"), 0.55f).ToRgba32();
        float cx = (w * 0.5f) + (2.5f * MathF.Sin(y * 0.09f)) + (1.5f * MathF.Sin((y * 0.31f) + 1f));
        float len = h * 0.34f, along = y / len;
        if (along > 1f) return sky.ToRgba32();
        float width = (2.2f + (3.5f * MathF.Sin(along * MathF.PI))) * (1f - (0.4f * along));
        float d = MathF.Abs(x - cx) / width;
        if (d < 0.22f) return Rgb.FromHex("#fff0ff").ToRgba32();
        if (d < 1f) return Rgb.FromHex("#d55ac0").ToRgba32();
        if (d < 3.4f) return Mix(sky, Rgb.FromHex("#7a2a9a"), Band(1f - ((d - 1f) / 2.4f), dither, 3) * 0.75f).ToRgba32();
        return sky.ToRgba32();
    }

    private static float Band(float t, float dither, int steps) => MathF.Min(steps, MathF.Floor((t * steps) + dither)) / steps;

    private static Rgb Mix(Rgb a, Rgb b, float t) => new(a.R + ((b.R - a.R) * t), a.G + ((b.G - a.G) * t), a.B + ((b.B - a.B) * t));

    private static float C(Vector3 v, int a) => a == 0 ? v.X : a == 1 ? v.Y : v.Z;

    private static (float T, int Axis) Hit(Vector3 o, Vector3 d, Vector3 min, Vector3 max)
    {
        float near = float.NegativeInfinity, far = float.PositiveInfinity;
        int axis = -1;
        for (int a = 0; a < 3; a++)
        {
            float oa = C(o, a), da = C(d, a), lo = C(min, a), hi = C(max, a);
            if (MathF.Abs(da) < 1e-8f)
            {
                if (oa < lo || oa > hi) return (-1f, -1);
                continue;
            }
            float t1 = (lo - oa) / da, t2 = (hi - oa) / da;
            if (t1 > t2) (t1, t2) = (t2, t1);
            if (t1 > near) { near = t1; axis = a; }
            far = MathF.Min(far, t2);
            if (near > far) return (-1f, -1);
        }
        return (near, axis);
    }
}
