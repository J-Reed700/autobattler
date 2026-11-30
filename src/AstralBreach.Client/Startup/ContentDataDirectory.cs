using Godot;

namespace AstralBreach.Client.Startup;

/// <summary>Finds the game's content data folder, the one holding <c>units.json</c>, wherever the game was started from.</summary>
internal static class ContentDataDirectory
{
    /// <summary>
    /// Walks up from the Godot project, the app's base directory and the working directory, returning the first
    /// <c>data</c> folder that holds <c>units.json</c>.
    /// </summary>
    /// <exception cref="DirectoryNotFoundException">No such folder exists above any of them.</exception>
    public static string Locate()
    {
        string[] roots =
        [
            ProjectSettings.GlobalizePath("res://"),
            AppContext.BaseDirectory,
            Directory.GetCurrentDirectory()
        ];

        foreach (string root in roots)
        {
            var dir = new DirectoryInfo(root);
            while (dir is not null)
            {
                string candidate = Path.Combine(dir.FullName, "data");
                if (File.Exists(Path.Combine(candidate, "units.json")))
                {
                    return candidate;
                }

                dir = dir.Parent;
            }
        }

        throw new DirectoryNotFoundException("Could not locate 'data/units.json' relative to the Godot project.");
    }
}
