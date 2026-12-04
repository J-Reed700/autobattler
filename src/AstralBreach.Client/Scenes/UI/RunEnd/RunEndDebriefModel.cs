namespace AstralBreach.Client.Scenes.UI.RunEnd;

/// <summary>The run end's debrief block: a won run's commendation, or a lost run's post-mortem.</summary>
/// <param name="Victory">Whether it is a won run's commendation, edged in the strong hairline rather than in red.</param>
/// <param name="Header">The block's header.</param>
/// <param name="Summary">The block's account of the run.</param>
/// <param name="Events">The line under it: the breach depth's rules in force, or the fatal log's last entries; null hides it.</param>
internal sealed record RunEndDebriefModel(bool Victory, string Header, string Summary, string? Events);
