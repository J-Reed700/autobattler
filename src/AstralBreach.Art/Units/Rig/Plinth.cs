using System.Numerics;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units.Rig;

/// <summary>The hex display base every unit stands on; it also catches the unit's cast shadow.</summary>
public static class Plinth
{
    public static void Build(ModelBuilder model, float apothem, bool includeEnergyPip = true)
    {
        ArgumentNullException.ThrowIfNull(model);
        model.Add(new HexPrismShape(apothem, 0.05f), new Vector3(0f, -0.05f, 0f), Rotations.AboutY(30f), MaterialSlot.Plinth)
             .Add(new HexPrismShape(apothem * 1.07f, 0.035f), new Vector3(0f, -0.13f, 0f), Rotations.AboutY(30f), MaterialSlot.PlinthTrim);
        if (includeEnergyPip)
        {
            model.Add(new RoundBoxShape(new Vector3(apothem * 0.28f, 0.012f, 0.02f), 0.008f), new Vector3(0f, -0.13f, apothem * 1.07f), MaterialSlot.Energy);
        }
    }
}
