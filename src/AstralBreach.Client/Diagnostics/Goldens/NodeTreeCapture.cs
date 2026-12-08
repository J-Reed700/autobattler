using Godot;

namespace AstralBreach.Client.Diagnostics.Goldens;

/// <summary>One walk of a node subtree into its golden blocks; see <see cref="NodeTreeDump"/> for the form.</summary>
internal sealed class NodeTreeCapture
{
    // Godot names a node it named itself "@Class@N", with N counting every node made so far, so the name says how
    // much ran before rather than what the node is. Such names read as this marker; the index keeps the position.
    private const char AutoNamePrefix = '@';
    private const string AutoNameMarker = "~";

    private readonly Node _root;
    private readonly PropertyDefaults _defaults;
    private readonly ResourceText _resources;

    public NodeTreeCapture(Node root, PropertyDefaults defaults, ShaderUniformDefaults shaderDefaults)
    {
        _root = root;
        _defaults = defaults;
        _resources = new ResourceText(defaults, shaderDefaults, PathOf);
    }

    /// <summary>The blocks of the root and every node under it in tree order, then the resources they refer to.</summary>
    public GoldenState Run()
    {
        var blocks = new List<GoldenBlock>();
        var referenced = new List<Resource>();
        Visit(_root, blocks, referenced);
        return new GoldenState(blocks, _resources.BlocksOf(referenced));
    }

    private void Visit(Node node, List<GoldenBlock> blocks, List<Resource> referenced)
    {
        string path = PathOf(node);
        IReadOnlyList<KeyValuePair<string, string>> facts = Facts(node);
        PropertyText[] properties =
        [
            .. _defaults.Changed(node, _resources.DescribeObject)
                .Where(p => p.Name != NodeFacts.Visible && facts.All(f => f.Key != p.Name)),
        ];
        IEnumerable<string> lines = facts.Select(f => $"  {f.Key} = {f.Value}").Concat(properties.Select(p => $"  {p.Name} = {p.Text}"));
        blocks.Add(new GoldenBlock(path, string.Join('\n', lines.Prepend(Header(node, path)))));
        referenced.AddRange(properties.SelectMany(p => ResourceText.ResourcesIn(p.Value)));
        foreach (Node child in node.GetChildren())
        {
            Visit(child, blocks, referenced);
        }
    }

    private static IReadOnlyList<KeyValuePair<string, string>> Facts(Node node) => node switch
    {
        Node3D spatial => NodeFacts.Of(spatial),
        Control control => NodeFacts.Of(control),
        _ => [],
    };

    private static string Header(Node node, string path)
    {
        string engineClass = node.GetClass();
        string scriptClass = node.GetType().Name;
        string type = scriptClass == engineClass ? engineClass : $"{engineClass} ({scriptClass})";
        string queued = node.IsQueuedForDeletion() ? " queued-for-deletion" : string.Empty;
        return $"node {path} {type}{NodeFacts.Visibility(node)}{queued}";
    }

    private string PathOf(Node node)
    {
        if (node == _root)
        {
            return "/" + NameOf(node);
        }

        Node? parent = node.GetParent();
        return parent is not null && _root.IsAncestorOf(node)
            ? $"{PathOf(parent)}/[{node.GetIndex()}]{NameOf(node)}"
            : $"outside {VariantText.Text(node.Name.ToString())}";
    }

    private static string NameOf(Node node)
    {
        string name = node.Name.ToString();
        return name.StartsWith(AutoNamePrefix) ? AutoNameMarker : name;
    }
}
