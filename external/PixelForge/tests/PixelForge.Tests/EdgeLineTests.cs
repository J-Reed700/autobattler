using System.Numerics;
using PixelForge.Passes;
using PixelForge.Rendering;
using PixelForge.Sdf;
using PixelForge.Shading;

namespace PixelForge.Tests;

/// <summary>Regression: a large floor seen at a grazing angle must shade as surface, not collapse into line work.</summary>
public sealed class EdgeLineTests
{
    [Fact]
    public void GrazingFloorIsNotLinework()
    {
        SdfModel floor = new ModelBuilder().Add(new RoundBoxShape(new Vector3(3f, 0.05f, 3f), 0f), Vector3.Zero, MaterialSlot.Stone).Build();
        var camera = new OrthoCamera(Vector3.Zero, 20f, 12f, 0.05f, 32, 32);
        GBuffer buffer = new Raymarcher(floor, MarchSettings.Standard, Vector3.UnitY).Render(camera);
        var tones = new ToneMap(32, 32);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                tones[x, y] = buffer[x, y].Hit ? new ToneTexel(ToneKind.Surface, MaterialSlot.Stone, 3) : default;
            }
        }

        EdgeLinePass.Standard(camera.PixelWorldSize).Apply(buffer, tones);
        int lines = Enumerable.Range(0, 32 * 32).Count(i => tones[i % 32, i / 32].Kind == ToneKind.InnerLine);
        Assert.Equal(0, lines);
    }

    [Fact]
    public void RotationSurvivesWithExpressions()
    {
        var part = new SdfPart(new SphereShape(1f), Vector3.Zero, Quaternion.Identity, MaterialSlot.Armor);
        SdfPart turned = part with { Rotation = Rotations.AboutY(90f) };
        Assert.Equal(1f, turned.ToLocal(new Vector3(1f, 0f, 0f)).Z, 3);
    }

    [Fact]
    public void DistinctGroupIdsEmitInteriorSeamLineOnFartherPart()
    {
        var builder = new ModelBuilder();
        var s = new PixelForge.Rigging.SculptBuilder(builder);
        s.SubGroup(g => g.RoundBox(new Vector3(0f, 0f, -0.15f), new Vector3(0.8f, 0.8f, 0.1f), 0.02f, MaterialSlot.Armor))
         .SubGroup(g => g.RoundBox(new Vector3(0f, 0f, 0.10f), new Vector3(0.3f, 0.3f, 0.1f), 0.02f, MaterialSlot.Armor));
        SdfModel model = builder.Build();
        var camera = new OrthoCamera(Vector3.Zero, 0f, 0f, 0.04f, 48, 48);
        GBuffer buffer = new Raymarcher(model, MarchSettings.Standard, Vector3.UnitZ).Render(camera);
        var tones = new ToneMap(48, 48);
        for (int y = 0; y < 48; y++)
        {
            for (int x = 0; x < 48; x++)
            {
                tones[x, y] = buffer[x, y].Hit ? new ToneTexel(ToneKind.Surface, MaterialSlot.Armor, 3) : default;
            }
        }

        EdgeLinePass.Standard(camera.PixelWorldSize).Apply(buffer, tones);
        int innerLines = Enumerable.Range(0, 48 * 48).Count(i => tones[i % 48, i / 48].Kind == ToneKind.InnerLine);
        Assert.True(innerLines > 10);
    }
}
