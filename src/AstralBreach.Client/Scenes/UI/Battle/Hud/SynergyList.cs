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

    /// <param name="list">The column the rows are drawn into.</param>
    /// <param name="state">The bound battle, which the rows' tooltips read.</param>
    public SynergyList(VBoxContainer list, BattleScreenState state)
    {
        _list = list;
        _state = state;
    }

    /// <summary>Empties the list, with no hint.</summary>
    public void Clear() => NodeChildren.Clear(_list);

    /// <summary>Shows a row per synergy in <paramref name="traits"/>, or the hint when there is none.</summary>
    public void Show(IReadOnlyList<TraitSynergySnapshot> traits)
    {
        Clear();
        if (traits.Count == 0)
        {
            var hint = new Label
            {
                Text = "Deploy allies to activate 2/4 trait synergies.",
                AutowrapMode = TextServer.AutowrapMode.WordSmart
            };
            AstralUiKit.StyleBodyLabel(hint, 11, AstralPalette.TextDim);
            _list.AddChild(hint);
            return;
        }

        foreach (TraitSynergySnapshot trait in traits)
        {
            TraitRow.AddTo(_list, TraitRowLook.For(trait), _state);
        }
    }
}
