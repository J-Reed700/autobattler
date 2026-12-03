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
        LadderRowType = harnessAssembly.GetType("LadderRow", throwOnError: true)!;
        MeshProtoType = harnessAssembly.GetType("MeshProto", throwOnError: true)!;
        FaceAlignType = harnessAssembly.GetType("FaceAlign", throwOnError: true)!;
        FacePassType = harnessAssembly.GetType("FacePass", throwOnError: true)!;
        PixelCanvasType = PixelForgeAssembly.GetType("PixelForge.Imaging.PixelCanvas", throwOnError: true)!;
        ToneMapType = PixelForgeAssembly.GetType("PixelForge.Shading.ToneMap", throwOnError: true)!;
        ToneTexelType = PixelForgeAssembly.GetType("PixelForge.Shading.ToneTexel", throwOnError: true)!;
        ToneKindType = PixelForgeAssembly.GetType("PixelForge.Shading.ToneKind", throwOnError: true)!;
        MaterialSlotType = PixelForgeAssembly.GetType("PixelForge.Sdf.MaterialSlot", throwOnError: true)!;
        GBufferType = PixelForgeAssembly.GetType("PixelForge.Rendering.GBuffer", throwOnError: true)!;
        OrthoCameraType = PixelForgeAssembly.GetType("PixelForge.Rendering.OrthoCamera", throwOnError: true)!;
        LightRigType = PixelForgeAssembly.GetType("PixelForge.Shading.LightRig", throwOnError: true)!;
        RgbType = PixelForgeAssembly.GetType("PixelForge.Palette.Rgb", throwOnError: true)!;
        CelShaderType = PixelForgeAssembly.GetType("PixelForge.Shading.CelShader", throwOnError: true)!;
        EdgeLinePassType = PixelForgeAssembly.GetType("PixelForge.Passes.EdgeLinePass", throwOnError: true)!;
        OrphanCleanupPassType = PixelForgeAssembly.GetType("PixelForge.Passes.OrphanCleanupPass", throwOnError: true)!;
        LineThinningPassType = PixelForgeAssembly.GetType("PixelForge.Passes.LineThinningPass", throwOnError: true)!;
        OutlinePassType = PixelForgeAssembly.GetType("PixelForge.Passes.OutlinePass", throwOnError: true)!;
        GlowPassType = PixelForgeAssembly.GetType("PixelForge.Passes.GlowPass", throwOnError: true)!;
        ToneResolverType = PixelForgeAssembly.GetType("PixelForge.Passes.ToneResolver", throwOnError: true)!;
        PortraitComposerType = PixelForgeAssembly.GetType("PixelForge.Composition.PortraitComposer", throwOnError: true)!;
        MapEmblemRendererType = ArtAssembly.GetType("AstralBreach.Art.Props.Emblems.MapEmblemRenderer", throwOnError: true)!;
        CardArtRendererType = ArtAssembly.GetType("AstralBreach.Art.Props.Banners.CardArtRenderer", throwOnError: true)!;
        CardArtFormatType = ArtAssembly.GetType("AstralBreach.Art.Props.Banners.CardArtFormat", throwOnError: true)!;
        BackdropRendererType = ArtAssembly.GetType("AstralBreach.Art.Backdrops.BackdropRenderer", throwOnError: true)!;
        ShadowMapType = harnessAssembly.GetType("ShadowMap", throwOnError: true)!;
        MeshRasterType = harnessAssembly.GetType("MeshRaster", throwOnError: true)!;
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

    /// <summary><c>LadderRow</c> type in <c>Harness.dll</c>.</summary>
    public Type LadderRowType { get; }

    /// <summary><c>MeshProto</c> type in <c>Harness.dll</c>.</summary>
    public Type MeshProtoType { get; }

    /// <summary><c>FaceAlign</c> type in <c>Harness.dll</c>.</summary>
    public Type FaceAlignType { get; }

    /// <summary><c>FacePass</c> type in <c>Harness.dll</c>.</summary>
    public Type FacePassType { get; }

    /// <summary><c>PixelForge.Imaging.PixelCanvas</c>.</summary>
    public Type PixelCanvasType { get; }

    /// <summary><c>PixelForge.Shading.ToneMap</c>.</summary>
    public Type ToneMapType { get; }

    /// <summary><c>PixelForge.Shading.ToneTexel</c>.</summary>
    public Type ToneTexelType { get; }

    /// <summary><c>PixelForge.Shading.ToneKind</c>.</summary>
    public Type ToneKindType { get; }

    /// <summary><c>PixelForge.Sdf.MaterialSlot</c>.</summary>
    public Type MaterialSlotType { get; }

    /// <summary><c>PixelForge.Rendering.GBuffer</c>.</summary>
    public Type GBufferType { get; }

    /// <summary><c>PixelForge.Rendering.OrthoCamera</c>.</summary>
    public Type OrthoCameraType { get; }

    /// <summary><c>PixelForge.Shading.LightRig</c>.</summary>
    public Type LightRigType { get; }

    /// <summary><c>PixelForge.Palette.Rgb</c>.</summary>
    public Type RgbType { get; }

    /// <summary><c>PixelForge.Shading.CelShader</c>.</summary>
    public Type CelShaderType { get; }

    /// <summary><c>PixelForge.Passes.EdgeLinePass</c>.</summary>
    public Type EdgeLinePassType { get; }

    /// <summary><c>PixelForge.Passes.OrphanCleanupPass</c>.</summary>
    public Type OrphanCleanupPassType { get; }

    /// <summary><c>PixelForge.Passes.LineThinningPass</c>.</summary>
    public Type LineThinningPassType { get; }

    /// <summary><c>PixelForge.Passes.OutlinePass</c>.</summary>
    public Type OutlinePassType { get; }

    /// <summary><c>PixelForge.Passes.GlowPass</c>.</summary>
    public Type GlowPassType { get; }

    /// <summary><c>PixelForge.Passes.ToneResolver</c>.</summary>
    public Type ToneResolverType { get; }

    /// <summary><c>PixelForge.Composition.PortraitComposer</c>.</summary>
    public Type PortraitComposerType { get; }

    /// <summary><c>AstralBreach.Art.Props.Emblems.MapEmblemRenderer</c>.</summary>
    public Type MapEmblemRendererType { get; }

    /// <summary><c>AstralBreach.Art.Props.Banners.CardArtRenderer</c>.</summary>
    public Type CardArtRendererType { get; }

    /// <summary><c>AstralBreach.Art.Props.Banners.CardArtFormat</c>.</summary>
    public Type CardArtFormatType { get; }

    /// <summary><c>AstralBreach.Art.Backdrops.BackdropRenderer</c>.</summary>
    public Type BackdropRendererType { get; }

    /// <summary><c>ShadowMap</c> type in <c>Harness.dll</c>.</summary>
    public Type ShadowMapType { get; }

    /// <summary><c>MeshRaster</c> type in <c>Harness.dll</c>.</summary>
    public Type MeshRasterType { get; }
}
