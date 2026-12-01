using AstralBreach.Client.Presentation;
using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The row of micro-tags under a dossier's title: its badges around one plain tag.</summary>
internal static class DossierTagRow
{
    /// <summary>Adds the row of <paramref name="tags"/> to the end of <paramref name="parent"/>.</summary>
    public static void AddTo(Container parent, DossierTagRowModel tags)
    {
        HFlowContainer row = DossierFlow.Create();
        parent.AddChild(row);
        DossierFlow.Fill(row, tags.Leading);
        row.AddChild(AstralUiKit.CreateBadge(tags.MicroTag, AstralPalette.TextMuted, fontSize: 9));
        DossierFlow.Fill(row, tags.Trailing);
    }
}
