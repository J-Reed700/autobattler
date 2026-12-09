using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Lighting;

/// <summary>An act's look on the board: its sky, its key and rim lights, and the runes of the monoliths on each side.</summary>
internal sealed record ActTheme(
    SkyPalette Sky,
    Color KeyLight,
    Color PlayerRim,
    Color EnemyRim,
    Color LeftRunes,
    Color RightRunes)
{
    /// <summary>Act 1: Astral Perimeter.</summary>
    public static readonly ActTheme AstralPerimeter = new(
        new SkyPalette(BoardPalette.PerimeterSkyIndigo, BoardPalette.PerimeterSkyViolet, BoardPalette.PerimeterSkyCyan),
        BoardPalette.StarlightKey,
        AstralPalette.PlayerAccent,
        BoardPalette.EnemyCrimsonRim,
        AstralPalette.PlayerAccent,
        AstralPalette.FluxViolet);

    /// <summary>Act 2: Sunken Forge-Spire.</summary>
    public static readonly ActTheme SunkenForgeSpire = new(
        new SkyPalette(BoardPalette.ForgeSpireSkyIndigo, BoardPalette.ForgeSpireSkyViolet, BoardPalette.ForgeSpireSkyCyan),
        BoardPalette.ForgeSpireKey,
        BoardPalette.ForgeSpirePlayerRim,
        BoardPalette.ForgeSpireEnemyRim,
        BoardPalette.ForgeSpireLeftRunes,
        BoardPalette.ForgeSpireRightRunes);

    /// <summary>Act 3: Singularity Sanctum.</summary>
    public static readonly ActTheme SingularitySanctum = new(
        new SkyPalette(BoardPalette.SanctumSkyIndigo, BoardPalette.SanctumSkyViolet, BoardPalette.SanctumSkyCyan),
        BoardPalette.SanctumKey,
        BoardPalette.SanctumPlayerRim,
        BoardPalette.SanctumEnemyRim,
        BoardPalette.SanctumLeftRunes,
        BoardPalette.SanctumRightRunes);

    /// <summary>Act 4: Mythic Breach.</summary>
    public static readonly ActTheme MythicBreach = new(
        new SkyPalette(BoardPalette.MythicSkyIndigo, BoardPalette.MythicSkyViolet, BoardPalette.MythicSkyCyan),
        BoardPalette.MythicKey,
        BoardPalette.MythicPlayerRim,
        BoardPalette.MythicEnemyRim,
        BoardPalette.MythicLeftRunes,
        BoardPalette.MythicRightRunes);

    /// <summary>Act 5: The Void Dimension.</summary>
    public static readonly ActTheme VoidDimension = new(
        new SkyPalette(BoardPalette.VoidSkyIndigo, BoardPalette.VoidSkyViolet, BoardPalette.VoidSkyMagenta),
        BoardPalette.VoidKey,
        BoardPalette.VoidPlayerRim,
        BoardPalette.VoidEnemyRim,
        BoardPalette.VoidLeftRunes,
        BoardPalette.VoidRightRunes);

    /// <summary>The theme of act <paramref name="actNumber"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not an act of a run.</exception>
    public static ActTheme For(int actNumber) => actNumber switch
    {
        1 => AstralPerimeter,
        2 => SunkenForgeSpire,
        3 => SingularitySanctum,
        4 => MythicBreach,
        5 => VoidDimension,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, "No act of a run has this number.")
    };
}
