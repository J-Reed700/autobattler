using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The <c>.gdshader</c> files the game bundles, each loaded once, the first time it is used. A shader the files
/// don't have is null.
/// </summary>
public static class ClientShaders
{
    private static readonly Lazy<Shader?> GlassSheenShader = Bundled("ui_glass_sheen");
    private static readonly Lazy<Shader?> CardArtBannerShader = Bundled("card_art_banner");
    private static readonly Lazy<Shader?> MapMedallionClipShader = Bundled("map_medallion_clip");
    private static readonly Lazy<Shader?> MapFolioSurfaceShader = Bundled("map_folio_surface");
    private static readonly Lazy<Shader?> TokenStandeeShader = Bundled("token_standee");
    private static readonly Lazy<Shader?> AstralSkyShader = Bundled("astral_sky");
    private static readonly Lazy<Shader?> HexTileShader = Bundled("hex_tile");
    private static readonly Lazy<Shader?> VfxSlashArcShader = Bundled("vfx_slash_arc");
    private static readonly Lazy<Shader?> VfxEnergyBeamShader = Bundled("vfx_energy_beam");
    private static readonly Lazy<Shader?> VfxImpactBurstShader = Bundled("vfx_impact_burst");

    public static Shader? GlassSheen => GlassSheenShader.Value;
    public static Shader? CardArtBanner => CardArtBannerShader.Value;
    public static Shader? MapMedallionClip => MapMedallionClipShader.Value;
    public static Shader? MapFolioSurface => MapFolioSurfaceShader.Value;
    public static Shader? TokenStandee => TokenStandeeShader.Value;
    public static Shader? AstralSky => AstralSkyShader.Value;
    public static Shader? HexTile => HexTileShader.Value;
    public static Shader? VfxSlashArc => VfxSlashArcShader.Value;
    public static Shader? VfxEnergyBeam => VfxEnergyBeamShader.Value;
    public static Shader? VfxImpactBurst => VfxImpactBurstShader.Value;

    private static Lazy<Shader?> Bundled(string name) =>
        new(() => BundledFiles.LoadShader($"res://Shaders/{name}.gdshader"));
}
