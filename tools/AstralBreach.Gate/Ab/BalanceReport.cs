using System.Collections.Immutable;

namespace AstralBreach.Gate.Ab;

/// <summary>The balance runner's report, read into its tables and the lines between them.</summary>
internal sealed record BalanceReport(ImmutableArray<ReportTable> Tables, ImmutableArray<ReportNote> Notes);
