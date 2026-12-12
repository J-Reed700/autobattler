namespace AstralBreach.Gate.Ab;

/// <summary>A line of the balance report that is neither a heading nor part of a table, such as a legend or a median.</summary>
internal sealed record ReportNote(string Section, string Text);
