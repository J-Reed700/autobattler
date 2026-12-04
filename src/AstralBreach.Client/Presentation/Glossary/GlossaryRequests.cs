using Godot;

namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>Where a control asks for a glossary entry to be shown: up its ancestors, to the nearest that answers.</summary>
public static class GlossaryRequests
{
    /// <summary>
    /// Asks the nearest ancestor of <paramref name="source"/> that is an <see cref="IGlossaryRequestHandler"/> to open
    /// the entry <paramref name="keywordId"/> names.
    /// </summary>
    /// <exception cref="ArgumentException">The id is blank.</exception>
    /// <exception cref="KeyNotFoundException">The glossary has no entry of that name.</exception>
    /// <exception cref="InvalidOperationException">No ancestor of <paramref name="source"/> answers glossary requests.</exception>
    public static void Open(Node source, string keywordId)
    {
        ArgumentNullException.ThrowIfNull(source);
        string entryId = GlossaryLookup.Get(keywordId).Id;

        for (Node? node = source.GetParent(); node is not null; node = node.GetParent())
        {
            if (node is IGlossaryRequestHandler handler)
            {
                handler.OpenGlossary(entryId);
                return;
            }
        }

        throw new InvalidOperationException($"No ancestor of {source.GetPath()} answers glossary requests, so '{keywordId}' cannot be opened.");
    }

    /// <summary>
    /// Makes a left press on <paramref name="source"/> run <paramref name="onPress"/>, then open the entry
    /// <paramref name="glossaryId"/> names as <see cref="Open"/> does, and keep the press from reaching what lies beneath.
    /// </summary>
    public static void OpenOnClick(Control source, string glossaryId, Action onPress)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(onPress);
        source.GuiInput += @event =>
        {
            if (@event is InputEventMouseButton { Pressed: true, ButtonIndex: MouseButton.Left })
            {
                onPress();
                Open(source, glossaryId);
                source.AcceptEvent();
            }
        };
    }
}
