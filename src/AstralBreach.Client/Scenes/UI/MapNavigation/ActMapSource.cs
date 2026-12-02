using AstralBreach.Application.Ports;
using AstralBreach.Application.Snapshots;

namespace AstralBreach.Client.Scenes.UI.MapNavigation;

/// <summary>What the act map was last asked to show.</summary>
/// <param name="Run">The run, standing on its act's star chart.</param>
/// <param name="Catalog">The content the run's encounters, events and units come from.</param>
internal sealed record ActMapSource(RunSnapshot Run, IContentCatalog Catalog);
