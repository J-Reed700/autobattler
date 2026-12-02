using System.Xml;
using System.Xml.Linq;

namespace AstralBreach.Architecture.Tests.Rules;

/// <summary>
/// A C# project as the namespace rules see it: the folder it owns and the namespace its files start from.
/// </summary>
/// <param name="Directory">Repository-relative folder of the project file, with forward slashes. It ends in a slash,
/// so that <c>src/Game/</c> does not claim <c>src/GameExtra/</c>.</param>
/// <param name="RootNamespace">The project's <c>RootNamespace</c>, or else its name.</param>
internal sealed record ProjectRoot(string Directory, string RootNamespace)
{
    private const string ProjectElement = "Project";
    private const string PropertyGroupElement = "PropertyGroup";
    // MSBuild matches property names without regard to case but rejects any other casing of an element or
    // attribute name (MSB4066, MSB4067), so only RootNamespace is compared case-insensitively; keep it so.
    private const string RootNamespaceElement = "RootNamespace";
    private const string ImportElement = "Import";
    private const string ConditionAttribute = "Condition";

    public string Directory { get; } = Directory.EndsWith('/')
        ? Directory
        : throw new ArgumentException($"Project folder '{Directory}' must end in a slash.", nameof(Directory));

    /// <summary>Whether the file at <paramref name="relativePath"/> sits in this project's folder, at any depth.</summary>
    public bool Contains(string relativePath) => relativePath.StartsWith(Directory, StringComparison.Ordinal);

    /// <summary>The root namespace followed by one segment per folder between the project and the file.</summary>
    public string ExpectedNamespace(string relativePath)
    {
        string[] folders = relativePath[Directory.Length..].Split('/')[..^1];
        return string.Join('.', [RootNamespace, .. folders]);
    }

    /// <summary>The folder part of a repository-relative file path, with its trailing slash; empty at the repository root.</summary>
    public static string FolderOf(string relativePath) => relativePath[..(relativePath.LastIndexOf('/') + 1)];

    /// <summary>
    /// Reads a project file. Only a plain <c>RootNamespace</c> directly in a <c>PropertyGroup</c> of the project
    /// is understood. Whatever could set it some other way, or that MSBuild would evaluate differently (several
    /// values, a condition, a group inside <c>Choose</c> or a target, an <c>Import</c>, a padded value or one that
    /// is no namespace, a property reference), throws, naming the project file, rather than guess a namespace.
    /// </summary>
    public static ProjectRoot FromProjectFile(string relativeProjectPath, string projectXml)
    {
        ArgumentNullException.ThrowIfNull(relativeProjectPath);
        XElement project = Parse(relativeProjectPath, projectXml);
        RejectImports(relativeProjectPath, project);

        XElement[] declared = [.. RootNamespaceElements(project)];
        string root = declared.Length == 0
            ? Path.GetFileNameWithoutExtension(relativeProjectPath)
            : ValueOf(relativeProjectPath, project, declared);
        return IsNamespace(root)
            ? new ProjectRoot(FolderOf(relativeProjectPath), root)
            : throw new InvalidOperationException($"{relativeProjectPath}: root namespace '{root}' is not a valid C# namespace.");
    }

    /// <summary>
    /// Checks a shared build file or user file, which applies to projects it does not belong to, and throws,
    /// naming it, if it imports anything or sets <c>RootNamespace</c>. Only a property counts: a comment, a read
    /// such as <c>$(RootNamespace)</c> or a longer property name does not.
    /// </summary>
    public static void RejectOverrides(string relativePath, string xml)
    {
        XElement file = Parse(relativePath, xml);
        RejectImports(relativePath, file);
        if (RootNamespaceElements(file).Any())
        {
            throw new InvalidOperationException($"{relativePath}: sets RootNamespace outside the project file; set it in the project file.");
        }
    }

    /// <summary>An import can bring in a <c>RootNamespace</c> this scan would never see, so any import stops it.</summary>
    private static void RejectImports(string relativePath, XElement file)
    {
        if (file.Descendants().Any(e => e.Name.LocalName == ImportElement))
        {
            throw new InvalidOperationException($"{relativePath}: has an Import, which could set RootNamespace; this scan does not follow imports.");
        }
    }

    /// <summary>The <c>RootNamespace</c> properties of a project or props file, wherever they are nested.</summary>
    private static IEnumerable<XElement> RootNamespaceElements(XElement project) =>
        project.Descendants().Where(e => string.Equals(e.Name.LocalName, RootNamespaceElement, StringComparison.OrdinalIgnoreCase) && e.Parent?.Name.LocalName == PropertyGroupElement);

    private static XElement Parse(string relativePath, string xml)
    {
        ArgumentNullException.ThrowIfNull(xml);
        try
        {
            XElement root = XDocument.Parse(xml).Root!;
            return root.Name.LocalName == ProjectElement
                ? root
                : throw new InvalidOperationException($"{relativePath}: expected a <Project> element, found <{root.Name.LocalName}>.");
        }
        catch (XmlException ex)
        {
            throw new InvalidOperationException($"{relativePath}: not valid XML: {ex.Message}", ex);
        }
    }

    private static string ValueOf(string projectPath, XElement project, XElement[] declared)
    {
        if (declared.Length > 1)
        {
            throw new InvalidOperationException($"{projectPath}: {declared.Length} RootNamespace values; MSBuild keeps only the last, so declare one.");
        }

        XElement element = declared[0];
        if (element.Parent!.Parent != project)
        {
            throw new InvalidOperationException($"{projectPath}: RootNamespace is not directly in a PropertyGroup of the project, so it may be conditional.");
        }

        if (element.Attribute(ConditionAttribute) is not null || element.Parent!.Attribute(ConditionAttribute) is not null)
        {
            throw new InvalidOperationException($"{projectPath}: RootNamespace has a Condition, which this scan does not evaluate.");
        }

        string value = element.Value;
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException($"{projectPath}: RootNamespace is empty; remove it to use the project name.");
        }

        return value.Contains("$(", StringComparison.Ordinal)
            ? throw new InvalidOperationException($"{projectPath}: RootNamespace '{value}' uses an MSBuild property; write the namespace out.")
            : value;
    }

    private static bool IsNamespace(string name) =>
        name.Split('.').All(part => part.Length > 0 && (char.IsLetter(part[0]) || part[0] == '_') && part.All(c => char.IsLetterOrDigit(c) || c == '_'));
}
