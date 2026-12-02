using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The commander as the run end's identity tray shows them.</summary>
/// <param name="Id">The commander, whom the final boss trophy dresses.</param>
/// <param name="PortraitUnit">The unit whose portrait stands for the commander.</param>
/// <param name="Initial">The letter shown in the portrait's place when it has no art.</param>
/// <param name="Name">The commander's name and title.</param>
/// <param name="Meta">The faction, the hull, the breach depth and the elites slain.</param>
internal sealed record RunEndCommanderModel(CommanderDefId Id, UnitDefId PortraitUnit, string Initial, string Name, string Meta);
