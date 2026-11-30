using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// What a node dump always shows for a kind of node, default or not: whether it is visible, where a 3D node stands,
/// and where a Control landed after layout. A Control's position and size come from its anchors, offsets and parent,
/// and its minimum size from its content and theme, so they show what layout made of the stored properties.
/// </summary>
internal static class NodeFacts
{
    /// <summary>The stored property the header's visibility already shows.</summary>
    public const string Visible = "visible";

    public static string Visibility(Node node) => node switch
    {
        Node3D spatial => spatial.Visible ? " visible" : " hidden",
        CanvasItem item => item.Visible ? " visible" : " hidden",
        CanvasLayer layer => layer.Visible ? " visible" : " hidden",
        Window window => window.Visible ? " visible" : " hidden",
        _ => string.Empty,
    };

    public static IReadOnlyList<KeyValuePair<string, string>> Of(Node3D node) =>
        [new("transform", VariantText.Transform3DText(node.Transform))];

    public static IReadOnlyList<KeyValuePair<string, string>> Of(Control control) =>
    [
        new("position", VariantText.Vector(control.Position)),
        new("size", VariantText.Vector(control.Size)),
        new("minimum_size", VariantText.Vector(control.GetCombinedMinimumSize())),
    ];
}
