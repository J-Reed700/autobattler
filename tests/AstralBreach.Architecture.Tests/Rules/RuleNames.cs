using System.Collections.Frozen;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>Rule identifiers; the first column of every baseline key.</summary>
internal static class RuleNames
{
    public const string FileLength = "FileLength";
    public const string TypesPerFile = "TypesPerFile";
    public const string FolderNamespace = "FolderNamespace";
    public const string NamespaceTypeName = "NamespaceTypeName";
    public const string MethodLength = "MethodLength";
    public const string Complexity = "Complexity";
    public const string ParameterCount = "ParameterCount";
    public const string StaticMutableState = "StaticMutableState";
    public const string ClientDependency = "ClientDependency";
    public const string InfrastructureDependency = "InfrastructureDependency";
    public const string ArtDependency = "ArtDependency";
    public const string DomainNamespaceCycle = "DomainNamespaceCycle";
    public const string DomainModuleOrder = "DomainModuleOrder";
    public const string ApplicationApi = "ApplicationApi";
    public const string TextureFilterPolicy = "TextureFilterPolicy";
    public const string EmptyCatchBlock = "EmptyCatchBlock";
    public const string EnumIntegerCast = "EnumIntegerCast";
    public const string RequiredInitCount = "RequiredInitCount";
    public const string HardcodedClientColor = "HardcodedClientColor";

    public static IReadOnlyList<string> All { get; } =
    [
        FileLength, TypesPerFile, FolderNamespace, NamespaceTypeName, MethodLength, Complexity, ParameterCount,
        StaticMutableState, ClientDependency, InfrastructureDependency, ArtDependency, DomainNamespaceCycle,
        DomainModuleOrder, ApplicationApi, TextureFilterPolicy, EmptyCatchBlock, EnumIntegerCast,
        RequiredInitCount, HardcodedClientColor,
    ];

    /// <summary>
    /// Rules whose violations carry a <see cref="Violation.Measure"/>. Their baseline entries record it, and a
    /// baselined violation of one of them may not grow.
    /// </summary>
    public static IReadOnlySet<string> SizeRules { get; } =
        new[] { FileLength, MethodLength, Complexity, ParameterCount }.ToFrozenSet(StringComparer.Ordinal);
}
