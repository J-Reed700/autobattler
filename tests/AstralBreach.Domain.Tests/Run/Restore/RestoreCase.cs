using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;
using AstralBreach.Domain.Run;

namespace AstralBreach.Domain.Tests.Run.Restore;

/// <summary>
/// A state no run reaches, made by breaking one rule of a state <see cref="RestoreFixture"/> restores, and the part of
/// the restore's message that names that rule; matching the message proves the rule itself refused it.
/// </summary>
/// <param name="Name">Names the case, so a failing row says which rule.</param>
/// <param name="Message">Part of the message refusing the state.</param>
/// <param name="State">Builds the damaged memento and the map it is restored on.</param>
internal sealed record RestoreCase(string Name, string Message, Func<(RunMemento Memento, ActMap Map)> State)
{
    /// <summary>A case restored on the fixture's map.</summary>
    public static RestoreCase OnMap(string name, string message, Func<RunMemento> memento) =>
        new(name, message, () => (memento(), RestoreFixture.Map));

    /// <summary>A case restored on the fixture's map with the node of <paramref name="type"/> changed.</summary>
    public static RestoreCase OnMapWithNode(
        string name, string message, Func<RunMemento> memento, MapNodeType type, Func<MapNode, MapNode> change) =>
        new(name, message, () => (memento(), RestoreFixture.MapWithNode(type, change)));

    public void AssertRefused()
    {
        (RunMemento memento, ActMap map) = State();

        UnreachableStateException error = Assert.Throws<UnreachableStateException>(() => RestoreFixture.Restore(memento, map));

        Assert.Contains(Message, error.Message, StringComparison.Ordinal);
    }

    public void AssertRefusedAsUnknownContent()
    {
        (RunMemento memento, ActMap map) = State();

        UnknownContentException error = Assert.Throws<UnknownContentException>(() => RestoreFixture.Restore(memento, map));

        Assert.Contains(Message, error.Message, StringComparison.Ordinal);
    }
}
