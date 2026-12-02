using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Validation;

/// <summary>
/// The problems one validation run collects: those the load found, then those its checks add, each located by the
/// file its section came from. It holds no check of its own. One defect is one problem: nothing is reported at or
/// under a field the loader found missing or unreadable, since a check would only see that defect again, through
/// the stand-in or the absence the loader left in its place.
/// </summary>
internal sealed class ContentProblemLog
{
    private readonly IReadOnlyDictionary<string, string> _sources;
    private readonly IReadOnlyList<ContentProblem> _loadProblems;
    private readonly List<ContentProblem> _problems = [];

    public ContentProblemLog(IReadOnlyDictionary<string, string> sources, IReadOnlyList<ContentProblem> loadProblems)
    {
        _sources = sources;
        _loadProblems = loadProblems;
    }

    /// <summary>The location of <paramref name="section"/>, naming the file it came from.</summary>
    /// <exception cref="KeyNotFoundException">The loaded content does not say where the section came from.</exception>
    public string Section(string section) => ContentLocation.Of(_sources[section], section);

    /// <summary>The location of definition <paramref name="id"/> in <paramref name="section"/>, naming the file it came from.</summary>
    /// <exception cref="KeyNotFoundException">The loaded content does not say where the section came from.</exception>
    public string Owner(string section, string id) => ContentLocation.Of(_sources[section], section, id);

    public void Report(ContentProblemKind kind, string location, string value) =>
        Report(new ContentProblem(kind, location, value));

    /// <summary>Records <paramref name="problem"/> unless it lies at or under a field the loader found missing or unreadable.</summary>
    public void Report(ContentProblem problem)
    {
        if (!LoaderFoundMissingOrUnreadable(problem.Location))
        {
            _problems.Add(problem);
        }
    }

    /// <summary>
    /// The load problems, then every problem the checks found, so a problem at or under the place of a load
    /// problem is never hidden.
    /// </summary>
    // Not a collection expression: spreading a List compiles to CollectionsMarshal, and Application may not
    // reference System.Runtime.InteropServices (PureLayerAssemblyTests).
    public ContentValidationReport ToReport() => new(_loadProblems.Concat(_problems).ToList());

    // Only these say the field itself is absent, blank or unreadable. An unknown key reported at the same location
    // is another key whose name differs only in case, so it says nothing about this one. A field under one the
    // loader found missing, such as a stat of a unit whose stats are left out, is the stand-in's.
    public bool LoaderFoundMissingOrUnreadable(string location) =>
        _loadProblems.Any(loaded => IsAtOrUnder(location, loaded.Location)
            && loaded.Kind is ContentProblemKind.MissingEffectField or ContentProblemKind.WrongEffectFieldType
                or ContentProblemKind.MissingField or ContentProblemKind.MissingReference);

    /// <summary>Whether the loader reported a problem at exactly <paramref name="location"/>.</summary>
    public bool LoaderReportedAt(string location) =>
        _loadProblems.Any(loaded => loaded.Location == location);

    /// <summary>Whether the loader reported a problem in an element of the list at <paramref name="listLocation"/>.</summary>
    public bool LoaderReportedInStepOf(string listLocation) =>
        _loadProblems.Any(loaded => loaded.Location.StartsWith($"{listLocation}[", StringComparison.Ordinal));

    /// <summary>Whether the loader reported a problem that <paramref name="matches"/>.</summary>
    public bool LoaderReportedAny(Func<ContentProblem, bool> matches) => _loadProblems.Any(matches);

    private static bool IsAtOrUnder(string location, string field) =>
        location == field
        || location.StartsWith($"{field}.", StringComparison.Ordinal)
        || location.StartsWith($"{field}[", StringComparison.Ordinal);
}
