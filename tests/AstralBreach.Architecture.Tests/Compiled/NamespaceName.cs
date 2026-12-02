namespace AstralBreach.Architecture.Tests.Compiled;

/// <summary>How the metadata rules name a type, and match a namespace against one they name.</summary>
internal static class NamespaceName
{
    /// <summary>
    /// Whether <paramref name="typeNamespace"/> is <paramref name="root"/> or a namespace inside it. One that only
    /// starts with the same letters (<c>System.IOExtras</c> against <c>System.IO</c>) is a different namespace.
    /// </summary>
    public static bool IsIn(string typeNamespace, string root)
    {
        ArgumentNullException.ThrowIfNull(typeNamespace);
        return typeNamespace == root || typeNamespace.StartsWith(root + ".", StringComparison.Ordinal);
    }

    /// <summary>A type's name with its namespace in front, unless it is in the global namespace.</summary>
    public static string FullName(string typeNamespace, string name)
    {
        ArgumentNullException.ThrowIfNull(typeNamespace);
        return typeNamespace.Length == 0 ? name : $"{typeNamespace}.{name}";
    }

    /// <summary>
    /// The name of a type declared inside <paramref name="outerName"/>, joined with <c>+</c> as reflection writes it.
    /// Metadata gives a nested type no namespace of its own, so it takes the outer type's.
    /// </summary>
    public static string Nested(string outerName, string name) => $"{outerName}+{name}";
}
