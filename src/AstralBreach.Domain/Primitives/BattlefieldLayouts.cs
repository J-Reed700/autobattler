namespace AstralBreach.Domain.Primitives;

/// <summary>
/// Single source of truth for battlefield dimensions and starting-zone column bounds across all layouts.
/// </summary>
public static class BattlefieldLayouts
{
    public const int StandardColumns = 7;
    public const int StandardRows = 6;
    public const int StandardPlayerDeployColumns = 3;
    public const int StandardEnemyMinColumn = 4;

    public const int ColossalColumns = 9;
    public const int ColossalRows = 7;
    public const int ColossalPlayerDeployColumns = 4;
    public const int ColossalEnemyMinColumn = 5;

    public const int LeviathanColumns = 11;
    public const int LeviathanRows = 8;
    public const int LeviathanPlayerDeployColumns = 5;
    public const int LeviathanEnemyMinColumn = 6;

    /// <summary>Narrowest column count of any supported layout, so content-level fallback hexes lie on every board.</summary>
    public const int MinColumns = StandardColumns;

    /// <summary>Shortest row count of any supported layout, so content-level fallback hexes lie on every board.</summary>
    public const int MinRows = StandardRows;

    /// <summary>Number of columns in <paramref name="layout"/>.</summary>
    public static int Columns(BattlefieldLayout layout) => layout switch
    {
        BattlefieldLayout.Standard7x6 => StandardColumns,
        BattlefieldLayout.Colossal9x7 => ColossalColumns,
        BattlefieldLayout.Leviathan11x8 => LeviathanColumns,
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Unknown battlefield layout.")
    };

    /// <summary>Number of rows in <paramref name="layout"/>.</summary>
    public static int Rows(BattlefieldLayout layout) => layout switch
    {
        BattlefieldLayout.Standard7x6 => StandardRows,
        BattlefieldLayout.Colossal9x7 => ColossalRows,
        BattlefieldLayout.Leviathan11x8 => LeviathanRows,
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Unknown battlefield layout.")
    };

    /// <summary>Number of player starting-zone columns (0 through count - 1) in <paramref name="layout"/>.</summary>
    public static int PlayerDeployColumns(BattlefieldLayout layout) => layout switch
    {
        BattlefieldLayout.Standard7x6 => StandardPlayerDeployColumns,
        BattlefieldLayout.Colossal9x7 => ColossalPlayerDeployColumns,
        BattlefieldLayout.Leviathan11x8 => LeviathanPlayerDeployColumns,
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Unknown battlefield layout.")
    };

    /// <summary>First enemy starting-zone column in <paramref name="layout"/>.</summary>
    public static int EnemyMinColumn(BattlefieldLayout layout) => layout switch
    {
        BattlefieldLayout.Standard7x6 => StandardEnemyMinColumn,
        BattlefieldLayout.Colossal9x7 => ColossalEnemyMinColumn,
        BattlefieldLayout.Leviathan11x8 => LeviathanEnemyMinColumn,
        _ => throw new ArgumentOutOfRangeException(nameof(layout), layout, "Unknown battlefield layout.")
    };

    /// <summary>Whether offset coordinates (<paramref name="col"/>, <paramref name="row"/>) lie inside <paramref name="layout"/>.</summary>
    public static bool IsInBounds(BattlefieldLayout layout, int col, int row) =>
        col >= 0 && col < Columns(layout) && row >= 0 && row < Rows(layout);

    /// <summary>Whether every hex occupied by <paramref name="footprint"/> at <paramref name="anchor"/> lies inside <paramref name="layout"/>.</summary>
    public static bool IsFootprintInBounds(BattlefieldLayout layout, UnitFootprint footprint, HexCoord anchor)
    {
        foreach (HexCoord hex in UnitFootprints.OccupiedHexes(footprint, anchor))
        {
            (int col, int row) = hex.ToOffset();
            if (!IsInBounds(layout, col, row))
            {
                return false;
            }
        }

        return true;
    }
}
