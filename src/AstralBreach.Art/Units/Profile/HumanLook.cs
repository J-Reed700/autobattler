using System.Collections.Immutable;
using PixelForge.Anatomy;
using PixelForge.Palette;

namespace AstralBreach.Art.Units.Profile;

/// <summary>
/// The personal colouring of a humanoid unit: skin, hair and how it is worn. Drawn from the unit's seed so every
/// soldier of a faction is a different person; undead and void-touched factions keep their own unnatural skin.
/// </summary>
public sealed record HumanLook(Rgb Skin, Rgb Hair, HairStyle Style, bool Beard)
{
    private static readonly ImmutableArray<Rgb> SkinTones =
        [.. new[] { "#f2c9a8", "#e3ab86", "#c98c66", "#a8704e", "#7d4f36", "#5e3a28" }.Select(Rgb.FromHex)];

    private static readonly ImmutableArray<Rgb> HairColors =
        [.. new[] { "#241a16", "#4a2e22", "#7a4a26", "#c8964e", "#e6dccb", "#8e3424", "#3a3846" }.Select(Rgb.FromHex)];

    private static readonly ImmutableArray<HairStyle> Styles =
        [HairStyle.Cropped, HairStyle.Swept, HairStyle.Flowing, HairStyle.Topknot, HairStyle.Cropped, HairStyle.Crest, HairStyle.Bald];

    public static HumanLook For(UnitArtProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        uint seed = profile.Seed;
        Rgb skin = profile.Faction switch
        {
            UnitFaction.Ossuary => Rgb.FromHex("#a9b394"),
            UnitFaction.Void => Rgb.FromHex("#b9a6c9"),
            UnitFaction.Neutral
            or UnitFaction.Aegis
            or UnitFaction.Chrono
            or UnitFaction.Forge
            or UnitFaction.Eclipse
            or UnitFaction.Kinetic => Pick(SkinTones, seed, 11),
            _ => throw new ArgumentOutOfRangeException(nameof(profile), profile.Faction, "Unsupported unit faction."),
        };
        return new HumanLook(skin, Pick(HairColors, seed, 12), Pick(Styles, seed, 13), StableHash.Unit(seed, 14) < 0.3f);
    }

    private static T Pick<T>(ImmutableArray<T> options, uint seed, int channel) => options[(int)(StableHash.Of(seed, channel) % (uint)options.Length)];
}
