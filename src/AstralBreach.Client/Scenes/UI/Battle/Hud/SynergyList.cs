using System.Globalization;
using AstralBreach.Application.Rules;
using AstralBreach.Application.Snapshots;
using AstralBreach.Client.Scenes.UI.Parts;
using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Battle.Hud;

/// <summary>One side's trait synergies in the drawer: a row per synergy, or a hint while there is none.</summary>
internal sealed class SynergyList
{
    private readonly VBoxContainer _list;
    private readonly BattleScreenState _state;
    private TraitRowLook[]? _rendered;
    private bool _showingHint;

    /// <param name="list">The column the rows are drawn into.</param>
    /// <param name="state">The bound battle, which the rows' tooltips read.</param>
    public SynergyList(VBoxContainer list, BattleScreenState state)
    {
        _list = list;
        _state = state;
    }

    /// <summary>Empties the list, with no hint.</summary>
    public void Clear()
    {
        _rendered = null;
        _showingHint = false;
        NodeChildren.Clear(_list);
    }

    /// <summary>Shows a row per synergy in <paramref name="traits"/>, or the hint when there is none, skipping rebuilds when unchanged.</summary>
    public void Show(IReadOnlyList<TraitSynergySnapshot> traits)
    {
        ArgumentNullException.ThrowIfNull(traits);
        if (traits.Count == 0)
        {
            if (!_showingHint)
            {
                ShowHint();
            }

            return;
        }

        var looks = BuildLooks(traits);
        if (!_showingHint && _rendered is not null && Matches(_rendered, looks))
        {
            return;
        }

        Clear();
        _rendered = looks;
        foreach (TraitRowLook look in looks)
        {
            TraitRow.AddTo(_list, look, _state);
        }
    }

    private void ShowHint()
    {
        Clear();
        TraitFigures figures = RuleFigures.Current.Traits;
        var hint = new Label
        {
            Text = string.Create(
                CultureInfo.InvariantCulture,
                $"Deploy allies to activate {figures.Tier1Threshold}/{figures.Tier2Threshold} trait synergies."),
            AutowrapMode = TextServer.AutowrapMode.WordSmart
        };
        AstralUiKit.StyleBodyLabel(hint, 11, AstralPalette.TextDim);
        _list.AddChild(hint);
        _showingHint = true;
    }

    private static TraitRowLook[] BuildLooks(IReadOnlyList<TraitSynergySnapshot> traits)
    {
        var looks = new TraitRowLook[traits.Count];
        for (int i = 0; i < traits.Count; i++)
        {
            looks[i] = TraitRowLook.For(traits[i]);
        }

        return looks;
    }

    private static bool Matches(TraitRowLook[] previous, TraitRowLook[] current)
    {
        if (previous.Length != current.Length)
        {
            return false;
        }

        for (int i = 0; i < previous.Length; i++)
        {
            if (previous[i] != current[i])
            {
                return false;
            }
        }

        return true;
    }
}
