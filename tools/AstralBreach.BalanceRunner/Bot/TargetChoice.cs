using AstralBreach.Application.Commands;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.BalanceRunner.Bot;

/// <summary>
/// What the bot decides for one card: skip it this pass, play it with no target, or play it at a hex.
/// </summary>
internal readonly record struct TargetChoice
{
    private TargetChoice(bool shouldPlay, HexCoord? hex)
    {
        ShouldPlay = shouldPlay;
        Hex = hex;
    }

    /// <summary>Leave the card in hand: nothing on the board makes it worth playing now.</summary>
    public static TargetChoice Skip => new(shouldPlay: false, hex: null);

    /// <summary>Play the card without a target.</summary>
    public static TargetChoice Untargeted => new(shouldPlay: true, hex: null);

    public bool ShouldPlay { get; }

    /// <summary>The hex the card is played at; null when it is skipped or played without a target.</summary>
    public HexCoord? Hex { get; }

    /// <summary>Play the card at <paramref name="hex"/>.</summary>
    public static TargetChoice At(HexCoord hex) => new(shouldPlay: true, hex);

    /// <summary>The command that plays card <paramref name="cardId"/> as chosen.</summary>
    /// <exception cref="InvalidOperationException">The choice is to skip the card.</exception>
    public PlayCardCommand PlayCommandFor(CardInstanceId cardId) =>
        ShouldPlay
            ? new PlayCardCommand(cardId, Hex)
            : throw new InvalidOperationException($"Card {cardId} was skipped, so there is no play to command.");
}
