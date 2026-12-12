using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.Board.Standees.Motion;

/// <summary>Which way a standee faces along the board: right or left, as the player looks at it.</summary>
internal readonly record struct StandeeFacing
{
    private StandeeFacing(bool right)
    {
        FacesRight = right;
    }

    public static StandeeFacing Right { get; } = new(true);

    public static StandeeFacing Left { get; } = new(false);

    public bool FacesRight { get; }

    /// <summary>The level unit vector the standee faces.</summary>
    public Vector3 Direction => FacesRight ? Vector3.Right : Vector3.Left;

    /// <summary>The way a unit of <paramref name="faction"/> faces as it is placed: across the board, toward its foes.</summary>
    public static StandeeFacing Of(Faction faction) => faction switch
    {
        Faction.Player => Right,
        Faction.Enemy => Left,
        _ => throw new ArgumentOutOfRangeException(nameof(faction), faction, "Only a player's or an enemy's unit has a standee."),
    };
}
