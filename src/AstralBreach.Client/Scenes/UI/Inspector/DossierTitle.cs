using Godot;

namespace AstralBreach.Client.Scenes.UI.Inspector;

/// <summary>The rows that head a dossier: a row holding a portrait or costs, beside a column holding the eyebrow and name.</summary>
internal static class DossierTitle
{
    /// <summary>The title row, its items <paramref name="separation"/> apart.</summary>
    public static HBoxContainer Row(int separation)
    {
        var row = new HBoxContainer { MouseFilter = Control.MouseFilterEnum.Ignore };
        row.AddThemeConstantOverride("separation", separation);
        return row;
    }

    /// <summary>The column holding the eyebrow over the name, <paramref name="separation"/> apart.</summary>
    public static VBoxContainer Column(int separation)
    {
        var column = new VBoxContainer
        {
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            SizeFlagsVertical = Control.SizeFlags.ShrinkCenter,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        column.AddThemeConstantOverride("separation", separation);
        return column;
    }
}
