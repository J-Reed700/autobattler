using AstralBreach.Domain.Combat.Entities;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Battle;

/// <summary>
/// Whether a card may be played at a hex: the refusal its play gives there, or, when it may be played, the unit it
/// lands on and whether a unit card promotes that unit.
/// </summary>
/// <remarks>Built only by its factories, so a refusal never carries a unit or a promotion.</remarks>
public sealed class CardTargetVerdict
{
    private CardTargetVerdict(BattleCommandError refusal, Unit? target, bool promotes)
    {
        Refusal = refusal;
        Target = target;
        Promotes = promotes;
    }

    /// <summary>Why the play is refused at the hex; <see cref="BattleCommandError.None"/> when it may be played there.</summary>
    public BattleCommandError Refusal { get; }

    /// <summary>
    /// The unit the card lands on. It lands on none when it is refused, when a unit or banner card deploys onto an open
    /// hex, when an order for any hex is aimed at one, occupied or not, and when an order's rule names no target.
    /// </summary>
    public Unit? Target { get; }

    /// <summary>Whether the unit card promotes the matching ally on the hex instead of deploying a new one.</summary>
    public bool Promotes { get; }

    public bool IsAllowed => Refusal == BattleCommandError.None;

    /// <summary>A card that may be played at the hex, landing on <paramref name="target"/> if it names one.</summary>
    public static CardTargetVerdict Allowed(Unit? target) => new(BattleCommandError.None, target, promotes: false);

    /// <summary>A unit card played onto a matching ally, which promotes it.</summary>
    public static CardTargetVerdict Promoting(Unit ally) =>
        new(BattleCommandError.None, ally ?? throw new ArgumentNullException(nameof(ally)), promotes: true);

    public static CardTargetVerdict Refused(BattleCommandError refusal) => refusal == BattleCommandError.None
        ? throw new ArgumentOutOfRangeException(nameof(refusal), "A refused play needs a reason.")
        : new(refusal, target: null, promotes: false);
}
