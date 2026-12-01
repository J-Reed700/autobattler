namespace AstralBreach.Client.Presentation.Glossary;

/// <summary>A node that answers the glossary requests raised beneath it by opening the entry asked for.</summary>
public interface IGlossaryRequestHandler
{
    /// <summary>Opens the glossary on the entry <paramref name="keywordId"/> names.</summary>
    void OpenGlossary(string keywordId);
}
