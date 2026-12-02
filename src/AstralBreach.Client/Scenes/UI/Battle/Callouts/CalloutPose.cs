namespace AstralBreach.Client.Scenes.UI.Battle.Callouts;

/// <summary>Where the moment callout is in its motion.</summary>
/// <param name="Scale">The panel's scale, about its center.</param>
/// <param name="Alpha">The callout's opacity.</param>
/// <param name="Drift">How far the callout sits below its place, in pixels: it rises while it fades, so this goes negative.</param>
internal readonly record struct CalloutPose(float Scale, float Alpha, float Drift);
