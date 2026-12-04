using AstralBreach.Domain.Content;

namespace AstralBreach.Client.Presentation;

/// <summary>How every screen writes a commander's name.</summary>
public static class CommanderText
{
    /// <summary>The commander's name and title, e.g. "Vaelis, The Aegis-Conduit  —  Hardlight Bastion &amp; Orbital Mechs".</summary>
    public static string NameAndTitle(CommanderDefinition commander)
    {
        ArgumentNullException.ThrowIfNull(commander);
        return $"{commander.Name}  —  {commander.Blurb.Title}";
    }
}
