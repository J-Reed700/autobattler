using AstralBreach.Application.Ports;

namespace AstralBreach.Application.Validation;

public sealed class ContentValidationReport
{
    public ContentValidationReport(IReadOnlyList<ContentProblem> problems)
    {
        Problems = problems ?? throw new ArgumentNullException(nameof(problems));
    }

    public IReadOnlyList<ContentProblem> Problems { get; }

    public bool IsValid => Problems.Count == 0;

    public void ThrowIfInvalid()
    {
        if (!IsValid)
        {
            throw new ContentValidationException(Problems);
        }
    }
}
