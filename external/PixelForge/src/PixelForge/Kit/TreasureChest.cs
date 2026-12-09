using System.Numerics;
using PixelForge.Sdf;

namespace PixelForge.Kit;

/// <summary>A banded strongbox with its lid cracked open on a glowing core, plus a spill of coins.</summary>
public static class TreasureChest
{
    public static void Build(ModelBuilder model, Vector3 at, float yawDegrees)
    {
        ArgumentNullException.ThrowIfNull(model);
        Quaternion turn = Rotations.AboutY(yawDegrees);
        Vector3 W(float x, float y, float z) => at + Vector3.Transform(new Vector3(x, y, z), turn);
        model.Add(new RoundBoxShape(new Vector3(0.42f, 0.2f, 0.26f), 0.03f), W(0f, 0.2f, 0f), turn, MaterialSlot.Wood)
             .Add(new RoundBoxShape(new Vector3(0.38f, 0.05f, 0.22f), 0.01f), W(0f, 0.39f, 0f), turn, MaterialSlot.Energy)
             .Add(new RoundBoxShape(new Vector3(0.43f, 0.1f, 0.27f), 0.04f), W(0f, 0.5f, -0.1f), turn * Rotations.AboutX(-28f), MaterialSlot.Wood);
        foreach (float x in new[] { -0.3f, 0f, 0.3f })
        {
            model.Add(new RoundBoxShape(new Vector3(0.035f, 0.21f, 0.275f), 0.01f), W(x, 0.2f, 0f), turn, MaterialSlot.Gold)
                 .Add(new RoundBoxShape(new Vector3(0.035f, 0.105f, 0.28f), 0.012f), W(x, 0.5f, -0.1f), turn * Rotations.AboutX(-28f), MaterialSlot.Gold);
        }

        model.Add(new RoundBoxShape(new Vector3(0.07f, 0.08f, 0.03f), 0.015f), W(0f, 0.26f, 0.27f), turn, MaterialSlot.Gold)
             .Add(new OctahedronShape(new Vector3(0.09f, 0.16f, 0.09f)), W(0.05f, 0.52f, 0.02f), turn, MaterialSlot.Crystal);
        AddCoins(model, W);
    }

    private static void AddCoins(ModelBuilder model, Func<float, float, float, Vector3> world)
    {
        var coin = new CylinderShape(0.07f, 0.012f, 0.006f);
        model.Add(coin, world(0.36f, 0.012f, 0.4f), MaterialSlot.Gold)
             .Add(coin, world(0.38f, 0.036f, 0.38f), Rotations.AboutZ(8f), MaterialSlot.Gold)
             .Add(coin, world(0.52f, 0.012f, 0.24f), MaterialSlot.Gold)
             .Add(coin, world(-0.5f, 0.05f, 0.34f), Rotations.AboutX(70f), MaterialSlot.Gold);
    }
}
