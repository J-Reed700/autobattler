using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Diagnostics;

/// <summary>The greedy rule the probes and golden scenes share for playing a command phase: the dearest affordable card first.</summary>
internal static class GreedyPick
{
    /// <summary>Most cards one command phase plays, so a hand of free cards that never leave play cannot loop forever.</summary>
    public const int MostPlays = 12;

    /// <summary>The cards of the hand the player can afford, dearest first, a tie keeping hand order.</summary>
    public static IEnumerable<CardSnapshot> Affordable(BattleSnapshot snapshot) => snapshot.Deck.Hand
        .Where(card => card.Cost.IsAffordable)
        .OrderByDescending(card => card.Cost.Energy.EffectiveCost);
}
