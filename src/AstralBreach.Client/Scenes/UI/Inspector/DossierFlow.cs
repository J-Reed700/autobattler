using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>A wrapping row of keyword badges: a unit's tags, traits or statuses, or a card's keywords.</summary>
internal static class DossierFlow
{
    /// <summary>An empty row, its badges 4 apart each way.</summary>
    public static HFlowContainer Create()
    {
        var flow = new HFlowContainer { MouseFilter = Control.MouseFilterEnum.Pass };
        flow.AddThemeConstantOverride("h_separation", 4);
        flow.AddThemeConstantOverride("v_separation", 4);
        return flow;
    }

    /// <summary>Adds a badge for each of <paramref name="badges"/> to the end of <paramref name="flow"/>.</summary>
    public static void Fill(HFlowContainer flow, IReadOnlyList<DossierBadgeModel> badges)
    {
        foreach (DossierBadgeModel badge in badges)
        {
            flow.AddChild(DossierBadge.Create(badge));
        }
    }

    /// <summary>Adds a row of <paramref name="badges"/> to the end of <paramref name="parent"/>.</summary>
    public static void AddTo(Container parent, IReadOnlyList<DossierBadgeModel> badges)
    {
        HFlowContainer flow = Create();
        parent.AddChild(flow);
        Fill(flow, badges);
    }
}
