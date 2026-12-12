namespace AstralBreach.Gate.Running;

/// <summary>A fresh folder under the system's temporary folder for one run's logs, one file per process it starts.</summary>
internal sealed class LogFolder(string path)
{
    public string Path { get; } = path;

    public static LogFolder Create() => new(Directory.CreateTempSubdirectory("astral-gate.").FullName);

    public string For(string name) => System.IO.Path.Combine(Path, name + ".log");
}
