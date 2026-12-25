using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Snapshots;

/// <summary>
/// Whether a card may be played at a hex now: the refusal its play would give there, and, when it may be played,
/// whether a unit card would promote the ally on the hex.
/// </summary>
/// <remarks>Built only by its factories, so a refusal never carries a promotion.</remarks>
public sealed record CardTargetSnapshot
{
    private CardTargetSnapshot(BattleCommandError refusal, bool promotes)
    {
        Refusal = refusal;
        Promotes = promotes;
    }

    /// <summary>Why the play would be refused at the hex; <see cref="BattleCommandError.None"/> when it may be played there.</summary>
    internal BattleCommandError Refusal { get; }

    /// <summary>Whether the unit card would promote the matching ally on the hex instead of deploying a new one.</summary>
    public bool Promotes { get; }

    public bool IsAllowed => Refusal == BattleCommandError.None;

    /// <summary>A card that may be played at the hex, promoting the ally there if <paramref name="promotes"/>.</summary>
    public static CardTargetSnapshot Allowed(bool promotes) => new(BattleCommandError.None, promotes);

    /// <summary>A card whose play at the hex would be refused for <paramref name="refusal"/>.</summary>
    public static CardTargetSnapshot Refused(BattleCommandError refusal) => refusal == BattleCommandError.None
        ? throw new ArgumentOutOfRangeException(nameof(refusal), "A refused play needs a reason.")
        : new(refusal, promotes: false);
}
