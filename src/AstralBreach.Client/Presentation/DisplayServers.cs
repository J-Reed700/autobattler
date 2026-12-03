namespace AstralBreach.Client.Presentation;

/// <summary>What the client knows of the display servers Godot runs on.</summary>
public static class DisplayServers
{
    /// <summary>The name of Godot's display server when it runs with no window, as a test or a golden run does.</summary>
    public const string Headless = "headless";

    /// <summary>Whether <paramref name="displayServerName"/> names the headless display server.</summary>
    public static bool IsHeadless(string displayServerName) =>
        string.Equals(displayServerName, Headless, StringComparison.OrdinalIgnoreCase);
}
