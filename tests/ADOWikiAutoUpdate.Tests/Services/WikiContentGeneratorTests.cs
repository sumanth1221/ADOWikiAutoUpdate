using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Models;
using ADOWikiAutoUpdate.Core.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ADOWikiAutoUpdate.Tests.Services;

public class WikiContentGeneratorTests
{
    private readonly Mock<ILogger<WikiContentGenerator>> _loggerMock;
    private readonly WikiSettings _wikiSettings;
    private readonly WikiContentGenerator _generator;

    public WikiContentGeneratorTests()
    {
        _loggerMock = new Mock<ILogger<WikiContentGenerator>>();
        _wikiSettings = new WikiSettings
        {
            WikiName = "TestWiki",
            WikiProject = "TestProject",
            BasePath = "/Release-Notes",
            PageNamingPattern = "{Year}/{Month}/{Repository}",
            GroupByDate = true,
            IncludeWorkItems = true,
            IncludeReviewers = true,
            IncludeDescription = true,
            IncludeLabels = true,
            MaxDescriptionLength = 500,
            DateFormat = "yyyy-MM-dd HH:mm",
            NewestFirst = true
        };

        var optionsMock = new Mock<IOptions<WikiSettings>>();
        optionsMock.Setup(x => x.Value).Returns(_wikiSettings);

        _generator = new WikiContentGenerator(optionsMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void GeneratePagePath_ShouldGenerateCorrectPath()
    {
        // Arrange - use a non-feature branch to test date-based path
        var pullRequest = CreateTestPullRequest() with 
        { 
            SourceBranch = "refs/heads/bugfix/test-fix" 
        };

        // Act
        var path = _generator.GeneratePagePath(pullRequest);

        // Assert
        path.Should().StartWith("/Release-Notes/");
        path.Should().Contain("2026");
        path.Should().Contain("TestRepo");
    }

    [Fact]
    public void GeneratePagePath_WithFeatureBranch_ShouldGenerateFeaturePath()
    {
        // Arrange - feature branches now generate feature-based paths
        var pullRequest = CreateTestPullRequest() with 
        { 
            SourceBranch = "refs/heads/feature/Tool1/myfeature" 
        };

        // Act
        var path = _generator.GeneratePagePath(pullRequest);

        // Assert
        path.Should().Be("/Release-Notes/Tools/Tool1/myfeature");
    }

    [Fact]
    public void GeneratePagePath_WithNestedFeatureBranch_ShouldGenerateNestedPath()
    {
        // Arrange - nested feature branches should preserve hierarchy
        var pullRequest = CreateTestPullRequest() with 
        { 
            SourceBranch = "refs/heads/feature/Tool1/Feature1/SubFeature" 
        };

        // Act
        var path = _generator.GeneratePagePath(pullRequest);

        // Assert
        path.Should().Be("/Release-Notes/Tools/Tool1/Feature1/SubFeature");
    }

    [Fact]
    public void GeneratePagePath_WithDifferentPattern_ShouldGenerateCorrectPath()
    {
        // Arrange
        var settings = new WikiSettings
        {
            BasePath = "/Notes",
            PageNamingPattern = "{Year}-{Month}-{Day}/{Repository}-{Branch}"
        };
        var optionsMock = new Mock<IOptions<WikiSettings>>();
        optionsMock.Setup(x => x.Value).Returns(settings);
        var generator = new WikiContentGenerator(optionsMock.Object, _loggerMock.Object);

        // Use non-feature branch to test date-based patterns
        var pullRequest = CreateTestPullRequest() with 
        { 
            SourceBranch = "refs/heads/bugfix/test" 
        };

        // Act
        var path = generator.GeneratePagePath(pullRequest);

        // Assert
        path.Should().StartWith("/Notes/2026-01-");
        path.Should().Contain("TestRepo");
    }

    [Fact]
    public void GenerateContent_ShouldIncludePullRequestTitle()
    {
        // Arrange
        var pullRequest = CreateTestPullRequest();

        // Act
        var content = _generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("Test Pull Request");
        content.Should().Contain("#123");
    }

    [Fact]
    public void GenerateContent_ShouldIncludeAuthor()
    {
        // Arrange
        var pullRequest = CreateTestPullRequest();

        // Act
        var content = _generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("Test Author");
    }

    [Fact]
    public void GenerateContent_ShouldIncludeDescription_WhenEnabled()
    {
        // Arrange
        var pullRequest = CreateTestPullRequest();

        // Act
        var content = _generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("#### Description");
        content.Should().Contain("This is a test description");
    }

    [Fact]
    public void GenerateContent_ShouldTruncateDescription_WhenExceedsMaxLength()
    {
        // Arrange
        var settings = new WikiSettings
        {
            IncludeDescription = true,
            MaxDescriptionLength = 20
        };
        var optionsMock = new Mock<IOptions<WikiSettings>>();
        optionsMock.Setup(x => x.Value).Returns(settings);
        var generator = new WikiContentGenerator(optionsMock.Object, _loggerMock.Object);

        var pullRequest = CreateTestPullRequest() with
        {
            Description = "This is a very long description that should be truncated"
        };

        // Act
        var content = generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("...");
        content.Should().NotContain("truncated");
    }

    [Fact]
    public void GenerateContent_ShouldIncludeWorkItems_WhenEnabled()
    {
        // Arrange
        var pullRequest = CreateTestPullRequest() with
        {
            LinkedWorkItems = new List<WorkItem>
            {
                new()
                {
                    Id = 456,
                    Title = "Bug Fix",
                    Type = "Bug",
                    Url = "https://dev.azure.com/test/wi/456"
                }
            }
        };

        // Act
        var content = _generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("#### Linked Work Items");
        content.Should().Contain("Bug #456");
        content.Should().Contain("Bug Fix");
    }

    [Fact]
    public void GenerateContent_ShouldIncludeReviewers_WhenEnabled()
    {
        // Arrange
        var pullRequest = CreateTestPullRequest() with
        {
            Reviewers = new List<Reviewer>
            {
                new()
                {
                    Id = "reviewer1",
                    DisplayName = "John Reviewer",
                    Vote = 10,
                    IsRequired = true
                }
            }
        };

        // Act
        var content = _generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("#### Reviewers");
        content.Should().Contain("John Reviewer");
        content.Should().Contain("(Required)");
    }

    [Fact]
    public void GenerateContent_ShouldIncludeLabels_WhenEnabled()
    {
        // Arrange
        var pullRequest = CreateTestPullRequest() with
        {
            Labels = new List<string> { "feature", "documentation" }
        };

        // Act
        var content = _generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("#### Labels");
        content.Should().Contain("`feature`");
        content.Should().Contain("`documentation`");
    }

    [Fact]
    public void GenerateContent_WithCustomTemplate_ShouldApplyTemplate()
    {
        // Arrange
        var settings = new WikiSettings
        {
            CustomTemplate = "# {Title}\n\nBy: {Author}\nMerged: {Date}\n\n{Description}"
        };
        var optionsMock = new Mock<IOptions<WikiSettings>>();
        optionsMock.Setup(x => x.Value).Returns(settings);
        var generator = new WikiContentGenerator(optionsMock.Object, _loggerMock.Object);

        var pullRequest = CreateTestPullRequest();

        // Act
        var content = generator.GenerateContent(pullRequest);

        // Assert
        content.Should().Contain("# Test Pull Request");
        content.Should().Contain("By: Test Author");
        content.Should().Contain("This is a test description");
    }

    [Fact]
    public void MergeContent_WithNoExistingContent_ShouldReturnNewContent()
    {
        // Arrange
        var newContent = "## New Entry\n\nSome content";

        // Act
        var result = _generator.MergeContent(null, newContent, "Release Notes", false);

        // Assert
        result.Should().Contain("# Release Notes");
        result.Should().Contain("## New Entry");
    }

    [Fact]
    public void MergeContent_WithExistingContent_ShouldMergeAtTop()
    {
        // Arrange
        var existingContent = "# Release Notes\n\n## Old Entry\n\nOld content";
        var newContent = "## New Entry\n\nNew content";

        // Act
        var result = _generator.MergeContent(existingContent, newContent, null, true);

        // Assert
        result.Should().Contain("# Release Notes");
        result.Should().Contain("## New Entry");
        result.Should().Contain("## Old Entry");
        
        // New entry should come before old entry
        var newIndex = result.IndexOf("## New Entry");
        var oldIndex = result.IndexOf("## Old Entry");
        newIndex.Should().BeLessThan(oldIndex);
    }

    [Fact]
    public void MergeContent_WithExistingContent_ShouldMergeAtBottom()
    {
        // Arrange
        var existingContent = "# Release Notes\n\n## Old Entry\n\nOld content";
        var newContent = "## New Entry\n\nNew content";

        // Act
        var result = _generator.MergeContent(existingContent, newContent, null, false);

        // Assert
        result.Should().Contain("## Old Entry");
        result.Should().Contain("## New Entry");
        
        // Old entry should come before new entry
        var oldIndex = result.IndexOf("## Old Entry");
        var newIndex = result.IndexOf("## New Entry");
        oldIndex.Should().BeLessThan(newIndex);
    }

    private static PullRequest CreateTestPullRequest()
    {
        return new PullRequest
        {
            Id = 123,
            Title = "Test Pull Request",
            Description = "This is a test description",
            SourceBranch = "refs/heads/feature/test",
            TargetBranch = "refs/heads/main",
            Author = "Test Author",
            AuthorEmail = "test@example.com",
            CreatedDate = new DateTimeOffset(2026, 1, 15, 10, 0, 0, TimeSpan.Zero),
            CompletedDate = new DateTimeOffset(2026, 1, 15, 12, 0, 0, TimeSpan.Zero),
            RepositoryName = "TestRepo",
            ProjectName = "TestProject",
            Url = "https://dev.azure.com/test/pr/123",
            MergeCommitId = "abc123def456",
            LinkedWorkItems = [],
            Reviewers = [],
            Labels = []
        };
    }
}
