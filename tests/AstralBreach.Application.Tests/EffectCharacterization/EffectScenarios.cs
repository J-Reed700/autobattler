using AstralBreach.Domain.Primitives;
using static AstralBreach.Application.Tests.EffectCharacterization.EffectInvocations;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// The scenarios every effect runs in. Together they reach every branch of every effect that content can
/// reach: each target kind, present and missing hexes, both factions, sources that are alive, dead, tier 3 or
/// missing, and states with and without stars, conduit, forges, shields, statuses, enemies and a commander.
/// The contest, vigil, synergy and brink scenarios add the close calls: ties, shields and exact thresholds that
/// decide a selection, odd arithmetic, existing constructs, escalation, execute thresholds on units and bosses,
/// and trait synergies.
/// </summary>
internal static class EffectScenarios
{
    public static IReadOnlyList<EffectScenario> All() =>
        [.. Crowded(), .. CrowdedEdges(), .. Eclipse(), .. Leaderless(), .. Barren(), .. Dusk(), .. Contest(), .. Vigil(), .. Synergy(), .. Brink()];

    private static IEnumerable<EffectScenario> Crowded()
    {
        const ArenaLayout layout = ArenaLayout.Crowded;
        yield return new("crowded/cast", layout, a => Cast(a, a.Caster!, a.FrontEnemy));
        yield return new("crowded/cast-frail", layout, a => Cast(a, a.Caster!, a.FrailEnemy));
        yield return new("crowded/cast-boss", layout, a => Cast(a, a.Caster!, a.Boss));
        yield return new("crowded/cast-ally", layout, a => Cast(a, a.Smith!, a.Banner));
        yield return new("crowded/cast-fallen", layout, a => Cast(a, a.Caster!, a.FallenEnemy));
        yield return new("crowded/enemy-cast", layout, a => Cast(a, a.CasterEnemy!, a.Caster));
        yield return new("crowded/enemy-cast-frail", layout, a => Cast(a, a.CasterEnemy!, a.FrailAlly));
        yield return new("crowded/enemy-cast-ally", layout, a => Cast(a, a.CasterEnemy!, a.FrontEnemy));
        yield return new("crowded/order-ally", layout, a => OrderAtUnit(a, a.FrailAlly!, 0));
        yield return new("crowded/order-commander", layout, a => OrderAtUnit(a, a.Commander, 0));
        yield return new("crowded/order-enemy", layout, a => OrderAtUnit(a, a.FrailEnemy!, 2));
        yield return new("crowded/order-hex", layout, a => OrderAtHex(a, HexCoord.FromOffset(4, 3), 3));
        yield return new("crowded/order-blink", layout, a => OrderBlink(a, HexCoord.FromOffset(2, 2)));
        yield return new("crowded/order-none", layout, OrderNone);
    }

    private static IEnumerable<EffectScenario> CrowdedEdges()
    {
        const ArenaLayout layout = ArenaLayout.Crowded;

        // From (3,4) the front enemy is pushed into the frail enemy, killing it before its own turn comes.
        yield return new("crowded/order-hex-collide", layout, a => OrderAtHex(a, HexCoord.FromOffset(3, 4), 1));
        yield return new("crowded/trigger", layout, a => Trigger(a, a.Smith, Faction.Player, a.HexOf(a.Smith), null));
        yield return new("crowded/trigger-fallen", layout, a => Trigger(a, a.FallenAlly, Faction.Player, a.FallenAllyHex, null));
        yield return new("crowded/trigger-enemy", layout, a => Trigger(a, a.FrontEnemy, Faction.Enemy, a.HexOf(a.FrontEnemy), a.Caster));
        yield return new("crowded/relic", layout, a => Trigger(a, a.Commander, Faction.Player, a.HexOf(a.Commander), null));
        yield return new("crowded/sourceless", layout, a => Trigger(a, null, Faction.Player, null, null));
        yield return new("crowded/orphan-ally", layout, a => Trigger(a, null, Faction.Player, null, a.Caster));
        yield return new("crowded/orphan-enemy", layout, a => Trigger(a, null, Faction.Player, null, a.FrailEnemy));
        yield return new("crowded/detached-front", layout, a => Detached(a, Faction.Player, a.FrontEnemy!, 2));
        yield return new("crowded/detached-frail", layout, a => Detached(a, Faction.Player, a.FrailEnemy!, 0));
        yield return new("crowded/detached-ally", layout, a => Detached(a, Faction.Player, a.Caster!, 0));
        yield return new("crowded/enemy-detached", layout, a => Detached(a, Faction.Enemy, a.Caster!, 2));
    }

    private static IEnumerable<EffectScenario> Eclipse()
    {
        const ArenaLayout layout = ArenaLayout.Eclipse;
        yield return new("eclipse/cast", layout, a => Cast(a, a.Caster!, a.FrontEnemy));
        yield return new("eclipse/cast-boss", layout, a => Cast(a, a.Caster!, a.Boss));
        yield return new("eclipse/enemy-cast", layout, a => Cast(a, a.CasterEnemy!, a.FrailAlly));
        yield return new("eclipse/order-ally", layout, a => OrderAtUnit(a, a.Caster!, 0));
        yield return new("eclipse/order-empty-hex", layout, a => OrderAtHex(a, HexCoord.FromOffset(3, 0), 0));
        yield return new("eclipse/trigger", layout, a => Trigger(a, a.Smith, Faction.Player, a.HexOf(a.Smith), a.FrontEnemy));
        yield return new("eclipse/detached-ally", layout, a => Detached(a, Faction.Player, a.Caster!, 0));
    }

    private static IEnumerable<EffectScenario> Leaderless()
    {
        const ArenaLayout layout = ArenaLayout.Leaderless;
        yield return new("leaderless/cast", layout, a => Cast(a, a.Caster!, a.FrailEnemy));
        yield return new("leaderless/enemy-cast", layout, a => Cast(a, a.CasterEnemy!, a.Caster));
        yield return new("leaderless/enemy-cast-ally", layout, a => Cast(a, a.CasterEnemy!, a.FrailEnemy));
        yield return new("leaderless/sourceless", layout, a => Trigger(a, null, Faction.Player, null, null));
        yield return new("leaderless/enemy-sourceless", layout, a => Trigger(a, null, Faction.Enemy, null, null));
        yield return new("leaderless/enemy-orphan", layout, a => Trigger(a, null, Faction.Enemy, null, a.Caster));
    }

    private static IEnumerable<EffectScenario> Barren()
    {
        const ArenaLayout layout = ArenaLayout.Barren;
        yield return new("barren/order-hex", layout, a => OrderAtHex(a, HexCoord.FromOffset(4, 3), 1));
        yield return new("barren/order-commander", layout, a => OrderAtUnit(a, a.Commander, 0));
        yield return new("barren/relic", layout, a => Trigger(a, a.Commander, Faction.Player, a.HexOf(a.Commander), null));
        yield return new("barren/sourceless", layout, a => Trigger(a, null, Faction.Player, null, null));
    }

    private static IEnumerable<EffectScenario> Dusk()
    {
        const ArenaLayout layout = ArenaLayout.Dusk;
        yield return new("dusk/order-ally", layout, a => OrderAtUnit(a, a.Caster!, 0));
        yield return new("dusk/order-hex", layout, a => OrderAtHex(a, HexCoord.FromOffset(4, 3), 1));
        yield return new("dusk/enemy-sourceless", layout, a => Trigger(a, null, Faction.Enemy, null, null));
    }

    private static IEnumerable<EffectScenario> Contest()
    {
        const ArenaLayout layout = ArenaLayout.Contest;
        yield return new("contest/cast", layout, a => Cast(a, a.Caster!, a.FrontEnemy));
        yield return new("contest/enemy-cast", layout, a => Cast(a, a.CasterEnemy!, a.Caster));
        yield return new("contest/order-sentinel", layout, a => OrderAtUnit(a, a.FrontEnemy!, 2));
        yield return new("contest/order-threshold", layout, a => OrderAtUnit(a, a.FrailEnemy!, 0));
        yield return new("contest/order-ally", layout, a => OrderAtUnit(a, a.FrailAlly!, 0));
        yield return new("contest/order-none", layout, OrderNone);
        yield return new("contest/trigger", layout, a => Trigger(a, a.Caster, Faction.Player, a.HexOf(a.Caster), null));
    }

    private static IEnumerable<EffectScenario> Vigil()
    {
        const ArenaLayout layout = ArenaLayout.Vigil;
        yield return new("vigil/cast", layout, a => Cast(a, a.Caster!, a.FrontEnemy));
        yield return new("vigil/enemy-cast", layout, a => Cast(a, a.CasterEnemy!, a.FrailAlly));
        yield return new("vigil/order-ally", layout, a => OrderAtUnit(a, a.FrailAlly!, 0));
        yield return new("vigil/order-none", layout, OrderNone);
        yield return new("vigil/trigger", layout, a => Trigger(a, a.Caster, Faction.Player, a.HexOf(a.Caster), a.FrontEnemy));
    }

    private static IEnumerable<EffectScenario> Synergy()
    {
        yield return new("synergy/cast", ArenaLayout.Synergy, a => Cast(a, a.Caster!, a.FrontEnemy));
        yield return new("synergy/order-ally", ArenaLayout.Synergy, a => OrderAtUnit(a, a.FrailAlly!, 0));
        yield return new("synergy/order-enemy", ArenaLayout.Synergy, a => OrderAtUnit(a, a.FrailEnemy!, 1));
        yield return new("synergy/order-none", ArenaLayout.Synergy, OrderNone);
        yield return new("synergy/trigger", ArenaLayout.Synergy, a => Trigger(a, a.Smith, Faction.Player, a.HexOf(a.Smith), a.FrontEnemy));
        yield return new("surge/cast", ArenaLayout.Surge, a => Cast(a, a.Caster!, a.FrailEnemy));
        yield return new("surge/trigger", ArenaLayout.Surge, a => Trigger(a, a.Smith, Faction.Player, a.HexOf(a.Smith), a.FrontEnemy));
        yield return new("surge/enemy-cast", ArenaLayout.Surge, a => Cast(a, a.CasterEnemy!, a.FrailAlly));
    }

    private static IEnumerable<EffectScenario> Brink()
    {
        const ArenaLayout layout = ArenaLayout.Brink;
        yield return new("brink/cast", layout, a => Cast(a, a.Caster!, a.FrailEnemy));
        yield return new("brink/order-boss", layout, a => OrderAtUnit(a, a.Boss!, 0));
        yield return new("brink/order-none", layout, OrderNone);
    }
}
