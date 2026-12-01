using Godot;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Where a control asks for a glossary entry to be shown: up its ancestors, to the nearest that answers.</summary>
public static class GlossaryRequests
{
    /// <summary>
    /// Asks the nearest ancestor of <paramref name="source"/> that is an <see cref="IGlossaryRequestHandler"/> to open
    /// the entry <paramref name="keywordId"/> names. A blank id asks for nothing.
    /// </summary>
    /// <exception cref="InvalidOperationException">No ancestor of <paramref name="source"/> answers glossary requests.</exception>
    public static void Open(Node source, string keywordId)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (string.IsNullOrWhiteSpace(keywordId))
        {
            return;
        }

        for (Node? node = source.GetParent(); node is not null; node = node.GetParent())
        {
            if (node is IGlossaryRequestHandler handler)
            {
                handler.OpenGlossary(keywordId.Trim());
                return;
            }
        }

        throw new InvalidOperationException($"No ancestor of {source.GetPath()} answers glossary requests, so '{keywordId}' cannot be opened.");
    }
}
