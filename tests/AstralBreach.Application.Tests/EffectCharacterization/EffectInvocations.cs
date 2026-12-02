using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Builds invocations the way each production call site does, so the recorded behavior is the behavior those
/// call sites get.
/// </summary>
internal static class EffectInvocations
{
    /// <summary>CombatTickService: the caster, its target and the target's hex; no source hex and no X.</summary>
    public static EffectInvocation Cast(ArenaRoster arena, Unit caster, Unit? target) =>
        new(arena.Battle, caster, caster.Faction, target, arena.HexOf(target), null, 0);

    /// <summary>CardPlayService for a unit-targeted order: the commander, the unit, its hex and the X value.</summary>
    public static EffectInvocation OrderAtUnit(ArenaRoster arena, Unit target, int xValue) =>
        new(arena.Battle, arena.Commander, Faction.Player, target, arena.HexOf(target), null, xValue);

    /// <summary>CardPlayService for an untargeted order, as the battle screen sends it: no unit and no hex.</summary>
    public static EffectInvocation OrderNone(ArenaRoster arena) =>
        new(arena.Battle, arena.Commander, Faction.Player, null, null, null, 0);

    /// <summary>CardPlayService for an AnyHex order: no unit, and the chosen hex is also the source hex.</summary>
    public static EffectInvocation OrderAtHex(ArenaRoster arena, HexCoord hex, int xValue) =>
        new(arena.Battle, arena.Commander, Faction.Player, null, hex, hex, xValue);

    /// <summary>CardPlayService for an OpenHexForCommander order: the commander targets itself and an open hex.</summary>
    public static EffectInvocation OrderBlink(ArenaRoster arena, HexCoord openHex) =>
        new(arena.Battle, arena.Commander, Faction.Player, arena.Commander, openHex, null, 0);

    /// <summary>DomainTriggerListener: the owner, the event's target, and both hexes on the owner or its corpse.</summary>
    public static EffectInvocation Trigger(ArenaRoster arena, Unit? owner, Faction faction, HexCoord? ownerHex, Unit? eventTarget) =>
        new(arena.Battle, owner, faction, eventTarget, ownerHex, ownerHex, 0);

    /// <summary>
    /// No source unit, yet a target, a hex and an X value. No call site builds this today; it reaches the
    /// branches that handle a missing source next to a present target or hex.
    /// </summary>
    public static EffectInvocation Detached(ArenaRoster arena, Faction faction, Unit target, int xValue) =>
        new(arena.Battle, null, faction, target, arena.HexOf(target), arena.HexOf(target), xValue);
}
