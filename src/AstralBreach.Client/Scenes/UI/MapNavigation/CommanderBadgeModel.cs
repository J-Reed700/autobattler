using AstralBreach.Domain.Primitives;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>The header bar's commander.</summary>
/// <param name="Portrait">The unit whose portrait the badge shows.</param>
/// <param name="Name">The commander's name.</param>
/// <param name="Tooltip">The name with the commander's title, or the name alone for a commander without one.</param>
internal sealed record CommanderBadgeModel(UnitDefId Portrait, string Name, string Tooltip);
