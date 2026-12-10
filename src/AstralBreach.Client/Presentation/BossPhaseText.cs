using System.Globalization;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Presentation;

/// <summary>Text formatting for a boss's phase cards in the unit inspector.</summary>
internal static class BossPhaseText
{
    public static string CardTitle(int phaseNumber, BossPhaseDefinition phase, bool isActive)
    {
        int thresholdPct = (int)Math.Round(phase.HpThresholdPercent * 100.0);
        string activeTag = isActive ? " · ACTIVE" : string.Empty;
        return string.Create(
            CultureInfo.InvariantCulture,
            $"PHASE {phaseNumber} · {thresholdPct}% HP — {phase.Name}{activeTag}");
    }

    public static string CardBody(BossPhaseDefinition phase)
    {
        List<string> clauses =
        [
            $"Stance: {UnitDossierText.ArchetypeName(phase.MovementArchetype)} / {UnitDossierText.TargetingName(phase.TargetingPriority)}"
        ];

        if (phase.Transition.SurgeNextWave)
        {
            clauses.Add("Surges next wave");
        }

        if (phase.Transition.ClearThreat)
        {
            clauses.Add("Resets aggro");
        }

        if (OrderClause(phase.Transition.SquadOrder) is { } order)
        {
            clauses.Add(order);
        }

        if (phase.PhaseAbility is { } ability)
        {
            clauses.Add($"Ability: {ability.Name} — {ability.Description}");
        }

        return string.Join(". ", clauses.Select(static c => c.TrimEnd('.'))) + ".";
    }

    private static string? OrderClause(BossSquadOrder order) => order switch
    {
        BossSquadOrder.None => null,
        BossSquadOrder.FocusAggressor => "Squad order: Focus top aggressor",
        BossSquadOrder.FocusWeakest => "Squad order: Focus your weakest unit",
        BossSquadOrder.FocusCaster => "Squad order: Focus your highest-Mana unit",
        _ => throw new ArgumentOutOfRangeException(nameof(order), order, "Unhandled boss squad order.")
    };
}
