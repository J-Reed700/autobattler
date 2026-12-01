using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>Turns the player's picks for the next run into what the title's configuration bar shows of them.</summary>
internal static class RunSetupMapper
{
    /// <summary>
    /// How the combat protocol column shows <paramref name="mode"/>: which of its buttons is lit, and what the mode plays
    /// like, a Tactical Clash in the battle's own Command Phase Energy and pulse length.
    /// </summary>
    public static CombatProtocolModel Protocol(BattleModeKind mode)
    {
        bool tactical = mode == BattleModeKind.TacticalClash;
        return new CombatProtocolModel(
            tactical,
            tactical
                ? $"Paused Command Phase ({CommandPhaseEnergy.Opening} Energy opening / {CommandPhaseEnergy.AfterPulse} Energy pulses, "
                    + $"1-hex Commander step) + {BattleTime.SecondsAt(BattlePacing.StandardPulseDurationTicks):0.0}s Clash Pulses."
                : "Continuous combat with regenerating Energy, instant deployment, and card-hover Bullet-Time.");
    }

    /// <summary>
    /// How the breach depth column shows <paramref name="depth"/>: its badge and its rules, how deep it reads, and
    /// whether the stepper can go shallower or deeper.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="depth"/> is not a breach depth.</exception>
    public static BreachDepthModel Depth(int depth)
    {
        BreachDepthModifiers modifiers = BreachDepthModifiers.ForDepth(depth);
        return new BreachDepthModel(
            $"DEPTH {modifiers.Depth} — {modifiers.Title.ToUpperInvariant()}",
            $"Breach Depth {modifiers.Depth}: " + string.Join(" ", modifiers.ActiveRuleSummaries),
            Tier(depth),
            depth > BreachDepthModifiers.MinBreachDepth,
            depth < BreachDepthModifiers.MaxBreachDepth);
    }

    private static BreachDepthTier Tier(int depth) => depth switch
    {
        BreachDepthModifiers.MinBreachDepth => BreachDepthTier.Surface,
        >= BreachDepthModifiers.MaxBreachDepth => BreachDepthTier.Deepest,
        _ => BreachDepthTier.Breached,
    };
}
