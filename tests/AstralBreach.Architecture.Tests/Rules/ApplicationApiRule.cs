using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// Published-language rule (docs/ARCHITECTURE.md §1.1), checked by reflection over the compiled
/// Application assembly: public members of public (visible) types — properties and indexer parameters,
/// fields, events, method return types and parameters, constructor parameters, plus base types and
/// implemented interfaces — must not expose AstralBreach.Domain types outside Primitives, Content and
/// Events. Exposed types are unwrapped recursively through generic arguments, arrays, by-ref/pointer
/// element types and <c>Nullable&lt;T&gt;</c>. Property/event accessor methods are skipped (the property or
/// event itself is checked) and compiler-generated members such as a record's <c>&lt;Clone&gt;$</c> are ignored.
/// <para>
/// Exemption: types in <c>AstralBreach.Application.Ports</c> (and below). Ports are implemented in the game only
/// by Infrastructure, which may reference the Domain (a tool or a test may implement one as its own double or
/// decorator), and are wired only by a composition root; the Client implements none and calls none but
/// <c>IContentCatalog</c>'s. So a port may carry Domain types (e.g. <c>IRunRepository</c>/<c>SavedRun</c> carry <c>RunMemento</c> and <c>ActMap</c>).
/// Members of other Application types that expose a port type are fine, since ports are Application types.
/// </para>
/// </summary>
internal static class ApplicationApiRule
{
    private const string DomainNamespace = "AstralBreach.Domain";
    private const string PortsNamespace = "AstralBreach.Application.Ports";

    private static readonly ImmutableArray<string> PublishedLanguage =
    [
        "AstralBreach.Domain.Primitives",
        "AstralBreach.Domain.Content",
        "AstralBreach.Domain.Events",
    ];

    private const BindingFlags DeclaredPublic = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    private const BindingFlags DeclaredMembers = DeclaredPublic | BindingFlags.NonPublic;

    public static Assembly LoadApplicationAssembly() => Assembly.Load(new AssemblyName("AstralBreach.Application"));

    public static IEnumerable<Violation> Check(Assembly assembly)
    {
        ArgumentNullException.ThrowIfNull(assembly);
        var violations = new List<Violation>();
        foreach (Type type in assembly.GetTypes().Where(IsCheckedType).OrderBy(t => t.FullName, StringComparer.Ordinal))
        {
            string typeName = type.FullName ?? type.Name;
            foreach ((string member, Type exposed) in ExposedTypes(type))
            {
                foreach (Type leaked in LeakedDomainTypes(exposed).Distinct())
                {
                    string leakedName = DisplayName(leaked);
                    violations.Add(new Violation(
                        RuleNames.ApplicationApi,
                        typeName,
                        $"{member} -> {leakedName}",
                        $"public API of {typeName} exposes {leakedName} via {member}"));
                }
            }
        }

        return violations.DistinctBy(v => v.Key);
    }

    private static bool IsCheckedType(Type type) =>
        type.IsVisible &&
        !type.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) &&
        !NamespaceIndex.IsSameOrChild(type.Namespace ?? string.Empty, PortsNamespace);

    private static IEnumerable<(string Member, Type Exposed)> ExposedTypes(Type type)
    {
        bool unsealed = !type.IsSealed;
        return BaseAndInterfaceTypes(type)
            .Concat(GenericTypeConstraints(type))
            .Concat(FieldAndMemberTypes(type, unsealed))
            .Concat(MethodTypes(type, unsealed));
    }

    private static IEnumerable<(string Member, Type Exposed)> BaseAndInterfaceTypes(Type type)
    {
        if (type.BaseType is { } baseType && baseType != typeof(object) && baseType != typeof(ValueType) && baseType != typeof(Enum))
        {
            yield return ("(base type)", baseType);
        }

        foreach (Type iface in type.GetInterfaces())
        {
            yield return ("(interface)", iface);
        }
    }

    private static IEnumerable<(string Member, Type Exposed)> GenericTypeConstraints(Type type) =>
        type.IsGenericTypeDefinition ? GenericConstraints("(type)", type.GetGenericArguments()) : [];

    private static IEnumerable<(string Member, Type Exposed)> FieldAndMemberTypes(Type type, bool unsealed)
    {
        foreach (FieldInfo field in type.GetFields(DeclaredMembers).Where(f => IsUserCode(f) && IsExternallyVisible(f, unsealed)))
        {
            yield return (field.Name, field.FieldType);
        }

        foreach (PropertyInfo property in type.GetProperties(DeclaredMembers).Where(p =>
            IsExternallyVisible(p.GetMethod, unsealed) || IsExternallyVisible(p.SetMethod, unsealed)))
        {
            string name = property.GetIndexParameters().Length > 0 ? $"this[]({property.GetIndexParameters().Length})" : property.Name;
            yield return (name, property.PropertyType);
            foreach (ParameterInfo index in property.GetIndexParameters())
            {
                yield return (name, index.ParameterType);
            }
        }

        foreach (EventInfo evt in type.GetEvents(DeclaredMembers).Where(e =>
            IsExternallyVisible(e.AddMethod, unsealed) || IsExternallyVisible(e.RemoveMethod, unsealed)))
        {
            yield return (evt.Name, evt.EventHandlerType!);
        }
    }

    private static IEnumerable<(string Member, Type Exposed)> MethodTypes(Type type, bool unsealed)
    {
        List<MethodBase> methods =
        [
            .. type.GetConstructors(DeclaredMembers).Where(c => IsExternallyVisible(c, unsealed)),
            .. type.GetMethods(DeclaredMembers).Where(m =>
                (!m.IsSpecialName || m.Name.StartsWith("op_", StringComparison.Ordinal)) &&
                IsUserCode(m) &&
                IsExternallyVisible(m, unsealed)),
        ];
        Dictionary<string, int> overloads = methods.GroupBy(BaseName, StringComparer.Ordinal).ToDictionary(g => g.Key, g => g.Count(), StringComparer.Ordinal);
        foreach (MethodBase method in methods)
        {
            string name = overloads[BaseName(method)] > 1 ? SignatureName(method) : BaseName(method);
            if (method is MethodInfo info)
            {
                yield return (name, info.ReturnType);
                if (info.IsGenericMethodDefinition)
                {
                    foreach ((string member, Type constraint) in GenericConstraints(name, info.GetGenericArguments()))
                    {
                        yield return (member, constraint);
                    }
                }
            }

            foreach (ParameterInfo parameter in method.GetParameters())
            {
                yield return (name, parameter.ParameterType);
            }
        }
    }

    private static IEnumerable<(string Member, Type Constraint)> GenericConstraints(string owner, Type[] genericArguments) =>
        from arg in genericArguments
        from constraint in arg.GetGenericParameterConstraints()
        select ($"{owner}<{arg.Name}>", constraint);

    private static bool IsExternallyVisible(FieldInfo field, bool unsealed) =>
        field.IsPublic || (unsealed && (field.IsFamily || field.IsFamilyOrAssembly));

    private static bool IsExternallyVisible(MethodBase? method, bool unsealed) =>
        method is not null && (method.IsPublic || (unsealed && (method.IsFamily || method.IsFamilyOrAssembly)));

    private static string BaseName(MethodBase method) =>
        $"{(method.IsConstructor ? "ctor" : method.Name)}({method.GetParameters().Length})";

    private static string SignatureName(MethodBase method) =>
        $"{(method.IsConstructor ? "ctor" : method.Name)}({method.GetParameters().Length}:{string.Join(",", method.GetParameters().Select(p => p.ParameterType.Name))})";

    private static bool IsUserCode(MemberInfo member) =>
        !member.IsDefined(typeof(CompilerGeneratedAttribute), inherit: false) && !member.Name.Contains('<', StringComparison.Ordinal);

    private static IEnumerable<Type> LeakedDomainTypes(Type type)
    {
        if (type.HasElementType)
        {
            foreach (Type leaked in LeakedDomainTypes(type.GetElementType()!))
            {
                yield return leaked;
            }

            yield break;
        }

        if (type.IsGenericParameter)
        {
            yield break;
        }

        if (type.IsGenericType)
        {
            foreach (Type leaked in type.GetGenericArguments().SelectMany(LeakedDomainTypes))
            {
                yield return leaked;
            }
        }

        string ns = type.Namespace ?? string.Empty;
        if (NamespaceIndex.IsSameOrChild(ns, DomainNamespace) && !PublishedLanguage.Any(p => NamespaceIndex.IsSameOrChild(ns, p)))
        {
            yield return type.IsGenericType ? type.GetGenericTypeDefinition() : type;
        }
    }

    private static string DisplayName(Type type) => type.FullName ?? $"{type.Namespace}.{type.Name}";
}
