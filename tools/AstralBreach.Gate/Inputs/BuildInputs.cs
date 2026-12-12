using System.Collections.Immutable;
using AstralBreach.Gate.Repository;

namespace AstralBreach.Gate.Inputs;

/// <summary>
/// Derives what building and running a project reads from its project files, so a new project reference, source
/// file or build file is followed without anyone listing it. Only what a project's code reads at run time from
/// outside its folder cannot be derived: the catalog declares those reads per project, and they apply to every step
/// that runs code of a project they belong to.
/// </summary>
internal sealed class BuildInputs(RepositorySnapshot snapshot, ImmutableArray<RunTimeRead> runTimeReads)
{
    private readonly MsBuildFileReader _reader = new(snapshot);

    /// <summary>
    /// What building <paramref name="project"/> reads: the folder of every project in its reference closure, the build
    /// files in each folder above them, and the paths their MSBuild files reach outside those folders.
    /// </summary>
    public ImmutableArray<StepInput> ToBuild(string project) => Distinct(Closure(project).SelectMany(file => Of(file, project)));

    /// <summary>What running code built from <paramref name="project"/> reads: its build inputs and the run-time reads of its closure.</summary>
    public ImmutableArray<StepInput> ToRun(string project)
    {
        ImmutableArray<ProjectFile> closure = Closure(project);
        IEnumerable<StepInput> reads = runTimeReads
            .Where(read => closure.Any(file => file.Path == read.Project))
            .Select(read => read.Input with { Reason = $"{read.Input.Reason}, run from {project}" });
        return Distinct(ToBuild(project).Concat(reads));
    }

    /// <summary>The project and every project it references, directly or not, ordered by path.</summary>
    public ImmutableArray<ProjectFile> Closure(string project)
    {
        var found = new Dictionary<string, ProjectFile>(StringComparer.Ordinal);
        var pending = new Queue<string>([project]);
        while (pending.TryDequeue(out string? path))
        {
            if (found.ContainsKey(path))
            {
                continue;
            }

            ProjectFile file = _reader.ReadProject(path);
            found.Add(path, file);
            foreach (string reference in file.References)
            {
                pending.Enqueue(reference);
            }
        }

        return [.. found.Values.OrderBy(file => file.Path, StringComparer.Ordinal)];
    }

    private IEnumerable<StepInput> Of(ProjectFile file, string builtFrom)
    {
        string built = $"built into {builtFrom}";
        yield return new StepInput(new DirectoryInput(file.Directory), $"the project {file.Path}, {built}");
        foreach (InputSpec reach in file.Reaches)
        {
            yield return new StepInput(reach, $"{file.Path} reaches it, {built}");
        }

        foreach (string folder in RepositoryPath.SelfAndAncestors(RepositoryPath.ParentOf(file.Directory)))
        {
            yield return new StepInput(new BuildFilesInput(folder), $"the build files above {file.Path}, {built}");
            foreach (string shared in SharedBuildFiles(folder))
            {
                foreach (InputSpec reach in _reader.ReadSharedFile(shared))
                {
                    yield return new StepInput(reach, $"{shared} reaches it for {file.Path}, {built}");
                }
            }
        }
    }

    private IEnumerable<string> SharedBuildFiles(string folder) =>
        snapshot.FilesIn(folder).Where(path => BuildFilesInput.MsBuildNames.Contains(RepositoryPath.NameOf(path)));

    /// <summary>Each input once, with the first reason found for it.</summary>
    private static ImmutableArray<StepInput> Distinct(IEnumerable<StepInput> inputs) => [.. inputs.DistinctBy(input => input.Spec)];
}
