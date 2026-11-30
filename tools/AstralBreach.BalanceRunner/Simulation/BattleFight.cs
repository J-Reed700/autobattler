using AstralBreach.Application.Ports;

namespace AstralBreach.BalanceRunner.Simulation;

/// <summary>Fights one battle for the bot; the trial runners take it so a test can stand in for the battle itself.</summary>
internal delegate BattleTrialOutcome BattleFight(IContentCatalog catalog, BattleRunRequest request);
