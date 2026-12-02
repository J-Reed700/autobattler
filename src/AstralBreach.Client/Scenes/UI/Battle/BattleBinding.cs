using AstralBreach.Application.Ports;
using AstralBreach.Application.Services;
using AstralBreach.Client.Presentation;

namespace AstralBreach.Client.Scenes.UI.Battle;

/// <summary>The run a battle screen is bound to, and what it was bound with.</summary>
/// <param name="Run">The run whose battle, or whose battle's reward, the screen shows.</param>
/// <param name="Catalog">The game's content, behind the definitions the snapshots name.</param>
/// <param name="Sfx">The game's sound effects; null where the screen plays none.</param>
/// <param name="Presenter">Asks the run for what the screen does to it, settling the ended battle too, and reports each refusal.</param>
internal sealed record BattleBinding(
    RunSession Run,
    IContentCatalog Catalog,
    SfxManager? Sfx,
    BattleRunPresenter Presenter);
