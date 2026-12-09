using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// The Awakened Boss pact: on the act map the player may awaken the act's boss, which then fights in the pact's apex
/// sector, shows further promoted, and pays an <see cref="AwakenedBossBounty"/> when beaten.
/// </summary>
public static class BossPact
{
    /// <summary>The sector an awakened boss fights in.</summary>
    public static SectorModifierRule Sector { get; } = SectorModifierRules.For(SectorModifier.Overclocked);

    /// <summary>
    /// Whether <paramref name="boss"/> has been awakened: it fights in the pact's sector, which no boss is given any
    /// other way.
    /// </summary>
    /// <exception cref="ArgumentException"><paramref name="boss"/> is not a boss node.</exception>
    public static bool IsAwakened(MapNode boss)
    {
        ArgumentNullException.ThrowIfNull(boss);
        if (boss.NodeType != MapNodeType.Boss)
        {
            throw new ArgumentException($"Node {boss.Id} is a {boss.NodeType}, not a boss.", nameof(boss));
        }

        return boss.Modifier == Sector.Modifier;
    }

    /// <summary>Whether a fight against the <paramref name="boss"/> encounter in <paramref name="sector"/> is against an awakened boss.</summary>
    /// <exception cref="ArgumentException"><paramref name="boss"/> is not a boss fight.</exception>
    public static bool IsAwakened(EncounterDefinition boss, SectorModifier sector)
    {
        ArgumentNullException.ThrowIfNull(boss);
        if (!boss.IsBoss)
        {
            throw new ArgumentException($"Encounter {boss.Id} is a {boss.Tier} fight, not a boss's.", nameof(boss));
        }

        return sector == Sector.Modifier;
    }

    /// <summary>Whether the run can awaken its act's boss now.</summary>
    internal static bool CanAwaken(RunState state) => RefusalOf(state) == RunOperationError.None;

    /// <summary>Awakens the act's boss, unless the run is off the act map or the boss is already awake.</summary>
    internal static RunChange Awaken(RunState state)
    {
        RunOperationError refusal = RefusalOf(state);
        return refusal == RunOperationError.None
            ? RunChange.To(state with { Position = state.Position with { Map = state.Position.Map.WithBossIn(Sector) } })
            : RunChange.Refused(refusal);
    }

    private static RunOperationError RefusalOf(RunState state)
    {
        if (state.Position.Phase != RunPhase.MapNavigation)
        {
            return RunOperationError.WrongPhase;
        }

        ActMap map = state.Position.Map;
        return IsAwakened(map.GetNode(map.BossNodeId)) ? RunOperationError.BossAlreadyAwakened : RunOperationError.None;
    }
}
