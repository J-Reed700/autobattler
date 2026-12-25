using PixelForge.Palette;

namespace AstralBreach.Art.Units.Profile;

/// <summary>A faction's art direction: what its units are made of, what glows, and the sky behind them.</summary>
public sealed record FactionLook(BodyColors Body, Rgb Energy, Rgb Backdrop)
{
    public static FactionLook For(UnitFaction faction) => faction switch
    {
        UnitFaction.Aegis => Of("#5f86b0 #c9d3dc #d8a948 #2e4a7a #4a5262 #d9cfb8", "#5ff2ff", "#122440"),
        UnitFaction.Ossuary => Of("#8a7f72 #d8ccb0 #9b6b8e #4a3552 #4b4652 #e6dcc0", "#9cff4a", "#1c1426"),
        UnitFaction.Chrono => Of("#3f8a86 #d2c49a #e0b452 #1f4a52 #3c4a50 #c8d8cc", "#5fffd0", "#0f2a2c"),
        UnitFaction.Forge => Of("#8a5a3c #6a6460 #f0b440 #7a2e1e #3e3a3a #d0a070", "#ff8a2a", "#2a140c"),
        UnitFaction.Eclipse => Of("#5e4a8e #e8d8b0 #f0c050 #3a1e5a #3c3450 #f0d8c8", "#d47aff", "#1e1032"),
        UnitFaction.Kinetic => Of("#a8423e #c8ccd4 #ee9a3a #3a3c48 #484c58 #d8c8b8", "#ff6a3a", "#2a1014"),
        UnitFaction.Void => Of("#5c4870 #8a7a9c #d0405e #2a1e36 #3a3242 #b8a8c8", "#ff3a8a", "#160a1a"),
        UnitFaction.Neutral => Of("#6e7480 #b0aca0 #d0a048 #4a5060 #40444c #d0c0a8", "#7ac8ff", "#141a24"),
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "Unsupported unit faction."),
    };

    private static FactionLook Of(string body, string energy, string backdrop) =>
        new(BodyColors.Parse(body), Rgb.FromHex(energy), Rgb.FromHex(backdrop));
}
