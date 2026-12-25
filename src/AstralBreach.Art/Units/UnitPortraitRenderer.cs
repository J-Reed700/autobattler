using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Sdf;

namespace AstralBreach.Art.Units;

/// <summary>The public entry point for unit art: unit id in, pixel-art portrait (or bare sprite) out.</summary>
public static class UnitPortraitRenderer
{
    public const int NativeSize = 128;
    public const int StripWidth = 320;
    public const int StripHeight = 50;
    private static readonly FrameMargins Margins = new(Left: 6, Top: 6, Right: 6, Bottom: 6);

    /// <summary>The figure stands in the middle of a wide strip; the open sides are what narrower banners crop away.</summary>
    private static readonly FrameMargins StripMargins = new(Left: 134, Top: 5, Right: 134, Bottom: 7);

    public static PixelCanvas RenderSprite(string unitDefId, int size = NativeSize)
    {
        (UnitArtProfile profile, UnitArtRecipe recipe, FactionLook look) = Resolve(unitDefId);
        return Render(profile, recipe, look, size, size, Margins);
    }

    /// <summary>The whole figure on a wide starfield, for banners far wider than a square portrait can fill.</summary>
    public static PixelCanvas RenderStrip(string unitDefId)
    {
        (UnitArtProfile profile, UnitArtRecipe recipe, FactionLook look) = Resolve(unitDefId);
        return BannerComposer.Compose(Render(profile, recipe, look, StripWidth, StripHeight, StripMargins), look.Backdrop, look.Energy);
    }

    private static (UnitArtProfile Profile, UnitArtRecipe Recipe, FactionLook Look) Resolve(string unitDefId)
    {
        UnitArtProfile profile = UnitProfileResolver.Resolve(unitDefId);
        return (profile, UnitArtCatalog.For(unitDefId, profile), FactionLook.For(profile.Faction));
    }

    private static PixelCanvas Render(UnitArtProfile profile, UnitArtRecipe recipe, FactionLook look, int width, int height, FrameMargins margins)
    {
        UnitModelAssembly assembly = UnitModelFactory.BuildDetailed(profile, recipe);
        return SpriteRenderer.Render(
            assembly.Model,
            Frame(assembly.Model, recipe.Camera, width, height, margins),
            UnitPaletteFactory.Create(look, HumanLook.For(profile), recipe.AccentHueShift),
            UnitArtCatalog.ToLightRig(recipe.Light, look.Energy),
            new SpriteRenderOptions(MarchSettings.Standard, assembly.Stamps));
    }

    /// <summary>The camera that frames a unit's native sprite; tests read its scale to hold every figure to a readable size.</summary>
    public static OrthoCamera SpriteCamera(string unitDefId)
    {
        (UnitArtProfile profile, UnitArtRecipe recipe, _) = Resolve(unitDefId);
        UnitModelAssembly assembly = UnitModelFactory.BuildDetailed(profile, recipe);
        return Frame(assembly.Model, recipe.Camera, NativeSize, NativeSize, Margins);
    }

    private static OrthoCamera Frame(SdfModel model, CameraAngle angle, int width, int height, FrameMargins margins) =>
        CameraFraming.Fit(model, angle, width, height, margins);

    public static PixelCanvas RenderPortrait(string unitDefId, int size = NativeSize)
    {
        (UnitArtProfile profile, UnitArtRecipe recipe, FactionLook look) = Resolve(unitDefId);
        return PortraitComposer.Compose(Render(profile, recipe, look, size, size, Margins), look.Backdrop, look.Energy, recipe.Backdrop, groundShadow: true);
    }
}
