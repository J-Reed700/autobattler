using AstralBreach.Application.Services;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.Board.Interaction;

/// <summary>The battle the board shows: its rules and its latest snapshot, both absent until a session is bound.</summary>
internal sealed class BoundBattle
{
    public IBoardRules? Rules { get; private set; }

    public BattleSnapshot? Snapshot { get; private set; }

    public void Bind(BattleSession session, BattleSnapshot snapshot)
    {
        Rules = new SessionBoardRules(session);
        Snapshot = snapshot;
    }

    public void Clear()
    {
        Rules = null;
        Snapshot = null;
    }
}
