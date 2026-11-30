using System.Reflection;
using System.Text.Json;
using AstralBreach.Domain.Primitives;

namespace AstralBreach.Infrastructure.Persistence;

/// <summary>Builds a strongly typed ID read from JSON through the constructor the converter found.</summary>
internal static class IdConstruction
{
    /// <summary>
    /// Reflection wraps the ID's own refusal in a <see cref="TargetInvocationException"/>; unwrapping it into a
    /// <see cref="JsonException"/> lets a blank or unallocated ID be reported as a bad file, like any other bad value.
    /// </summary>
    /// <exception cref="JsonException">The ID refuses the value.</exception>
    public static T Invoke<T>(ConstructorInfo constructor, object value)
        where T : struct
    {
        try
        {
            return (T)constructor.Invoke([value]);
        }
        catch (TargetInvocationException ex) when (ex.InnerException is InvalidIdException invalid)
        {
            throw new JsonException(invalid.Message, invalid);
        }
    }
}
