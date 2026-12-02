using System.Collections.Frozen;
using AstralBreach.Art.Units.Profile;
using PixelForge.Composition;
using PixelForge.Imaging;
using PixelForge.Rendering;
using PixelForge.Shading;

namespace AstralBreach.Art.Props.Emblems;

/// <summary>Map icon key in, pixel-art medallion out: the node's 3D emblem on a dithered coin face.</summary>
public static class MapEmblemRenderer
{
    public const int NativeSize = 64;
    private static readonly FrameMargins Margins = FrameMargins.Uniform(6);
    private static readonly CameraAngle FrontAngle = new(0f, 16f);
    private static readonly CameraAngle VaultAngle = new(26.565f, 18f);

    private static readonly FrozenDictionary<string, (MapEmblemKind Kind, UnitFaction Look)> Keys =
        new Dictionary<string, (MapEmblemKind, UnitFaction)>(StringComparer.Ordinal)
        {
            ["map_icon_skirmish"] = (MapEmblemKind.Skirmish, UnitFaction.Aegis),
            ["map_icon_elite"] = (MapEmblemKind.Elite, UnitFaction.Void),
            ["map_icon_forge"] = (MapEmblemKind.Forge, UnitFaction.Forge),
            ["map_icon_market"] = (MapEmblemKind.Market, UnitFaction.Chrono),
            ["map_icon_shrine"] = (MapEmblemKind.Shrine, UnitFaction.Eclipse),
            ["map_icon_vault"] = (MapEmblemKind.Vault, UnitFaction.Kinetic),
            ["map_icon_armory"] = (MapEmblemKind.Armory, UnitFaction.Neutral),
        }.ToFrozenDictionary(StringComparer.Ordinal);

    /// <summary>Every key this renderer draws; unknown keys fall back to the elite emblem.</summary>
    public static IEnumerable<string> KnownKeys => Keys.Keys;

    public static PixelCanvas Render(string iconKey, int size = NativeSize)
    {
        (MapEmblemKind kind, UnitFaction faction) = Keys.GetValueOrDefault(iconKey, (MapEmblemKind.Elite, UnitFaction.Void));
        FactionLook look = FactionLook.For(faction);
        var model = MapEmblemModels.Build(kind);
        CameraAngle angle = kind == MapEmblemKind.Vault ? VaultAngle : FrontAngle;
        OrthoCamera camera = CameraFraming.Fit(model, angle, size, size, Margins);
        PixelCanvas sprite = SpriteRenderer.Render(model, camera, UnitPaletteFactory.Create(look), LightRig.Portrait(look.Energy));
        return PortraitComposer.Compose(sprite, look.Backdrop, look.Energy);
    }
}
