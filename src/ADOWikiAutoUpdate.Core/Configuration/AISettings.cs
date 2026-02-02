namespace ADOWikiAutoUpdate.Core.Configuration;

/// <summary>
/// Settings for AI-powered content generation.
/// </summary>
public sealed class AISettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "AI";

    /// <summary>
    /// Whether AI content generation is enabled.
    /// </summary>
    public bool Enabled { get; set; }

    /// <summary>
    /// The AI provider to use (AzureOpenAI, OpenAI, GitHubModels).
    /// </summary>
    public AIProvider Provider { get; set; } = AIProvider.AzureOpenAI;

    /// <summary>
    /// The endpoint URL for the AI service.
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// The API key for the AI service.
    /// </summary>
    public string ApiKey { get; set; } = string.Empty;

    /// <summary>
    /// The model deployment name (for Azure OpenAI) or model name.
    /// </summary>
    public string ModelDeployment { get; set; } = "gpt-4o";

    /// <summary>
    /// Maximum tokens for the AI response.
    /// </summary>
    public int MaxTokens { get; set; } = 1000;

    /// <summary>
    /// Temperature for AI generation (0-1).
    /// </summary>
    public double Temperature { get; set; } = 0.3;

    /// <summary>
    /// Maximum diff size in characters to send to AI.
    /// </summary>
    public int MaxDiffSize { get; set; } = 30000;

    /// <summary>
    /// Maximum number of files to analyze.
    /// </summary>
    public int MaxFilesToAnalyze { get; set; } = 20;

    /// <summary>
    /// Timeout in seconds for AI requests.
    /// </summary>
    public int TimeoutSeconds { get; set; } = 60;

    /// <summary>
    /// Whether to include technical details in the generated content.
    /// </summary>
    public bool IncludeTechnicalDetails { get; set; } = true;

    /// <summary>
    /// Whether to detect breaking changes.
    /// </summary>
    public bool DetectBreakingChanges { get; set; } = true;

    /// <summary>
    /// The content style (Professional, Casual, Technical).
    /// </summary>
    public ContentStyle ContentStyle { get; set; } = ContentStyle.Professional;

    /// <summary>
    /// What to do when AI generation fails.
    /// </summary>
    public FallbackBehavior FallbackBehavior { get; set; } = FallbackBehavior.UseBasicTemplate;
}

/// <summary>
/// AI provider options.
/// </summary>
public enum AIProvider
{
    AzureOpenAI,
    OpenAI,
    GitHubModels
}

/// <summary>
/// Content style options.
/// </summary>
public enum ContentStyle
{
    Professional,
    Casual,
    Technical
}

/// <summary>
/// Fallback behavior when AI fails.
/// </summary>
public enum FallbackBehavior
{
    UseBasicTemplate,
    UseCommitMessages,
    SkipUpdate
}
