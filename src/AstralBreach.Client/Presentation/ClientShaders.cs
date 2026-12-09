using Godot;

namespace AstralBreach.Client.Presentation;

/// <summary>
/// The <c>.gdshader</c> files the game bundles, each loaded once, the first time it is used. A shader the files
/// don't have throws.
/// </summary>
public static class ClientShaders
{
    private static readonly Lazy<Shader> CardArtBannerShader = Bundled("card_art_banner");
    private static readonly Lazy<Shader> MapMedallionClipShader = Bundled("map_medallion_clip");
    private static readonly Lazy<Shader> MapFolioSurfaceShader = Bundled("map_folio_surface");
    private static readonly Lazy<Shader> TokenStandeeShader = Bundled("token_standee");
    private static readonly Lazy<Shader> AstralSkyShader = Bundled("astral_sky");
    private static readonly Lazy<Shader> HexTileShader = Bundled("hex_tile");
    private static readonly Lazy<Shader> VfxSlashArcShader = Bundled("vfx_slash_arc");
    private static readonly Lazy<Shader> VfxEnergyBeamShader = Bundled("vfx_energy_beam");
    private static readonly Lazy<Shader> VfxImpactBurstShader = Bundled("vfx_impact_burst");
    private static readonly Lazy<Shader> CosmeticMantleShader = Bundled("cosmetic_mantle");
    private static readonly Lazy<Shader> CosmeticAuraSigilShader = Bundled("cosmetic_aura_sigil");
    private static readonly Lazy<Shader> CosmeticBadgeShader = Bundled("cosmetic_badge");
    private static readonly Lazy<Shader> CosmeticPortraitFrameShader = Bundled("cosmetic_portrait_frame");
    private static readonly Lazy<Shader> VoidPortalShader = Bundled("void_portal");

    public static Shader CardArtBanner => CardArtBannerShader.Value;
    public static Shader MapMedallionClip => MapMedallionClipShader.Value;
    public static Shader MapFolioSurface => MapFolioSurfaceShader.Value;
    public static Shader TokenStandee => TokenStandeeShader.Value;
    public static Shader AstralSky => AstralSkyShader.Value;
    public static Shader HexTile => HexTileShader.Value;
    public static Shader VfxSlashArc => VfxSlashArcShader.Value;
    public static Shader VfxEnergyBeam => VfxEnergyBeamShader.Value;
    public static Shader VfxImpactBurst => VfxImpactBurstShader.Value;
    public static Shader CosmeticMantle => CosmeticMantleShader.Value;
    public static Shader CosmeticAuraSigil => CosmeticAuraSigilShader.Value;
    public static Shader CosmeticBadge => CosmeticBadgeShader.Value;
    public static Shader CosmeticPortraitFrame => CosmeticPortraitFrameShader.Value;
    public static Shader VoidPortal => VoidPortalShader.Value;

    private static Lazy<Shader> Bundled(string name) =>
        new(() => BundledFiles.LoadShader($"res://Shaders/{name}.gdshader"));
}
