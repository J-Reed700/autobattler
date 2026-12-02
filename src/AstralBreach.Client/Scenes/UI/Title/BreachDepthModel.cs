namespace AstralBreach.Client.Scenes.UI.Title;

/// <summary>What the breach depth column shows of the depth picked.</summary>
/// <param name="Badge">The stepper's badge, e.g. "DEPTH 4 — ACCELERATED WAVES".</param>
/// <param name="Summary">The depth's rules, with the glossary's keywords.</param>
/// <param name="Tier">How deep the depth reads, which colors the badge.</param>
/// <param name="CanGoShallower">Whether the stepper's - button is enabled.</param>
/// <param name="CanGoDeeper">Whether the stepper's + button is enabled.</param>
internal sealed record BreachDepthModel(string Badge, string Summary, BreachDepthTier Tier, bool CanGoShallower, bool CanGoDeeper);
