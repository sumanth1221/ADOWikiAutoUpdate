using System.ComponentModel.DataAnnotations;

namespace ADOWikiAutoUpdate.Core.Configuration;

/// <summary>
/// Configuration settings for Wiki updates.
/// </summary>
public sealed class WikiSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Wiki";

    /// <summary>
    /// The name or ID of the wiki to update.
    /// </summary>
    [Required(ErrorMessage = "Wiki name is required")]
    public string WikiName { get; set; } = string.Empty;

    /// <summary>
    /// The project containing the wiki.
    /// </summary>
    [Required(ErrorMessage = "Wiki project is required")]
    public string WikiProject { get; set; } = string.Empty;

    /// <summary>
    /// The base path in the wiki where release notes should be stored.
    /// Example: /Release-Notes
    /// </summary>
    [Required(ErrorMessage = "Base path is required")]
    public string BasePath { get; set; } = "/Release-Notes";

    /// <summary>
    /// The page naming pattern. Supports placeholders:
    /// {Year}, {Month}, {Day}, {Repository}, {Branch}, {Date}
    /// Example: {Year}/{Month}/{Repository}-{Date}
    /// </summary>
    public string PageNamingPattern { get; set; } = "{Year}/{Month}/{Repository}";

    /// <summary>
    /// Whether to group entries by date within a page.
    /// </summary>
    public bool GroupByDate { get; set; } = true;

    /// <summary>
    /// Whether to include linked work items in the wiki entry.
    /// </summary>
    public bool IncludeWorkItems { get; set; } = true;

    /// <summary>
    /// Whether to include reviewer information.
    /// </summary>
    public bool IncludeReviewers { get; set; } = true;

    /// <summary>
    /// Whether to include PR description in the wiki entry.
    /// </summary>
    public bool IncludeDescription { get; set; } = true;

    /// <summary>
    /// Whether to include labels/tags.
    /// </summary>
    public bool IncludeLabels { get; set; } = true;

    /// <summary>
    /// Maximum description length to include (0 for unlimited).
    /// </summary>
    [Range(0, 10000, ErrorMessage = "Max description length must be between 0 and 10000")]
    public int MaxDescriptionLength { get; set; } = 500;

    /// <summary>
    /// Custom template for wiki entries. If null, uses default template.
    /// Supports placeholders: {Title}, {Author}, {Date}, {Description}, {WorkItems}, {Reviewers}, {Labels}, {Url}
    /// </summary>
    public string? CustomTemplate { get; set; }

    /// <summary>
    /// Date format for display.
    /// </summary>
    public string DateFormat { get; set; } = "yyyy-MM-dd HH:mm";

    /// <summary>
    /// Whether to add entries at the top (newest first) or bottom.
    /// </summary>
    public bool NewestFirst { get; set; } = true;
}
