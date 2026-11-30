namespace AstralBreach.Application.Tests.Persistence.GeneratedSaves;

/// <summary>One damaged copy of a JSON file.</summary>
/// <param name="Name">The damage and the node it applies to, e.g. <c>null:/RecentRuns/0/RunId</c>.</param>
/// <param name="Shape">
/// The same damage on the generic path, with array indices as <c>[]</c> (<c>null:/RecentRuns/[]/RunId</c>), so a
/// caller can keep one variant per kind of damage instead of one per list element.
/// </param>
internal sealed record JsonTreeVariant(string Name, string Shape);
