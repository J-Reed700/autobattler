using Godot;

namespace AstralBreach.Client.Scenes.UI.Parts;

/// <summary>Empties a container a screen rebuilds from the latest snapshot.</summary>
public static class NodeChildren
{
    /// <summary>
    /// Detaches every child of <paramref name="container"/> and frees it. Detaching first takes the old children out
    /// of the layout and the child list at once, so the rebuilt children never share the container with them while the
    /// frees wait for the end of the frame.
    /// </summary>
    public static void Clear(Node container)
    {
        ArgumentNullException.ThrowIfNull(container);
        foreach (Node child in container.GetChildren())
        {
            container.RemoveChild(child);
            child.QueueFree();
        }
    }
}
