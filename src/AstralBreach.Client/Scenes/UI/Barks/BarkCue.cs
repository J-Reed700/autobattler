using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>A bark to show: who says it, the visual stage of their portrait, what they say, and the accent it shows in.</summary>
/// <param name="PortraitId">The unit whose portrait shows beside the bark, when the art has one.</param>
/// <param name="PortraitStage">The visual promotion stage of the portrait shown beside the bark.</param>
/// <param name="Speaker">The tag the bark goes out under.</param>
/// <param name="Line">The line, as the toast shows it.</param>
/// <param name="Accent">The accent of the toast's edge, border, portrait frame and speaker.</param>
internal sealed record BarkCue(UnitDefId PortraitId, PromotionStage PortraitStage, string Speaker, string Line, Color Accent);
