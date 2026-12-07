using AstralBreach.Client.Presentation;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>The top bar's crisp 36x36 framed commander avatar square, tinted toward the commander's faction and cosmetics.</summary>
internal sealed class CommanderPortrait
{
    private readonly ArtLibrary _art;
    private readonly CosmeticPortraitFrame _frame;

    /// <summary>Builds the portrait at the end of <paramref name="row"/>.</summary>
    public CommanderPortrait(ArtLibrary art, HBoxContainer row)
    {
        _art = art;
        _frame = new CosmeticPortraitFrame(36.0f, AstralPalette.Hairline, margin: 1.0f);
        row.AddChild(_frame);
    }

    /// <summary>Shows the portrait of the commander's unit, <paramref name="unitDefId"/>, at <paramref name="stage"/>.</summary>
    public void Show(UnitDefId unitDefId, PromotionStage stage = PromotionStage.Base) =>
        _frame.SetPortrait(_art.GetUnitPortrait(unitDefId, stage));

    /// <summary>Frames the portrait in <paramref name="faction"/>'s color.</summary>
    public void ApplyTheme(Color faction) => _frame.SetDefaultBorder(BattleScreenPalette.PortraitBorder(faction));

    /// <summary>Applies the commander's equipped <paramref name="cosmetics"/> to the portrait frame.</summary>
    public void ApplyCosmetics(CommanderCosmeticLook cosmetics) => _frame.ApplyCosmetics(cosmetics);
}
