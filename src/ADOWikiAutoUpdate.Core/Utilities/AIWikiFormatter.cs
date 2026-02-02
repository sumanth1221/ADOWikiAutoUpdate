namespace ADOWikiAutoUpdate.Core.Utilities;

/// <summary>
/// Utility class for formatting AI-generated wiki content.
/// This class provides helper methods to enhance and format wiki pages
/// with AI-generated content from Azure OpenAI.
/// </summary>
public static class AIWikiFormatter
{
    /// <summary>
    /// Formats a summary with proper markdown styling.
    /// </summary>
    /// <param name="summary">The AI-generated summary.</param>
    /// <returns>Formatted markdown summary.</returns>
    public static string FormatSummary(string summary)
    {
        if (string.IsNullOrWhiteSpace(summary))
            return "_No summary available._";

        return $"**Summary:** {summary.Trim()}";
    }

    /// <summary>
    /// Formats key changes as a bulleted list.
    /// </summary>
    /// <param name="keyChanges">List of key changes.</param>
    /// <returns>Formatted markdown list.</returns>
    public static string FormatKeyChanges(IEnumerable<string> keyChanges)
    {
        var changes = keyChanges?.ToList() ?? [];
        
        if (changes.Count == 0)
            return "_No key changes identified._";

        var formatted = changes.Select(c => $"- {c.Trim()}");
        return string.Join(Environment.NewLine, formatted);
    }

    /// <summary>
    /// Gets the appropriate emoji for a change type.
    /// </summary>
    /// <param name="changeType">The type of change.</param>
    /// <returns>Emoji string for the change type.</returns>
    public static string GetChangeTypeEmoji(string changeType)
    {
        return changeType?.ToLowerInvariant() switch
        {
            "feature" => "✨",
            "bugfix" or "bug fix" or "fix" => "🐛",
            "refactoring" or "refactor" => "♻️",
            "documentation" or "docs" => "📝",
            "performance" or "perf" => "⚡",
            "security" => "🔒",
            "dependency" or "dependencies" => "📦",
            "test" or "tests" or "testing" => "🧪",
            "style" or "styling" => "🎨",
            "build" or "ci" or "cicd" => "🔧",
            "breaking" or "breaking change" => "💥",
            _ => "🔄"
        };
    }

    /// <summary>
    /// Formats a breaking changes warning block.
    /// </summary>
    /// <param name="description">Description of breaking changes.</param>
    /// <returns>Formatted markdown warning block.</returns>
    public static string FormatBreakingChangesWarning(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
            return "> ⚠️ **Breaking Changes:** See details below.";

        return $"> ⚠️ **Breaking Changes**\n> {description.Trim()}";
    }

    /// <summary>
    /// Formats technical notes with collapsible section.
    /// </summary>
    /// <param name="notes">Technical implementation notes.</param>
    /// <returns>Formatted markdown with collapsible details.</returns>
    public static string FormatTechnicalNotes(string? notes)
    {
        if (string.IsNullOrWhiteSpace(notes))
            return string.Empty;

        return $"""
            <details>
            <summary>📋 Technical Notes</summary>

            {notes.Trim()}

            </details>
            """;
    }

    /// <summary>
    /// Formats code statistics as a compact inline display.
    /// </summary>
    /// <param name="filesChanged">Number of files changed.</param>
    /// <param name="linesAdded">Lines added.</param>
    /// <param name="linesDeleted">Lines deleted.</param>
    /// <returns>Formatted statistics string.</returns>
    public static string FormatCodeStats(int filesChanged, int linesAdded, int linesDeleted)
    {
        return $"📁 {filesChanged} files | " +
               $"<span style='color:green'>+{linesAdded}</span> | " +
               $"<span style='color:red'>-{linesDeleted}</span>";
    }

    /// <summary>
    /// Creates a formatted header with change type badge.
    /// </summary>
    /// <param name="prNumber">Pull request number.</param>
    /// <param name="title">PR title.</param>
    /// <param name="changeType">Type of change.</param>
    /// <returns>Formatted header line.</returns>
    public static string CreateHeader(int prNumber, string title, string changeType)
    {
        var emoji = GetChangeTypeEmoji(changeType);
        return $"## {emoji} PR #{prNumber}: {title}";
    }
}
