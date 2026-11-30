namespace AstralBreach.Domain.Run;

public sealed record RunOperationResult(bool Success, string? Message = null)
{
    public static RunOperationResult Ok(string? message = null) => new(true, message);
    public static RunOperationResult Fail(string message) => new(false, message);
}
