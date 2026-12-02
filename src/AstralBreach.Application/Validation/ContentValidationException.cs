using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Validation;

/// <summary>
/// Thrown at startup when content is broken. The message lists every problem, so one failed start
/// shows everything that needs fixing.
/// </summary>
public sealed class ContentValidationException : Exception
{
    public ContentValidationException(IReadOnlyList<ContentProblem> problems)
        : base(FormatMessage(problems))
    {
        Problems = problems;
    }

    public IReadOnlyList<ContentProblem> Problems { get; }

    private static string FormatMessage(IReadOnlyList<ContentProblem> problems)
    {
        ArgumentNullException.ThrowIfNull(problems);
        IEnumerable<string> lines = problems.Select(p => "  " + p);
        return $"Content validation found {problems.Count} problem(s):{Environment.NewLine}" +
               string.Join(Environment.NewLine, lines);
    }
}
