namespace PixelForge.Studio.Server.Reviews;

/// <summary>Response returned by <c>POST /api/reviews/{batchId}/export</c>.</summary>
public sealed class ExportResultDto
{
    /// <summary>Exported batch identifier.</summary>
    public string BatchId { get; init; } = string.Empty;

    /// <summary>Repo-relative path to <c>feedback_bundle.json</c>.</summary>
    public string BundlePath { get; init; } = string.Empty;

    /// <summary>Repo-relative path to <c>agent_prompt.md</c>.</summary>
    public string PromptPath { get; init; } = string.Empty;

    /// <summary>Ready-to-paste markdown prompt for AI agents.</summary>
    public string PromptMarkdown { get; init; } = string.Empty;

    /// <summary>Repo-relative paths of generated 4x annotated PNG files.</summary>
    public IReadOnlyList<string> AnnotatedFiles { get; init; } = [];

    /// <summary>Repo-relative paths of generated 8x padded crop PNG files.</summary>
    public IReadOnlyList<string> CropFiles { get; init; } = [];
}
