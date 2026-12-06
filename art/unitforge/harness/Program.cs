using System.Numerics;
using UnitForge.Harness;
using AstralBreach.Art.Units;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Sdf;
string outFile = args[0]; int size = int.Parse(args[1]); int scale = int.Parse(args[2]);
if (args[3] == "plans")
{
    foreach (var id in File.ReadAllLines("ids.txt").SelectMany(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries))) { var pr = UnitProfileResolver.Resolve(id); Console.WriteLine($"{pr.Plan} {id} {pr.Loadout.MainHand} {pr.Loadout.OffHand} {pr.Loadout.Head}"); }
    return;
}
if (args[3] == "rules")
{
    foreach (var id in File.ReadAllLines("ids.txt").SelectMany(l => l.Split(' ', StringSplitOptions.RemoveEmptyEntries)))
    {
        var pr = UnitProfileResolver.Resolve(id);
        int comps = pr.Plan is AstralBreach.Art.Units.Profile.BodyPlan.Humanoid or AstralBreach.Art.Units.Profile.BodyPlan.Armoured ? 1 : 0;
        string grip = "";
        if (pr.Plan is AstralBreach.Art.Units.Profile.BodyPlan.Humanoid or AstralBreach.Art.Units.Profile.BodyPlan.Armoured)
        {
            var rig = AstralBreach.Art.Units.Humans.HumanFigure.Rig(pr);
            float headPx = rig.Skeleton.HeadHeight / UnitPortraitRenderer.SpriteCamera(id).PixelWorldSize;
            grip = $"main {rig.MainGrip.DeviationDegrees,5:F1} off {(rig.OffHandGrips ? rig.OffGrip.DeviationDegrees.ToString("F1") : "-"),5} headPx {headPx:F1} {pr.Loadout.MainHand} {pr.Loadout.OffHand}";
        }
        Console.WriteLine($"{pr.Plan,-9} {id,-32} comps {comps} {grip}");
    }
    return;
}
if (args[3] == "proto")
{
    var tiles = new List<PixelCanvas>();
    var aegis = FactionLook.For(UnitFaction.Aegis); var ecl = FactionLook.For(UnitFaction.Eclipse);
    var k = new ModelBuilder(); Proto.Knight(k, Proto.Pose(new(0.30f, 1.08f, 0.22f), new(-0.30f, 1.12f, 0.30f), new(0.20f, 0, 0.12f), new(-0.18f, 0, -0.12f), 12f));
    var m = new ModelBuilder(); Proto.Mage(m, Proto.Pose(new(0.30f, 1.12f, 0.12f), new(-0.32f, 1.22f, 0.22f), new(0.12f, 0, 0.05f), new(-0.12f, 0, -0.05f), -10f));
    var r = new ModelBuilder(); Proto.Ranger(r, Proto.Pose(new(0.16f, 1.12f, 0.26f), new(-0.30f, 1.20f, 0.36f), new(0.20f, 0, 0.14f), new(-0.20f, 0, -0.12f), 24f));
    var kin = FactionLook.For(UnitFaction.Kinetic);
    foreach (int sz in new[] { size, size * 3 / 2 })
    {
        int up = Math.Max(1, scale * size / sz);
        tiles.Add(Proto.Render(k.Build(), aegis, sz).Upscale(up));
        tiles.Add(Proto.Render(m.Build(), ecl, sz, PixelForge.Palette.Rgb.FromHex("#e8e0d0")).Upscale(up));
        tiles.Add(Proto.Render(r.Build(), kin, sz, PixelForge.Palette.Rgb.FromHex("#4a2e22")).Upscale(up));
    }
    File.WriteAllBytes(outFile, PngEncoder.Encode(ContactSheet.Build(tiles, 3)));
    return;
}
if (args[3] == "token")
{
    var tiles = new List<PixelCanvas>();
    foreach (string spec in args.Skip(5))
    {
        var src = Source.Parse(spec);
        var tris = src.Pose(src.Phase);
        var cam = TokenFraming.Fit(tris, src.TokenSize);
        tiles.Add(Token.Compose(src, tris, cam, src.Marks(src.Phase)).Upscale(scale));
    }
    File.WriteAllBytes(outFile, PngEncoder.Encode(ContactSheet.Build(tiles, Math.Min(int.Parse(args[4]), tiles.Count))));
    return;
}
if (args[3] == "mesh")
{
    var margins = new PixelForge.Rendering.FrameMargins(Left: 6, Top: 6, Right: 6, Bottom: 6);
    var tiles = new List<PixelCanvas>();
    foreach (string spec in args.Skip(5))
    {
        if (spec.StartsWith("sdf:")) { tiles.Add(UnitPortraitRenderer.RenderPortrait(spec[4..], size).Upscale(scale)); continue; }
        var src = Source.Parse(spec);
        var tris = src.Pose(src.Phase);
        var cam = MeshProto.Fit(MeshProto.Points(tris), size, size, margins);
        tiles.Add(Token.Compose(src, tris, cam, src.Marks(src.Phase)).Upscale(scale));
    }
    File.WriteAllBytes(outFile, PngEncoder.Encode(ContactSheet.Build(tiles, Math.Min(int.Parse(args[4]), tiles.Count))));
    return;
}
if (args[3] == "zoom")
{
    // <out> <factor> _ zoom <in.png> <x> <y> <w> <h>: a nearest-neighbour enlargement of one region, for inspecting pixels.
    var src = PngDecoder.Decode(File.ReadAllBytes(args[4]));
    int x0 = int.Parse(args[5]), y0 = int.Parse(args[6]), w = int.Parse(args[7]), h = int.Parse(args[8]);
    var region = new PixelCanvas(w, h);
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) region[x, y] = src[Math.Clamp(x0 + x, 0, src.Width - 1), Math.Clamp(y0 + y, 0, src.Height - 1)];
    File.WriteAllBytes(outFile, PngEncoder.Encode(region.Upscale(size)));
    return;
}
if (args[3] == "faces")
{
    // <out> <size> <scale> faces <crop> <spec>...: each token beside an enlarged crop of its face, centred on its marks.
    var margins = new PixelForge.Rendering.FrameMargins(Left: 6, Top: 6, Right: 6, Bottom: 6);
    // A negative crop size writes the enlarged crops alone, in one row.
    bool cropsOnly = args[4].StartsWith('-');
    int crop = Math.Abs(int.Parse(args[4]));
    var tiles = new List<PixelCanvas>();
    foreach (string spec in args.Skip(5))
    {
        var src = Source.Parse(spec);
        var tris = src.Pose(src.Phase);
        var cam = MeshProto.Fit(MeshProto.Points(tris), size, size, margins);
        var marks = src.Marks(src.Phase);
        var token = Token.Compose(src, tris, cam, marks);
        Vector3 c = marks.Count > 0 ? marks.Aggregate(Vector3.Zero, (a, m) => a + m.At) / marks.Count : MeshProto.Points(tris).MaxBy(q => q.Y);
        Vector3 d = c - cam.Target;
        int cx = (int)((Vector3.Dot(d, cam.Right) / cam.PixelWorldSize) + (size * 0.5f)), cy = (int)((size * 0.5f) - (Vector3.Dot(d, cam.Up) / cam.PixelWorldSize));
        var face = new PixelCanvas(crop, crop);
        for (int y = 0; y < crop; y++) for (int x = 0; x < crop; x++) face[x, y] = token[Math.Clamp(cx - (crop / 2) + x, 0, size - 1), Math.Clamp(cy - (crop / 2) + y, 0, size - 1)];
        Console.Error.WriteLine($"{spec}: {1f / cam.PixelWorldSize:F1} px/m");
        if (!cropsOnly) tiles.Add(token.Upscale(scale));
        tiles.Add(face.Upscale(size * scale / crop));
    }
    File.WriteAllBytes(outFile, PngEncoder.Encode(ContactSheet.Build(tiles, cropsOnly ? tiles.Count : 4)));
    return;
}
if (args[3] is "ladder" or "cutout")
{
    // One row per design spec ("u:goblin:Sword_Idle:0.3"), its three tiers on one camera (LadderRow). A cutout draws the
    // same figures alone, with no backdrop or shadow, on the Cutout key colour, for scripts/lint.py to find their outlines.
    var tiles = new List<PixelCanvas>();
    foreach (string spec in args.Skip(4))
    {
        var row = LadderRow.Of(spec, size);
        Console.Error.WriteLine($"{row.Unit}: {1f / row.Camera.PixelWorldSize:F1} px/m");
        foreach (var src in row.Tiers)
        {
            var tris = src.Pose(src.Phase);
            var marks = src.Marks(src.Phase);
            PixelCanvas tile = args[3] == "cutout" ? Cutout.Keyed(MeshProto.Render(tris, row.Camera, src.Look, src.Ao, marks)) : Token.Compose(src, tris, row.Camera, marks);
            tiles.Add(tile.Upscale(scale));
        }
    }
    File.WriteAllBytes(outFile, PngEncoder.Encode(ContactSheet.Build(tiles, 3)));
    return;
}
if (args[3] == "facecheck")
{
    // Each spec's face marks, landed of inked, per tier on a ladder of `size` and on a board token of args[4] pixels.
    foreach (string spec in args.Skip(5)) Console.WriteLine(FaceCheck.Line(spec, size, int.Parse(args[4])));
    return;
}
if (args[3] == "frames")
{
    var margins = new PixelForge.Rendering.FrameMargins(Left: 6, Top: 6, Right: 6, Bottom: 6);
    int count = int.Parse(args[4]);
    var ms = MeshSpec.Parse(args[5]);
    var poses = Enumerable.Range(0, count).Select(i => MeshProto.Load(ms with { Phase = i / (float)count })).ToList();
    var look = MeshProto.BuildLook(poses[0], ms);
    var cam = MeshProto.Fit(poses.SelectMany(MeshProto.Points), size, size, margins);
    Directory.CreateDirectory(outFile);
    for (int i = 0; i < count; i++)
    {
        var sprite = MeshProto.Render(poses[i], cam, look, ao: ms.Opts.ContainsKey("ao"));
        File.WriteAllBytes(Path.Combine(outFile, $"f_{i:000}.png"), PngEncoder.Encode(PortraitComposer.Compose(sprite, look.Backdrop, look.Energy).Upscale(scale)));
    }
    return;
}
if (args[3] == "anim")
{
    var margins = new PixelForge.Rendering.FrameMargins(Left: 6, Top: 6, Right: 6, Bottom: 6);
    int count = int.Parse(args[4]), columns = int.Parse(args[5]);
    var strips = new List<List<PixelCanvas>>();
    foreach (string spec in args.Skip(6))
    {
        var src = Source.Parse(spec);
        var poses = Enumerable.Range(0, count).Select(i => src.Pose(src.Phase + (i / (float)count))).ToList();
        var look = src.Look;
        var cam = MeshProto.Fit(poses.SelectMany(MeshProto.Points), size, size, margins);
        strips.Add(poses.Select(p => PortraitComposer.Compose(MeshProto.Render(p, cam, look, src.Ao), look.Backdrop, look.Energy).Upscale(scale)).ToList());
    }
    Directory.CreateDirectory(outFile);
    for (int i = 0; i < count; i++)
    {
        File.WriteAllBytes(Path.Combine(outFile, $"f_{i:000}.png"), PngEncoder.Encode(ContactSheet.Build(strips.Select(s => s[i]).ToList(), columns)));
    }
    return;
}
if (args[3] == "scene")
{
    // <outdir> <width> <scale> scene <height> <frames> <pixelWorldSize> <x,z,yaw,reps[,lift[,size]]=spec>...
    Arena.Render(outFile, size, int.Parse(args[4]), scale, int.Parse(args[5]), float.Parse(args[6]), args.Skip(7).Select(Placement.Parse).ToList());
    return;
}
if (args[3] == "bones")
{
    var rig = new Rig(args[4]);
    for (int i = 0; i < rig.Count; i++)
    {
        var f = rig.Frame[i];
        Console.WriteLine($"{i,2} {Rig.Short(rig.Model.LogicalSkins[0].GetJoint(i).Joint.Name),-16} head {rig.Head[i].X,6:F3} {rig.Head[i].Y,6:F3} {rig.Head[i].Z,6:F3}  len {rig.Length(i):F3}  Y {f.M21,5:F2} {f.M22,5:F2} {f.M23,5:F2}");
    }
    return;
}
if (args[3] == "stats")
{
    var src = Source.Parse(args[4]);
    foreach (var g in src.Pose(src.Phase).GroupBy(t => t.Swatch.G).OrderBy(g => g.Key))
    {
        var ys = g.SelectMany(t => new[] { t.A.Y, t.B.Y, t.C.Y }).ToList();
        Console.WriteLine($"{(PixelForge.Sdf.MaterialSlot)g.Key,-10} tris {g.Count(),5}  y {ys.Min():F2}..{ys.Max():F2}");
    }
    return;
}
if (args[3] == "measure")
{
    var u = new UnitBuild(Designs.Ual, AstralBreach.Art.Units.Profile.UnitFaction.Aegis).Body(("M_Main", PixelForge.Sdf.MaterialSlot.Cloth), ("M_Joints", PixelForge.Sdf.MaterialSlot.Gunmetal));
    var pts = u.Mesh.P;
    Console.WriteLine("torso slices (|x|<0.3 excluding arms above 1.38 with |x|>0.2):");
    for (float y = 0.80f; y <= 1.82f; y += 0.04f)
    {
        var band = pts.Where(p => MathF.Abs(p.Y - y) < 0.02f && MathF.Abs(p.X) < (p.Y > 1.36f ? 0.21f : 0.3f)).ToList();
        if (band.Count == 0) continue;
        Console.WriteLine($"y {y:F2}: x {band.Min(p => p.X):F3}..{band.Max(p => p.X):F3}  z {band.Min(p => p.Z):F3}..{band.Max(p => p.Z):F3}  n {band.Count}");
    }
    foreach (string b in new[] { "upper_arm.L", "forearm.L", "hand.L", "thigh.L", "shin.L", "foot.L", "neck", "head" })
    {
        int k = u.Rig[b];
        var mine = Enumerable.Range(0, pts.Count).Where(i => u.Mesh.J[i].A == k && u.Mesh.W[i].X > 0.6f).Select(i => pts[i]).ToList();
        Vector3 a = u.Rig.Head[k], c = u.Rig.Tail[k];
        float R(Vector3 p) { Vector3 ab = c - a; float t = Math.Clamp(Vector3.Dot(p - a, ab) / ab.LengthSquared(), 0, 1); return Vector3.Distance(p, a + ab * t); }
        Console.WriteLine($"{b,-12} n {mine.Count,4}  radius avg {mine.Average(R):F3} max {mine.Max(R):F3}  extent x {mine.Min(p=>p.X):F3}..{mine.Max(p=>p.X):F3} y {mine.Min(p=>p.Y):F3}..{mine.Max(p=>p.Y):F3} z {mine.Min(p=>p.Z):F3}..{mine.Max(p=>p.Z):F3}");
    }
    return;
}
if (args[3] == "clips")
{
    foreach (string path in args.Skip(4))
    {
        var model = SharpGLTF.Schema2.ModelRoot.Load(path);
        float top = MeshProto.Points(MeshProto.Load(path, "-", 0)).Max(p => p.Y);
        Console.WriteLine($"{Path.GetFileNameWithoutExtension(path)} h={top:F2}: " + string.Join(", ", model.LogicalAnimations.Select(a => $"{a.Name.Split('|').Last()} {a.Duration:F2}")));
    }
    return;
}
if (args[3] == "swatches")
{
    foreach (var g in MeshProto.Load(MeshSpec.Parse(args[4])).GroupBy(t => t.Swatch).OrderByDescending(g => g.Count()))
        Console.WriteLine($"#{g.Key.R:x2}{g.Key.G:x2}{g.Key.B:x2} {g.Count()}");
    return;
}
int cols = int.Parse(args[3]);
var t2 = args.Skip(4).Select(id => UnitPortraitRenderer.RenderPortrait(id, size).Upscale(scale)).ToList();
File.WriteAllBytes(outFile, PngEncoder.Encode(ContactSheet.Build(t2, Math.Min(cols, t2.Count))));
