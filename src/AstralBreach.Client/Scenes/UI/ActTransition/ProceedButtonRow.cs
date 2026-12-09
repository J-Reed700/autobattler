using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Presentation;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Domain.Primitives;
using Godot;

namespace AstralBreach.Client.Scenes.UI.ActTransition;

/// <summary>
/// The primary call to action: ADVANCE TO NEXT ACT, the Act 3 Breach Threshold decision, or the Act 4 Void Portal
/// decision (extract for Mythic Victory or enter the Void Dimension).
/// </summary>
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

    /// <summary>Populates the row for <paramref name="threshold"/>: an extract button when it offers extraction, then the way on.</summary>
    public void Show(ActTransitionThresholdSnapshot threshold)
    {
        ArgumentNullException.ThrowIfNull(threshold);
        NodeChildren.Clear(_host);
        if (threshold.CanExtract)
        {
            (string label, float minWidth) = ExtractLabel(threshold.Kind);
            AddButton(AstralUiKit.CreateSecondaryButton(label, minHeight: 48f, fontSize: 14), minWidth, _extract);
        }

        (Button onward, float onwardWidth) = OnwardButton(threshold.Kind);
        AddButton(onward, onwardWidth, _proceed);
    }

    private static (string Label, float MinWidth) ExtractLabel(ActTransitionKind kind) => kind switch
    {
        ActTransitionKind.BreachThreshold => ("EXTRACT · CLAIM VICTORY", 280f),
        ActTransitionKind.VoidPortal => ("EXTRACT · CLAIM MYTHIC VICTORY", 310f),
        ActTransitionKind.Standard => throw new InvalidOperationException("A standard act transition has no extract button to label."),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown act transition kind.")
    };

    private static (Button Button, float MinWidth) OnwardButton(ActTransitionKind kind) => kind switch
    {
        ActTransitionKind.Standard => (AstralUiKit.CreatePrimaryButton("ADVANCE TO NEXT ACT", minHeight: 48f, fontSize: 15), 340f),
        ActTransitionKind.BreachThreshold => (AstralUiKit.CreatePrimaryButton("DESCEND INTO MYTHIC BREACH", minHeight: 48f, fontSize: 15), 320f),
        ActTransitionKind.VoidPortal => (
            AstralUiKit.CreateActionButton("ENTER THE VOID PORTAL", ActTransitionPalette.VoidPortalMagenta, minHeight: 48f, fontSize: 15, primary: true),
            320f),
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown act transition kind.")
    };

    private void AddButton(Button button, float minWidth, Action onPressed)
    {
        button.CustomMinimumSize = new Vector2(minWidth, 48f);
        button.Pressed += onPressed;
        _host.AddChild(button);
    }
}
