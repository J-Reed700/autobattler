using System.Reflection;

namespace PixelForge.Studio.Server.Export;

/// <summary>Single canonical layout of every PNG artifact emitted per unit in a Godot asset export.</summary>
public static class GodotPackLayout
{
    /// <summary>Ordered list of all seven PNG outputs per UnitForge unit.</summary>
    public static IReadOnlyList<GodotPackOutput> Outputs { get; } =
    [
        new("StandardToken", "standard", "_standard.png"),
        new("EliteToken", "elite", "_elite.png"),
        new("ChampionToken", "champion", "_champion.png"),
        new("StandardCutout", "cutout_standard", "_cutout_standard.png"),
        new("EliteCutout", "cutout_elite", "_cutout_elite.png"),
        new("ChampionCutout", "cutout_champion", "_cutout_champion.png"),
        new("WideStrip", "strip", "_strip.png"),
    ];

    /// <summary>Returns the canonical filename for <paramref name="unitId"/> and <paramref name="output"/>.</summary>
    public static string FileNameFor(string unitId, GodotPackOutput output)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(unitId);
        ArgumentNullException.ThrowIfNull(output);
        return $"{unitId}{output.FileSuffix}";
    }

    /// <summary>Resolves the <c>PixelCanvas</c> instance for <paramref name="output"/> from a <c>GodotUnitPack</c>.</summary>
    public static object ResolveCanvas(object pack, GodotPackOutput output)
    {
        ArgumentNullException.ThrowIfNull(pack);
        ArgumentNullException.ThrowIfNull(output);

        PropertyInfo canvasProp = pack.GetType().GetProperty(output.CanvasProperty)
            ?? throw new MissingMemberException(pack.GetType().FullName, output.CanvasProperty);
        return canvasProp.GetValue(pack)
            ?? throw new InvalidOperationException($"{pack.GetType().Name}.{output.CanvasProperty} was null.");
    }
}
