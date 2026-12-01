using AstralBreach.Application.Snapshots;
using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>
/// A card that sacrifices the ally it targets, which the battle won't let the commander be: the board lights the
/// other allies for it but not the commander, which an order for any ally that sacrifices nothing does light. The
/// hand holds no such card, so a hand card is aimed as the content's sacrifice card is. The checkpoints come after
/// the battle has ended, and the board lights targets without asking whether it has, so the CAST cues they draw are for
/// plays the battle would refuse with BattleEnded.
/// </summary>
internal sealed class BoardSacrifice
{
    private static readonly CardDefId SacrificeCard = new("card_ritual_sacrifice");

    private readonly BoardStage _stage;

    public BoardSacrifice(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play()
    {
        BattleSnapshot snapshot = _stage.Snapshot;
        CardSnapshot handCard = snapshot.Deck.Hand.FirstOrDefault() ?? throw new InvalidOperationException("The hand holds no card to aim.");
        CardTargeting sacrifice = _stage.Catalog.Cards[SacrificeCard].Play.Targeting();
        HexCoord commander = BoardHexes.Unit(snapshot, "commander", u => u.Faction == Faction.Player && u.Profile.UnitClass == UnitClass.Commander).Position;
        HexCoord ally = BoardHexes.Unit(snapshot, "ally", u => u.Faction == Faction.Player && u.Profile.UnitClass != UnitClass.Commander).Position;

        _stage.Select(Aimed(handCard, sacrifice));
        _stage.Pointer.Hover(commander);
        yield return GoldenCue.Checkpoint("sacrifice order over the commander it can't target");
        _stage.Pointer.Hover(ally);
        yield return GoldenCue.Checkpoint("sacrifice order over an ally");
        _stage.Select(Aimed(handCard, sacrifice with { SacrificesTarget = false }));
        _stage.Pointer.Hover(commander);
        yield return GoldenCue.Checkpoint("order for an ally that sacrifices nothing over the commander");
    }

    private static CardSnapshot Aimed(CardSnapshot card, CardTargeting targeting) =>
        card with { Profile = card.Profile with { Targeting = targeting } };
}
