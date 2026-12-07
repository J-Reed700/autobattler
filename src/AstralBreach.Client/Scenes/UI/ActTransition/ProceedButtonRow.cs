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

    /// <summary>Populates the CTA row for the transition's <paramref name="kind"/>.</summary>
    public void Show(ActTransitionKind kind)
    {
        NodeChildren.Clear(_host);

        switch (kind)
        {
            case ActTransitionKind.Standard:
                AddButton(AstralUiKit.CreatePrimaryButton("ADVANCE TO NEXT ACT", minHeight: 48f, fontSize: 15), 340f, _proceed);
                break;
            case ActTransitionKind.BreachThreshold:
                AddButton(AstralUiKit.CreateSecondaryButton("EXTRACT · CLAIM VICTORY", minHeight: 48f, fontSize: 14), 280f, _extract);
                AddButton(AstralUiKit.CreatePrimaryButton("DESCEND INTO MYTHIC BREACH", minHeight: 48f, fontSize: 15), 320f, _proceed);
                break;
            case ActTransitionKind.VoidPortal:
                AddButton(AstralUiKit.CreateSecondaryButton("EXTRACT · CLAIM MYTHIC VICTORY", minHeight: 48f, fontSize: 14), 310f, _extract);
                AddButton(
                    AstralUiKit.CreateActionButton("ENTER THE VOID PORTAL", ActTransitionPalette.VoidPortalMagenta, minHeight: 48f, fontSize: 15, primary: true),
                    320f,
                    _proceed);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown act transition kind.");
        }
    }

    private void AddButton(Button button, float minWidth, Action onPressed)
    {
        button.CustomMinimumSize = new Vector2(minWidth, 48f);
        button.Pressed += onPressed;
        _host.AddChild(button);
    }
}
