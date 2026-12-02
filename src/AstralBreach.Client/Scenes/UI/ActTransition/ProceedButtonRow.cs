using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The primary call to action: the centered ADVANCE TO NEXT ACT button.</summary>
internal sealed class ProceedButtonRow
{
    private readonly Action _proceed;
    private readonly HBoxContainer _host;

    /// <summary>Builds the row into <paramref name="rootCol"/>, empty until shown; its button calls <paramref name="proceed"/>.</summary>
    public ProceedButtonRow(VBoxContainer rootCol, Action proceed)
    {
        ArgumentNullException.ThrowIfNull(rootCol);
        ArgumentNullException.ThrowIfNull(proceed);
        _proceed = proceed;

        // Primary CTA Row
        _host = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        rootCol.AddChild(_host);
    }

    /// <summary>Puts a fresh ADVANCE TO NEXT ACT button in the row.</summary>
    public void Show()
    {
        NodeChildren.Clear(_host);

        Button proceedBtn = AstralUiKit.CreatePrimaryButton("ADVANCE TO NEXT ACT", minHeight: 48f, fontSize: 15);
        proceedBtn.CustomMinimumSize = new Vector2(340f, 48f);
        proceedBtn.Pressed += _proceed;
        _host.AddChild(proceedBtn);
    }
}
