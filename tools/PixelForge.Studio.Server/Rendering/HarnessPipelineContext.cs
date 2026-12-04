using System.Globalization;
using System.Reflection;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>
/// Holds loaded reflection handles bound to a single collectible <see cref="HarnessLoadContext"/> instance.
/// Keeping these handles on the instance avoids static references that would pin the collectible context.
/// </summary>
public sealed class HarnessPipelineContext
{
    /// <summary>Initializes reflection handles from loaded <c>Harness</c> and <c>PixelForge</c> assemblies.</summary>
    public HarnessPipelineContext(HarnessLoadContext loadContext, Assembly harnessAssembly)
    {
        ArgumentNullException.ThrowIfNull(loadContext);
        ArgumentNullException.ThrowIfNull(harnessAssembly);
        LoadContext = loadContext;
        HarnessAssembly = harnessAssembly;
        PixelForgeAssembly = loadContext.LoadFromAssemblyName(new AssemblyName("PixelForge"));
        ArtAssembly = loadContext.LoadFromAssemblyName(new AssemblyName("AstralBreach.Art"));
        UnitForgeApiType = harnessAssembly.GetType("UnitForgeApi", throwOnError: false);
        PixelCanvasType = PixelForgeAssembly.GetType("PixelForge.Imaging.PixelCanvas", throwOnError: true)!;
        ToneKindType = PixelForgeAssembly.GetType("PixelForge.Shading.ToneKind", throwOnError: true)!;
        MaterialSlotType = PixelForgeAssembly.GetType("PixelForge.Sdf.MaterialSlot", throwOnError: true)!;
        MapEmblemRendererType = ArtAssembly.GetType("AstralBreach.Art.Props.Emblems.MapEmblemRenderer", throwOnError: true)!;
        CardArtRendererType = ArtAssembly.GetType("AstralBreach.Art.Props.Banners.CardArtRenderer", throwOnError: true)!;
        CardArtFormatType = ArtAssembly.GetType("AstralBreach.Art.Props.Banners.CardArtFormat", throwOnError: true)!;
        BackdropRendererType = ArtAssembly.GetType("AstralBreach.Art.Backdrops.BackdropRenderer", throwOnError: true)!;
        ToneKinds = ReadEnumNames(ToneKindType);
        MaterialSlots = ReadEnumNames(MaterialSlotType);
    }

    /// <summary>The collectible load context owning these types.</summary>
    public HarnessLoadContext LoadContext { get; }

    /// <summary>Loaded <c>Harness</c> assembly.</summary>
    public Assembly HarnessAssembly { get; }

    /// <summary>Loaded <c>PixelForge</c> assembly.</summary>
    public Assembly PixelForgeAssembly { get; }

    /// <summary>Loaded <c>AstralBreach.Art</c> assembly.</summary>
    public Assembly ArtAssembly { get; }

    /// <summary>Optional <c>UnitForgeApi</c> type when compiled into <c>Harness.dll</c>.</summary>
    public Type? UnitForgeApiType { get; }

    /// <summary><c>PixelForge.Imaging.PixelCanvas</c>.</summary>
    public Type PixelCanvasType { get; }

    /// <summary><c>PixelForge.Shading.ToneKind</c>.</summary>
    public Type ToneKindType { get; }

    /// <summary><c>PixelForge.Sdf.MaterialSlot</c>.</summary>
    public Type MaterialSlotType { get; }

    /// <summary><c>AstralBreach.Art.Props.Emblems.MapEmblemRenderer</c>.</summary>
    public Type MapEmblemRendererType { get; }

    /// <summary><c>AstralBreach.Art.Props.Banners.CardArtRenderer</c>.</summary>
    public Type CardArtRendererType { get; }

    /// <summary><c>AstralBreach.Art.Props.Banners.CardArtFormat</c>.</summary>
    public Type CardArtFormatType { get; }

    /// <summary><c>AstralBreach.Art.Backdrops.BackdropRenderer</c>.</summary>
    public Type BackdropRendererType { get; }

    /// <summary>Ordered <c>ToneKind</c> enum names indexed by enum value.</summary>
    public IReadOnlyList<string> ToneKinds { get; }

    /// <summary>Ordered <c>MaterialSlot</c> enum names indexed by enum value.</summary>
    public IReadOnlyList<string> MaterialSlots { get; }

    private static string[] ReadEnumNames(Type enumType)
    {
        Array values = Enum.GetValues(enumType);
        int max = 0;
        foreach (object val in values)
        {
            max = Math.Max(max, Convert.ToInt32(val, CultureInfo.InvariantCulture));
        }

        string[] names = new string[max + 1];
        Array.Fill(names, string.Empty);
        foreach (object val in values)
        {
            int idx = Convert.ToInt32(val, CultureInfo.InvariantCulture);
            if (idx >= 0)
            {
                names[idx] = val.ToString() ?? string.Empty;
            }
        }

        return names;
    }
}
