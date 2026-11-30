namespace AstralBreach.Domain.Run.MapGeneration;

/// <summary>
/// The floors whose rooms are rolled, between the second floor's skirmishes and shrines and the pre-boss forges (the
/// vault floor among them is fixed), and the late act among them.
/// </summary>
internal static class RolledFloors
{
    public const int First = FloorRoleConstraintRule.SkirmishOrShrineFloor + 1;

    public const int Last = ActMapLayout.PreBossForgeFloor - 1;

    /// <summary>Combats lean toward Elites from here, and these late Elites are Overclocked first, for tense path choices.</summary>
    public const int FirstLate = 7;

    public static FloorSpan All => new(First, Last);

    public static bool IsLate(int floor) => floor >= FirstLate;

    /// <summary>
    /// The late floors still ahead of <paramref name="floor"/>. A path is counted on for one battle on each, and for none
    /// on the earlier floors, which may all roll rooms.
    /// </summary>
    public static int LateFloorsAfter(int floor) => Last - Math.Max(floor, FirstLate - 1);
}
