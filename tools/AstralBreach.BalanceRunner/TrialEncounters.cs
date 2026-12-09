using AstralBreach.Application.Services;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.BalanceRunner;

/// <summary>
/// Where the balance trials stage an encounter that no run map placed: a boss on the act's boss floor, and any other
/// encounter on the floor the trials pick for its tier. The floor scales the encounter's enemies.
/// </summary>
internal static class TrialEncounters
{
    // A balance choice, not a map rule: the floor the trials fight every Skirmish on.
    private const int SkirmishFloor = 4;

    // A balance choice, not a map rule: the floor the trials fight every Elite on.
    private const int EliteFloor = 7;

    /// <summary><paramref name="encounter"/> fought at <paramref name="breachDepth"/> on its tier's trial floor, with no sector modifier.</summary>
    public static BattleEncounterSetup AtTierFloor(EncounterDefinition encounter, int breachDepth)
    {
        ArgumentNullException.ThrowIfNull(encounter);
        return BattleEncounterSetup.AtFloor(encounter, TierFloor(encounter.ActNumber, encounter.Tier), breachDepth);
    }

    private static int TierFloor(int actNumber, EncounterTier tier)
    {
        ActMapSpec spec = ActMapLayout.ForAct(actNumber);
        return tier switch
        {
            EncounterTier.Boss => spec.BossFloor,
            EncounterTier.Elite => EliteFloorOn(spec.Shape),
            EncounterTier.Skirmish => SkirmishFloorOn(spec.Shape),
            _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown encounter tier.")
        };
    }

    private static int EliteFloorOn(ActMapShape shape) => shape switch
    {
        ActMapShape.RolledStarChart => EliteFloor,
        ActMapShape.MythicGauntlet => ActMapLayout.MythicVanguardFloor,
        ActMapShape.VoidAscent => ActMapLayout.VoidVanguardFloor,
        _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "Unknown act map shape.")
    };

    private static int SkirmishFloorOn(ActMapShape shape) => shape switch
    {
        ActMapShape.RolledStarChart => SkirmishFloor,
        ActMapShape.MythicGauntlet => throw new ArgumentOutOfRangeException(nameof(shape), shape, "The Mythic Breach has no Skirmish floor."),
        ActMapShape.VoidAscent => ActMapLayout.VoidSkirmishFloor,
        _ => throw new ArgumentOutOfRangeException(nameof(shape), shape, "Unknown act map shape.")
    };
}
