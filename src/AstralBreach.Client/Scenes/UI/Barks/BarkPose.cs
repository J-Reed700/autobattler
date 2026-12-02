namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>How a bark's toast looks at one moment.</summary>
/// <param name="Alpha">The toast's opacity, from 0 to 1.</param>
/// <param name="SlideX">How far the toast sits from its resting place, outward from the battlefield's centre.</param>
internal readonly record struct BarkPose(float Alpha, float SlideX);
