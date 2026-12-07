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

    private static int TierFloor(int actNumber, EncounterTier tier) => tier switch
    {
        EncounterTier.Boss => ActMapLayout.ForAct(actNumber).BossFloor,
        EncounterTier.Elite => RunActs.IsMythicBreach(actNumber) ? ActMapLayout.MythicVanguardFloor
            : RunActs.IsVoidDimension(actNumber) ? ActMapLayout.VoidVanguardFloor
            : EliteFloor,
        EncounterTier.Skirmish => RunActs.IsVoidDimension(actNumber) ? ActMapLayout.VoidSkirmishFloor : SkirmishFloor,
        _ => throw new ArgumentOutOfRangeException(nameof(tier), tier, "Unknown encounter tier.")
    };
}
