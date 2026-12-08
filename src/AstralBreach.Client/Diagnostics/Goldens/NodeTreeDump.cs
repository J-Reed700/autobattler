using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>
/// The canonical text of a node subtree, the one form every client golden compares: 3D views and Control screens
/// alike. Each node is a block keyed by its tree position, holding its type, its visibility, the facts its kind always
/// shows (a Node3D's transform; a Control's position, size and minimum size after layout) and every stored property
/// that differs from a fresh node of its engine class: text, theme overrides, modulate colours, meshes, materials,
/// lights, cameras and environments all come through that one rule. Resources are content-addressed blocks.
/// </summary>
internal sealed class NodeTreeDump
{
    // Defaults outlive a capture: each engine class's fresh instance and each shader's uniform defaults are parsed once per golden run.
    private readonly PropertyDefaults _defaults = new(new StoredProperties());
    private readonly ShaderUniformDefaults _shaderDefaults = new();

    /// <summary>The state of <paramref name="root"/> and every node under it, in tree order.</summary>
    public GoldenState Capture(Node root)
    {
        ArgumentNullException.ThrowIfNull(root);
        return new NodeTreeCapture(root, _defaults, _shaderDefaults).Run();
    }
}
