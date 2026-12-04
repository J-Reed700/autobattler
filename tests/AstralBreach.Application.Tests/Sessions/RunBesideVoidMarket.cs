using AstralBreach.Application.Services;
using AstralBreach.Application.Tests.Persistence;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Application.Tests.Sessions;

/// <summary>A saved run, resumed one step from a Void Market with the salvage to shop in it.</summary>
internal sealed class RunBesideVoidMarket
{
    private readonly MapNodeId _marketNode;

    public RunBesideVoidMarket(RealContentFixture content, RunSaveFile save, ulong seed, int salvage)
    {
        content.StartRun(save.Repository, seed);
        TestHelpers.SaveEditedRun(save.Repository, m => m with { Resources = m.Resources with { Salvage = salvage } });
        _marketNode = TestHelpers.SaveRunNextToRoom(save.Repository, MapNodeType.VoidMarket);
        Session = content.Resume(save.Repository);
    }

    public RunSession Session { get; }

    /// <summary>Steps into the market, which opens its shop.</summary>
    public void Enter() => Assert.Equal(RunOperationError.None, Session.SelectMapNode(_marketNode).Error);
}
