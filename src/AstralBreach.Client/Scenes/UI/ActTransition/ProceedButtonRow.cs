using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>The primary call to action: ADVANCE TO NEXT ACT, or at the Act 3 Breach Threshold, EXTRACT or DESCEND.</summary>
internal sealed class ProceedButtonRow
{
    private readonly Action _proceed;
    private readonly Action _extract;
    private readonly HBoxContainer _host;

    /// <summary>Builds the row into <paramref name="rootCol"/>, empty until shown; its buttons call <paramref name="proceed"/> or <paramref name="extract"/>.</summary>
    public ProceedButtonRow(VBoxContainer rootCol, Action proceed, Action extract)
    {
        ArgumentNullException.ThrowIfNull(rootCol);
        ArgumentNullException.ThrowIfNull(proceed);
        ArgumentNullException.ThrowIfNull(extract);
        _proceed = proceed;
        _extract = extract;

        // Primary CTA Row
        _host = new HBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = Control.MouseFilterEnum.Pass
        };
        _host.AddThemeConstantOverride("separation", 18);
        rootCol.AddChild(_host);
    }

    /// <summary>Populates the CTA row for advancing to the next act.</summary>
    public void ShowAdvance()
    {
        NodeChildren.Clear(_host);

        Button proceedBtn = AstralUiKit.CreatePrimaryButton("ADVANCE TO NEXT ACT", minHeight: 48f, fontSize: 15);
        proceedBtn.CustomMinimumSize = new Vector2(340f, 48f);
        proceedBtn.Pressed += _proceed;
        _host.AddChild(proceedBtn);
    }

    /// <summary>Populates the CTA row for the Act 3 Breach Threshold decision: extract for a standard victory or descend.</summary>
    public void ShowBreachThreshold()
    {
        NodeChildren.Clear(_host);

        Button extractBtn = AstralUiKit.CreateSecondaryButton("EXTRACT · CLAIM VICTORY", minHeight: 48f, fontSize: 14);
        extractBtn.CustomMinimumSize = new Vector2(280f, 48f);
        extractBtn.Pressed += _extract;
        _host.AddChild(extractBtn);

        Button descendBtn = AstralUiKit.CreatePrimaryButton("DESCEND INTO MYTHIC BREACH", minHeight: 48f, fontSize: 15);
        descendBtn.CustomMinimumSize = new Vector2(320f, 48f);
        descendBtn.Pressed += _proceed;
        _host.AddChild(descendBtn);
    }
}
