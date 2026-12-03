using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What the room the run last left did, when it did something worth telling: what happened and the amounts that go with it.
/// The words it is told in belong to whoever shows it, except a shrine's, which its content states.
/// </summary>
/// <param name="Kind">What the room did.</param>
/// <param name="Salvage">The Salvage a <see cref="RoomOutcomeKind.VaultSalvageCache"/> paid out; zero for any other outcome.</param>
/// <param name="ResultText">What a <see cref="RoomOutcomeKind.ShrineChoice"/> did, in the content's words; empty for any other outcome.</param>
public sealed record RoomOutcome(RoomOutcomeKind Kind, int Salvage = 0, string ResultText = "")
{
    /// <summary>The outcome of a room that did one thing with no amount to tell.</summary>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="kind"/> is one whose amount must be told.</exception>
    public static RoomOutcome Of(RoomOutcomeKind kind) => kind switch
    {
        RoomOutcomeKind.VaultGear or RoomOutcomeKind.VaultRelic or RoomOutcomeKind.ArmoryGear
            or RoomOutcomeKind.ArmoryDraft or RoomOutcomeKind.ArmoryReplicate => new RoomOutcome(kind),
        RoomOutcomeKind.VaultSalvageCache or RoomOutcomeKind.ShrineChoice =>
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "This outcome has an amount to tell."),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Not a room outcome.")
    };

    public static RoomOutcome SalvageCache(int salvage) => new(RoomOutcomeKind.VaultSalvageCache, salvage);

    public static RoomOutcome ShrineChoice(string resultText) => new(RoomOutcomeKind.ShrineChoice, ResultText: resultText);

    /// <summary>Whether the outcome carries exactly the amounts its kind has: a cache's Salvage, a shrine's text, nothing else.</summary>
    public bool IsWellFormed => Kind switch
    {
        RoomOutcomeKind.VaultGear or RoomOutcomeKind.VaultRelic or RoomOutcomeKind.ArmoryGear
            or RoomOutcomeKind.ArmoryDraft or RoomOutcomeKind.ArmoryReplicate => Salvage == 0 && ResultText.Length == 0,
        RoomOutcomeKind.VaultSalvageCache => Salvage > 0 && ResultText.Length == 0,
        RoomOutcomeKind.ShrineChoice => Salvage == 0,
        _ => false
    };
}
