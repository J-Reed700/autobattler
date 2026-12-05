using System.Globalization;
using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>
/// The top-bar tag showing the active boss's phase progress and escalating threshold; null when no living boss has phases.
/// </summary>
internal static class BossPhaseBadges
{
    public static EncounterBadge? Of(BattleSnapshot battle)
    {
        UnitSnapshot? boss = battle.Battlefield.Units
            .Where(u => u.Faction == Faction.Enemy && u.Profile.UnitClass == UnitClass.Boss && u.Condition.BossPhase is not null)
            .OrderBy(u => u.Id)
            .FirstOrDefault();

        if (boss?.Condition.BossPhase is not { } phase)
        {
            return null;
        }

        string label = phase.ActivePhaseName is { } name
            ? string.Create(CultureInfo.InvariantCulture, $"PHASE {phase.PhaseNumber}/{phase.TotalPhases} · {name.ToUpperInvariant()}")
            : string.Create(CultureInfo.InvariantCulture, $"PHASE {phase.PhaseNumber}/{phase.TotalPhases}");
        BattleTone tone = phase.PhaseNumber > 1 ? BattleTone.EnemyAccent : BattleTone.AccentBrass;
        return new EncounterBadge(label, tone, FillOpacity: 0.16f, TooltipOf(boss.Profile.Name, phase));
    }

    private static string TooltipOf(string bossName, BossPhaseSnapshot phase)
    {
        string current = phase.ActivePhaseName is { } active
            ? string.Create(CultureInfo.InvariantCulture, $"{bossName} — Phase {phase.PhaseNumber}/{phase.TotalPhases}: {active}")
            : string.Create(CultureInfo.InvariantCulture, $"{bossName} — Phase {phase.PhaseNumber}/{phase.TotalPhases}");

        if (phase.NextThresholdPercent is { } nextThreshold && phase.NextPhaseName is { } nextName)
        {
            int pct = (int)Math.Round(nextThreshold * 100.0);
            return string.Create(CultureInfo.InvariantCulture, $"{current}\nNext shift at {pct}% HP: {nextName}");
        }

        return $"{current}\nFinal phase active.";
    }
}
