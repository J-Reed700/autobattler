using System.Collections.Frozen;
using System.Numerics;
using AstralBreach.Art.Backdrops.Vistas;
using AstralBreach.Art.Units.Profile;
using PixelForge.Celestial;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Scenery;
using PixelForge.Shading;
using PixelForge.Sky;

namespace AstralBreach.Art.Backdrops;

/// <summary>
/// Backdrop key in, layered 16:9 pixel-art vista out. The sky is painted in 2D; the celestial body, the far
/// skyline and the foreground are SDF scenes raymarched through the same cel pipeline as the units, so a
/// backdrop and the portraits in front of it share one lighting model and one palette language.
/// </summary>
public static class BackdropRenderer
{
    public const int NativeWidth = 320;
    public const int NativeHeight = 180;

    /// <summary>One world unit is ten pixels: the frame spans x in [-16, 16].</summary>
    private const float PixelWorldSize = 0.1f;
    private const float CameraPitch = 12f;
    private const int HorizonRow = 120;
    private static readonly Vector3 CameraTarget = new(0f, 5.5f, 0f);

    private static readonly FrozenDictionary<string, VistaRecipe> Recipes =
        new Dictionary<string, VistaRecipe>(StringComparer.Ordinal)
        {
            ["bg_title_citadel"] = new(BackdropKind.Citadel, UnitFaction.Aegis, new(CelestialKind.RingedPlanet, 0.22f, 0.25f, 88), 11u),
            ["bg_act_map"] = new(BackdropKind.Breach, UnitFaction.Void, new(CelestialKind.Rift, 0.5f, 0.34f, 132), 23u),
            ["bg_astral_breach"] = new(BackdropKind.Breach, UnitFaction.Kinetic, new(CelestialKind.Rift, 0.5f, 0.32f, 122), 29u),
            ["bg_act2_forge_spire"] = new(BackdropKind.ForgeSpire, UnitFaction.Forge, new(CelestialKind.BurningStar, 0.5f, 0.25f, 92), 37u),
            ["bg_forge_camp"] = new(BackdropKind.ForgeCamp, UnitFaction.Forge, new(CelestialKind.BurningStar, 0.5f, 0.24f, 80), 41u),
            ["bg_act3_singularity"] = new(BackdropKind.Singularity, UnitFaction.Eclipse, new(CelestialKind.BlackHole, 0.5f, 0.3f, 150), 53u),
            ["bg_act4_mythic_breach"] = new(BackdropKind.Breach, UnitFaction.Ossuary, new(CelestialKind.Eclipse, 0.5f, 0.28f, 156), 79u),
            ["bg_act5_void_dimension"] = new(BackdropKind.Singularity, UnitFaction.Void, new(CelestialKind.Rift, 0.5f, 0.30f, 162), 97u),
            ["bg_void_market"] = new(BackdropKind.Market, UnitFaction.Chrono, new(CelestialKind.TwinMoons, 0.5f, 0.24f, 84), 61u),
            ["bg_anomaly_shrine"] = new(BackdropKind.Shrine, UnitFaction.Ossuary, new(CelestialKind.Eclipse, 0.5f, 0.3f, 70), 67u),
        }.ToFrozenDictionary(StringComparer.Ordinal);

    public static IEnumerable<string> KnownKeys => Recipes.Keys;

    public static bool IsKnown(string key) => Recipes.ContainsKey(key);

    public static PixelBackdrop Render(string key)
    {
        if (!Recipes.TryGetValue(key, out VistaRecipe? recipe))
        {
            throw new KeyNotFoundException($"No backdrop is defined for '{key}'.");
        }

        FactionLook look = FactionLook.For(recipe.Look);
        ScenePalette palette = UnitPaletteFactory.Create(look);
        LightRig light = LightRig.Portrait(look.Energy);
        SkyTheme theme = SkyTheme.Create(look.Backdrop, look.Energy);
        VistaScene scene = VistaModels.Build(recipe.Kind);
        var camera = new OrthoCamera(CameraTarget, 0f, CameraPitch, PixelWorldSize, NativeWidth, NativeHeight);
        (PixelCanvas far, ToneMap farTones) = SpriteRenderer.RenderWithTones(scene.Far, camera, palette, light);
        AtmospherePass.Apply(far, farTones, palette, new HazeSettings(theme.Haze, TopAmount: 0.3f, HorizonAmount: 0.85f, HorizonRow, EmissiveScale: 0.22f));
        PixelCanvas near = SpriteRenderer.Render(scene.Near, camera, palette, light);
        return new PixelBackdrop(PaintSky(recipe, theme, palette, light), far, near);
    }

    private static PixelCanvas PaintSky(VistaRecipe recipe, SkyTheme theme, ScenePalette palette, LightRig light)
    {
        CelestialPlacement placement = recipe.Celestial;
        var centre = new Vector2(placement.CenterX * NativeWidth, placement.CenterY * NativeHeight);
        PixelCanvas sky = SkyPainter.Paint(NativeWidth, NativeHeight, theme, new SkyGlow(centre, placement.Size * 0.8f), recipe.Seed);
        PixelCanvas body = CelestialRenderer.Render(placement.Kind, placement.Size, palette, light);
        sky.Blit(body, (int)centre.X - (placement.Size / 2), (int)centre.Y - (placement.Size / 2));
        return sky;
    }
}
