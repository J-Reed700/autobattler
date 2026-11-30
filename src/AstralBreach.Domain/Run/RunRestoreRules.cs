using AstralBreach.Domain.Content;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Domain.Run;

/// <summary>
/// What a run restored from a memento is checked against: every rule is one the run itself keeps while it is played,
/// so a damaged or hand-edited save is refused here instead of starting play somewhere no player could be.
/// </summary>
internal static class RunRestoreRules
{
    /// <summary>
    /// The room the memento is in, once it keeps every rule. The state rules run before the content check, so a save
    /// that is both damaged and out of date is reported as damaged: no content update could make it playable.
    /// </summary>
    /// <exception cref="UnreachableStateException">The memento holds a state no run can reach.</exception>
    /// <exception cref="UnknownContentException">The memento or map refers to content <paramref name="content"/> doesn't define.</exception>
    public static RunRoom CheckedRoom(RunMemento memento, ActMap map, IContentDefinitions content)
    {
        RunProgressRules.Check(memento, map);
        RunDeckRules.Check(memento);
        RunUpgradeLevelRules.Check(memento);
        RunMapRules.Check(memento, map);
        RunRoom room = RunPhaseRules.CheckedRoom(memento, map);
        RunRewardRules.Check(memento, map);
        RunRoomRules.Check(memento);
        RunCardKindRules.Check(memento, content);
        RunContentReferences.Check(memento, map, content);
        return room;
    }
}
