using AstralBreach.Domain.Battle;
using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// Who executes an effect, at what, and with which card X value: everything a call site hands the effect
/// executor, in a form that does not depend on the executor's own context type.
/// </summary>
internal sealed record EffectInvocation(
    BattleAggregate Battle,
    Unit? Source,
    Faction SourceFaction,
    Unit? PrimaryTarget,
    HexCoord? TargetHex,
    HexCoord? SourceHex,
    int XValue);
