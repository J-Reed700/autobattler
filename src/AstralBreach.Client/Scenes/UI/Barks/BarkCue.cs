using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Barks;

/// <summary>A bark to show: who says it, the stage their portrait shows, what they say, the accent it shows in, and any commander cosmetics.</summary>
/// <param name="PortraitId">The unit whose portrait shows beside the bark, when the art has one.</param>
/// <param name="PortraitStage">The stage the portrait beside the bark shows.</param>
/// <param name="Speaker">The tag the bark goes out under.</param>
/// <param name="Line">The line, as the toast shows it.</param>
/// <param name="Accent">The accent of the toast's edge, border, portrait frame and speaker.</param>
/// <param name="Cosmetics">Equipped commander cosmetics when the player commander speaks.</param>
internal sealed record BarkCue(UnitDefId PortraitId, PromotionStage PortraitStage, string Speaker, string Line, Color Accent, CommanderCosmeticLook Cosmetics);
