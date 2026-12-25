using System.Collections.Frozen;
using System.Collections.Immutable;
using System.Numerics;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Sdf;

namespace AstralBreach.Art.Sheet;

/// <summary>Renders diagnostic GroupId, MaterialSlot, joint-overlay, and silhouette inspection views.</summary>
internal static class DebugVisualizer
{
    private static readonly ImmutableArray<Rgba32> GroupColors =
    [
        new(120, 128, 140, 255),
        new(235, 92, 92, 255),
        new(92, 200, 130, 255),
        new(92, 160, 240, 255),
        new(240, 195, 78, 255),
        new(196, 110, 235, 255),
        new(84, 215, 215, 255),
        new(245, 140, 72, 255),
        new(165, 224, 88, 255),
        new(236, 118, 185, 255),
        new(140, 135, 245, 255),
        new(220, 220, 175, 255),
    ];

    private static readonly FrozenDictionary<MaterialSlot, Rgba32> MaterialColors =
        new Dictionary<MaterialSlot, Rgba32>
        {
            [MaterialSlot.None] = GroupColors[0],
            [MaterialSlot.Armor] = GroupColors[1],
            [MaterialSlot.Plate] = GroupColors[2],
            [MaterialSlot.Trim] = GroupColors[3],
            [MaterialSlot.Cloth] = GroupColors[4],
            [MaterialSlot.Gunmetal] = GroupColors[5],
            [MaterialSlot.Bone] = GroupColors[6],
            [MaterialSlot.Hide] = GroupColors[7],
            [MaterialSlot.Energy] = GroupColors[8],
            [MaterialSlot.Crystal] = GroupColors[9],
            [MaterialSlot.Plinth] = GroupColors[10],
            [MaterialSlot.PlinthTrim] = GroupColors[11],
            [MaterialSlot.Stone] = GroupColors[0],
            [MaterialSlot.Gold] = GroupColors[1],
            [MaterialSlot.Lava] = GroupColors[2],
            [MaterialSlot.Wood] = GroupColors[3],
            [MaterialSlot.Skin] = GroupColors[4],
            [MaterialSlot.Hair] = GroupColors[5],
            [MaterialSlot.Abyss] = GroupColors[6],
        }.ToFrozenDictionary();

    public static PixelCanvas RenderGroupAndJoints(GBuffer buffer, OrthoCamera camera, ImmutableArray<Vector3> joints)
    {
        var canvas = new PixelCanvas(buffer.Width, buffer.Height);
        var bg = new Rgba32(20, 22, 30, 255);
        for (int y = 0; y < buffer.Height; y++)
        {
            for (int x = 0; x < buffer.Width; x++)
            {
                GBufferTexel tex = buffer[x, y];
                canvas[x, y] = tex.Hit ? GroupColors[Math.Abs(tex.GroupId) % GroupColors.Length] : bg;
            }
        }

        if (!joints.IsDefaultOrEmpty)
        {
            foreach (Vector3 joint in joints)
            {
                (float px, float py, _) = camera.Project(joint);
                DrawCross(canvas, (int)MathF.Round(px), (int)MathF.Round(py));
            }
        }

        return canvas;
    }

    public static PixelCanvas RenderMaterialMap(GBuffer buffer)
    {
        var canvas = new PixelCanvas(buffer.Width, buffer.Height);
        var bg = new Rgba32(20, 22, 30, 255);
        for (int y = 0; y < buffer.Height; y++)
        {
            for (int x = 0; x < buffer.Width; x++)
            {
                GBufferTexel tex = buffer[x, y];
                canvas[x, y] = tex.Hit ? MaterialColors[tex.Material] : bg;
            }
        }

        return canvas;
    }

    public static PixelCanvas RenderSilhouette(PixelCanvas sprite)
    {
        var canvas = new PixelCanvas(sprite.Width, sprite.Height);
        var ink = new Rgba32(12, 12, 18, 255);
        var paper = new Rgba32(232, 234, 240, 255);
        for (int y = 0; y < sprite.Height; y++)
        {
            for (int x = 0; x < sprite.Width; x++)
            {
                canvas[x, y] = sprite[x, y].A != 0 ? ink : paper;
            }
        }

        return canvas;
    }

    public static PixelCanvas CenterInFrame(PixelCanvas tile, int targetWidth, int targetHeight)
    {
        var canvas = new PixelCanvas(targetWidth, targetHeight);
        var bg = new Rgba32(20, 22, 30, 255);
        for (int y = 0; y < targetHeight; y++)
        {
            for (int x = 0; x < targetWidth; x++)
            {
                canvas[x, y] = bg;
            }
        }

        canvas.Blit(tile, (targetWidth - tile.Width) / 2, (targetHeight - tile.Height) / 2);
        return canvas;
    }

    private static void DrawCross(PixelCanvas canvas, int cx, int cy)
    {
        var white = new Rgba32(255, 255, 255, 255);
        var core = new Rgba32(255, 48, 48, 255);
        for (int d = -2; d <= 2; d++)
        {
            Plot(canvas, cx + d, cy, white);
            Plot(canvas, cx, cy + d, white);
        }

        Plot(canvas, cx, cy, core);
    }

    private static void Plot(PixelCanvas canvas, int x, int y, Rgba32 color)
    {
        if (x >= 0 && y >= 0 && x < canvas.Width && y < canvas.Height)
        {
            canvas[x, y] = color;
        }
    }
}
