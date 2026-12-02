namespace AstralBreach.Client.Diagnostics;

/// <summary>
/// Raised by smoke-test steps when the client did not behave as a player would expect.
/// The driver reports its message as the <c>SMOKE FAIL</c> reason.
/// <para>
/// It is an <see cref="InvalidOperationException"/> because it always describes client state that rules out the
/// next step, and because property getters such as <see cref="ClientScreens.Current"/> and
/// <see cref="RunProbe.Run"/> may throw that type (CA1065).
/// </para>
/// </summary>
public sealed class SmokeTestFailure : InvalidOperationException
{
    public SmokeTestFailure(string message)
        : base(message)
    {
    }

    public SmokeTestFailure(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
