using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace AstralBreach.Application.Tests.EffectCharacterization;

/// <summary>
/// A fault in the harness itself, such as a unit it placed that is off the board or a case it has no way to set up
/// or raise; every check the harness makes on its own work throws it. <see cref="EffectRecorder"/> records the
/// exceptions a run throws as behavior but never catches this one, so a harness fault ends the test with its
/// message instead of reading as a production throw in the golden. For the same reason, harness code that runs
/// inside a recorded run checks its arguments with <see cref="ThrowIfNull"/>, since the recorder would record an
/// <see cref="ArgumentNullException"/>.
/// </summary>
public sealed class HarnessFaultException : Exception
{
    public HarnessFaultException()
    {
    }

    public HarnessFaultException(string message)
        : base(message)
    {
    }

    public HarnessFaultException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

    public static void ThrowIfNull([NotNull] object? argument, [CallerArgumentExpression(nameof(argument))] string? name = null)
    {
        if (argument is null)
        {
            throw new HarnessFaultException($"The harness passed no {name}.");
        }
    }
}
