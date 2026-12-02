using System.Collections;
using System.Numerics;
using System.Reflection;
using PixelForge.Studio.Server.PixelOverrides;

namespace PixelForge.Studio.Server.Rendering;

/// <summary>Applies live procedural <see cref="PfoProceduralTweaks"/> (light mood and palette overrides) to PixelForge objects.</summary>
public sealed class ProceduralTweaksApplier
{
    /// <summary>Creates a <c>LightRig</c> matching <paramref name="tweaks"/> (defaults to <c>Portrait</c>).</summary>
    public object CreateLightRig(HarnessPipelineContext ctx, PfoProceduralTweaks? tweaks)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        object rim = ctx.RgbType.GetMethod("FromHex")!.Invoke(null, ["#d9cfc2"])!;
        string mood = (tweaks?.LightMood ?? "Portrait").Trim();

        if (string.Equals(mood, "Dramatic", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(mood, "DramaticRim", StringComparison.OrdinalIgnoreCase))
        {
            return ctx.LightRigType.GetMethod("DramaticRim")!.Invoke(null, [rim])!;
        }

        if (string.Equals(mood, "Flat", StringComparison.OrdinalIgnoreCase))
        {
            return Activator.CreateInstance(ctx.LightRigType, [
                Vector3.Normalize(new Vector3(-0.35f, 0.85f, 0.75f)),
                Vector3.Normalize(new Vector3(0.85f, 0.35f, -0.65f)),
                rim,
                0.78f,
            ])!;
        }

        if (string.Equals(mood, "ForgeUnderlight", StringComparison.OrdinalIgnoreCase))
        {
            return ctx.LightRigType.GetMethod("ForgeUnderlight")!.Invoke(null, [rim])!;
        }

        if (string.Equals(mood, "ZenithHero", StringComparison.OrdinalIgnoreCase))
        {
            return ctx.LightRigType.GetMethod("ZenithHero")!.Invoke(null, [rim])!;
        }

        return ctx.LightRigType.GetMethod("Portrait")!.Invoke(null, [rim])!;
    }

    /// <summary>Returns a rebuilt <c>ScenePalette</c> with <paramref name="tweaks"/> palette overrides applied.</summary>
    public object ApplyPaletteOverrides(HarnessPipelineContext ctx, object scenePalette, PfoProceduralTweaks? tweaks)
    {
        ArgumentNullException.ThrowIfNull(ctx);
        ArgumentNullException.ThrowIfNull(scenePalette);
        if (tweaks is null || tweaks.PaletteOverrides.Count == 0)
        {
            return scenePalette;
        }

        Type styleType = ctx.PixelForgeAssembly.GetType("PixelForge.Shading.SurfaceStyle", throwOnError: true)!;
        Type dictType = typeof(Dictionary<,>).MakeGenericType(ctx.MaterialSlotType, styleType);
        IDictionary styles = (IDictionary)Activator.CreateInstance(dictType)!;
        CopyExistingStyles(ctx, scenePalette, styles);
        ApplyOverrides(ctx, styleType, styles, tweaks.PaletteOverrides);

        object ink = scenePalette.GetType().GetProperty("Ink")!.GetValue(scenePalette)!;
        return Activator.CreateInstance(scenePalette.GetType(), [styles, ink])!;
    }

    private static void CopyExistingStyles(HarnessPipelineContext ctx, object scenePalette, IDictionary styles)
    {
        MethodInfo tryGet = scenePalette.GetType().GetMethod("TryGet")!;
        foreach (object slot in Enum.GetValues(ctx.MaterialSlotType))
        {
            object?[] args = [slot, null];
            if ((bool)tryGet.Invoke(scenePalette, args)! && args[1] is not null)
            {
                styles[slot] = args[1]!;
            }
        }
    }

    private static void ApplyOverrides(
        HarnessPipelineContext ctx,
        Type styleType,
        IDictionary styles,
        Dictionary<string, PfoPaletteOverride> overrides)
    {
        MethodInfo fromHex = ctx.RgbType.GetMethod("FromHex")!;
        foreach ((string slotName, PfoPaletteOverride ov) in overrides)
        {
            if (!Enum.TryParse(ctx.MaterialSlotType, slotName, ignoreCase: true, out object? slot) || slot is null)
            {
                continue;
            }

            object rgb = fromHex.Invoke(null, [ov.Hex])!;
            string factoryName = (ov.Finish ?? "Satin").Trim().ToLowerInvariant() switch
            {
                "matte" => "Matte",
                "metal" => "Metal",
                "glow" => "Glow",
                _ => "Satin",
            };
            object style = styleType.GetMethod(factoryName)!.Invoke(null, [rgb])!;
            styles[slot] = style;
        }
    }
}
