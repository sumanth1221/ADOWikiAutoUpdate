namespace ADOWikiAutoUpdate.Core.Services;

/// <summary>
/// Enhances wiki content with additional formatting and metadata.
/// </summary>
public static class ContentEnhancer
{
    /// <summary>
    /// Adds a table of contents to the wiki content.
    /// </summary>
    /// <param name="content">The original content.</param>
    /// <returns>Content with table of contents.</returns>
    public static string AddTableOfContents(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return content;

        var lines = content.Split('\n');
        var headers = lines
            .Where(l => l.StartsWith("## ", StringComparison.Ordinal) || 
                       l.StartsWith("### ", StringComparison.Ordinal))
            .ToList();

        if (headers.Count < 3)
            return content; // Only add TOC if there are enough headers

        var toc = new System.Text.StringBuilder();
        toc.AppendLine("## Table of Contents");
        toc.AppendLine();

        foreach (var header in headers)
        {
            var level = header.StartsWith("### ", StringComparison.Ordinal) ? "  " : "";
            var title = header.TrimStart('#', ' ');
            var anchor = GenerateAnchor(title);
            toc.AppendLine($"{level}- [{title}](#{anchor})");
        }

        toc.AppendLine();

        // Insert TOC after the first header
        var firstHeaderIndex = Array.FindIndex(lines, l => l.StartsWith("# ", StringComparison.Ordinal));
        if (firstHeaderIndex >= 0)
        {
            var result = new List<string>(lines);
            result.Insert(firstHeaderIndex + 1, "");
            result.Insert(firstHeaderIndex + 2, toc.ToString());
            return string.Join("\n", result);
        }

        return toc + content;
    }

    /// <summary>
    /// Generates a URL-safe anchor from a header title.
    /// </summary>
    private static string GenerateAnchor(string title)
    {
        return title
            .ToLowerInvariant()
            .Replace(" ", "-")
            .Replace(".", "")
            .Replace(",", "")
            .Replace(":", "")
            .Replace("(", "")
            .Replace(")", "");
    }

    /// <summary>
    /// Formats code blocks with syntax highlighting hints.
    /// </summary>
    /// <param name="content">The content to format.</param>
    /// <returns>Content with enhanced code blocks.</returns>
    public static string EnhanceCodeBlocks(string content)
    {
        // Add language hints to code blocks based on file extensions mentioned
        var result = content;
        
        // Replace generic code blocks with language-specific ones
        result = System.Text.RegularExpressions.Regex.Replace(
            result,
            @"```\n(.*?\.cs.*?)```",
            "```csharp\n$1```",
            System.Text.RegularExpressions.RegexOptions.Singleline);

        result = System.Text.RegularExpressions.Regex.Replace(
            result,
            @"```\n(.*?\.ts.*?)```",
            "```typescript\n$1```",
            System.Text.RegularExpressions.RegexOptions.Singleline);

        return result;
    }

    /// <summary>
    /// Adds emoji indicators to different types of changes.
    /// </summary>
    /// <param name="content">The content to enhance.</param>
    /// <returns>Content with emoji indicators.</returns>
    public static string AddChangeTypeEmojis(string content)
    {
        var replacements = new Dictionary<string, string>
        {
            { "**Added:**", "✨ **Added:**" },
            { "**Changed:**", "🔄 **Changed:**" },
            { "**Fixed:**", "🐛 **Fixed:**" },
            { "**Removed:**", "🗑️ **Removed:**" },
            { "**Deprecated:**", "⚠️ **Deprecated:**" },
            { "**Security:**", "🔒 **Security:**" },
            { "**Performance:**", "⚡ **Performance:**" },
            { "**Documentation:**", "📚 **Documentation:**" }
        };

        var result = content;
        foreach (var (key, value) in replacements)
        {
            if (!result.Contains(value, StringComparison.Ordinal))
            {
                result = result.Replace(key, value, StringComparison.Ordinal);
            }
        }

        return result;
    }
}
