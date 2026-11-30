namespace AstralBreach.Application.Snapshots;

/// <summary>The battle deck: the cards in hand and how many cards sit in each pile.</summary>
public sealed record DeckSnapshot(
    IReadOnlyList<CardSnapshot> Hand,
    int DrawPileCount,
    int DiscardPileCount,
    int DeployedPileCount,
    int FracturedPileCount,
    int ExhaustedPileCount);
