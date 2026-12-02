using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The cybernetic gear a unit or card carries: a heading over a card for each item.</summary>
internal static class DossierGear
{
    /// <summary>Adds the cards of <paramref name="gear"/> to the end of <paramref name="content"/>; nothing for no gear.</summary>
    public static void AddTo(VBoxContainer content, IReadOnlyList<DossierSubCardModel> gear)
    {
        if (gear.Count == 0)
        {
            return;
        }

        content.AddChild(DossierLabels.SectionHeader(DossierText.GearHeader));
        foreach (DossierSubCardModel item in gear)
        {
            content.AddChild(DossierSubCard.Create(item));
        }
    }
}
