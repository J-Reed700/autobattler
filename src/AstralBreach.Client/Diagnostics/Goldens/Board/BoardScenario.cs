namespace AstralBreach.Client.Diagnostics.Goldens.Board;

/// <summary>The board golden's scenario, in the order the parts run.</summary>
internal sealed class BoardScenario
{
    private readonly BoardStage _stage;

    public BoardScenario(BoardStage stage)
    {
        _stage = stage;
    }

    public IEnumerable<GoldenCue> Play() =>
        new BoardOpening(_stage).Play()
            .Concat(new BoardPointing(_stage).Play())
            .Concat(new BoardTargeting(_stage).Play())
            .Concat(new BoardPlacement(_stage).Play())
            .Concat(new BoardCommanderStep(_stage).Play())
            .Concat(new BoardEffects(_stage).Play())
            .Concat(new BoardThemes(_stage).Play())
            .Concat(new BoardPulses(_stage).Play())
            .Concat(new BoardSecondBoard(_stage).Play())
            .Concat(new BoardSacrifice(_stage).Play())
            .Concat(new BoardCosmetics(_stage).Play())
            .Concat(new BoardRimColors(_stage).Play())
            .Concat(new BoardStandeeChanges(_stage).Play())
            .Concat(new BoardStandeeMoves(_stage).Play())
            .Concat(new BoardCloseCalls(_stage).Play())
            .Concat(new BoardColossal(_stage).Play());
}
