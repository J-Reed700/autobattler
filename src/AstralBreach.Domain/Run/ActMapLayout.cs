using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The grid every act map is laid out on, and the floors whose role is fixed: standard acts (1–3) use a 12-floor
/// star-chart, the Mythic Breach (Act 4) uses a 3-floor gauntlet, and the Void Dimension (Act 5) uses a 6-floor rift
/// ascent culminating in a Leviathan Boss.
/// </summary>
public static class ActMapLayout
{
    public const int TotalFloors = 12;
    public const int LanesPerFloor = 6;
    public const int MidActVaultFloor = 6;
    public const int PreBossForgeFloor = 10;
    public const int BossFloor = 11;

    public const int MythicTotalFloors = 3;
    public const int MythicPrepFloor = 0;
    public const int MythicVanguardFloor = 1;
    public const int MythicBossFloor = 2;

    public const int VoidTotalFloors = 6;
    public const int VoidPrepFloor = 0;
    public const int VoidSkirmishFloor = 1;
    public const int VoidRiftFloor = 2;
    public const int VoidVaultFloor = 3;
    public const int VoidVanguardFloor = 4;
    public const int VoidBossFloor = 5;

    private static readonly ActMapSpec StandardSpec = new(
        ActMapShape.RolledStarChart,
        TotalFloors,
        LanesPerFloor,
        BossFloor,
        new ActMapMilestones(MidActVaultFloor, PreBossForgeFloor),
        [
            new(0, 2),
            new(3, MidActVaultFloor - 1),
            new(MidActVaultFloor, MidActVaultFloor),
            new(MidActVaultFloor + 1, PreBossForgeFloor - 1),
            new(PreBossForgeFloor, PreBossForgeFloor),
            new(BossFloor, BossFloor)
        ],
        [EncounterTier.Skirmish, EncounterTier.Elite, EncounterTier.Boss]);

    private static readonly ActMapSpec MythicSpec = new(
        ActMapShape.MythicGauntlet,
        MythicTotalFloors,
        LanesPerFloor,
        MythicBossFloor,
        new ActMapMilestones(MidActVaultFloor: null, PreBossForgeFloor: null),
        [
            new(MythicPrepFloor, MythicPrepFloor),
            new(MythicVanguardFloor, MythicVanguardFloor),
            new(MythicBossFloor, MythicBossFloor)
        ],
        [EncounterTier.Elite, EncounterTier.Boss]);

    private static readonly ActMapSpec VoidSpec = new(
        ActMapShape.VoidAscent,
        VoidTotalFloors,
        LanesPerFloor,
        VoidBossFloor,
        new ActMapMilestones(MidActVaultFloor: null, PreBossForgeFloor: null),
        [
            new(VoidPrepFloor, VoidPrepFloor),
            new(VoidSkirmishFloor, VoidSkirmishFloor),
            new(VoidRiftFloor, VoidRiftFloor),
            new(VoidVaultFloor, VoidVaultFloor),
            new(VoidVanguardFloor, VoidVanguardFloor),
            new(VoidBossFloor, VoidBossFloor)
        ],
        [EncounterTier.Skirmish, EncounterTier.Elite, EncounterTier.Boss]);

    /// <summary>The shape, floor dimensions and required encounter tiers for <paramref name="actNumber"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not an act of a run.</exception>
    public static ActMapSpec ForAct(int actNumber) => actNumber switch
    {
        >= RunActs.First and <= RunActs.StandardFinal => StandardSpec,
        RunActs.MythicFinal => MythicSpec,
        RunActs.Total => VoidSpec,
        _ => throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {RunActs.PlayedRange}.")
    };

    /// <summary>Total floors across all acts strictly before <paramref name="actNumber"/>.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="actNumber"/> is not an act of a run.</exception>
    public static int FloorsBeforeAct(int actNumber)
    {
        if (!RunActs.IsAct(actNumber))
        {
            throw new ArgumentOutOfRangeException(nameof(actNumber), actNumber, $"{actNumber} is not an act; {RunActs.PlayedRange}.");
        }

        int total = 0;
        for (int act = RunActs.First; act < actNumber; act++)
        {
            total += ForAct(act).TotalFloors;
        }

        return total;
    }
}
