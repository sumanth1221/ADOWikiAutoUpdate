using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Models.Webhooks;
using ADOWikiAutoUpdate.Core.Services;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace ADOWikiAutoUpdate.Tests.Services;

public class WebhookValidatorTests
{
    private readonly Mock<ILogger<WebhookValidator>> _loggerMock;
    private readonly WebhookSettings _webhookSettings;
    private readonly WebhookValidator _validator;

    public WebhookValidatorTests()
    {
        _loggerMock = new Mock<ILogger<WebhookValidator>>();
        _webhookSettings = new WebhookSettings
        {
            ValidateSignature = true,
            SharedSecret = "test-secret",
            MaxPayloadSizeBytes = 1048576
        };

        var optionsMock = new Mock<IOptions<WebhookSettings>>();
        optionsMock.Setup(x => x.Value).Returns(_webhookSettings);

        _validator = new WebhookValidator(optionsMock.Object, _loggerMock.Object);
    }

    [Fact]
    public void ValidatePayloadSize_WithinLimit_ShouldReturnTrue()
    {
        // Act
        var result = _validator.ValidatePayloadSize(1024);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidatePayloadSize_ExceedsLimit_ShouldReturnFalse()
    {
        // Act
        var result = _validator.ValidatePayloadSize(2097152); // 2MB

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidatePayloadSize_AtLimit_ShouldReturnTrue()
    {
        // Act
        var result = _validator.ValidatePayloadSize(1048576); // Exactly 1MB

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateSignature_WhenDisabled_ShouldReturnTrue()
    {
        // Arrange
        var settings = new WebhookSettings { ValidateSignature = false };
        var optionsMock = new Mock<IOptions<WebhookSettings>>();
        optionsMock.Setup(x => x.Value).Returns(settings);
        var validator = new WebhookValidator(optionsMock.Object, _loggerMock.Object);

        // Act
        var result = validator.ValidateSignature(new byte[0], null);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateSignature_WithNoSharedSecret_ShouldReturnTrue()
    {
        // Arrange
        var settings = new WebhookSettings
        {
            ValidateSignature = true,
            SharedSecret = ""
        };
        var optionsMock = new Mock<IOptions<WebhookSettings>>();
        optionsMock.Setup(x => x.Value).Returns(settings);
        var validator = new WebhookValidator(optionsMock.Object, _loggerMock.Object);

        // Act
        var result = validator.ValidateSignature(new byte[0], null);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ValidateSignature_WithNoProvidedSignature_ShouldReturnFalse()
    {
        // Act
        var result = _validator.ValidateSignature(new byte[] { 1, 2, 3 }, null);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateSignature_WithEmptySignature_ShouldReturnFalse()
    {
        // Act
        var result = _validator.ValidateSignature(new byte[] { 1, 2, 3 }, "");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ValidateSignature_WithInvalidSignature_ShouldReturnFalse()
    {
        // Act
        var result = _validator.ValidateSignature(new byte[] { 1, 2, 3 }, "invalid-signature");

        // Assert
        result.Should().BeFalse();
    }
}

public class WebhookProcessorShouldProcessTests
{
    [Fact]
    public void ShouldProcess_WithNullResource_ShouldReturnFalse()
    {
        // Arrange
        var processor = CreateWebhookProcessor();
        var payload = new PullRequestCompletedPayload { Resource = null };

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithNonCompletedPR_AndNonMergedEvent_ShouldReturnFalse()
    {
        // Arrange
        var processor = CreateWebhookProcessor();
        var payload = CreateValidPayload();
        payload.Resource!.Status = "active";
        payload.EventType = "git.pullrequest.updated"; // Not a merged event

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithMergedEvent_ButActiveStatus_ShouldReturnFalse()
    {
        // Arrange - merged event type with non-completed status should NOT pass
        // because we require status to be "completed" regardless of event type
        var processor = CreateWebhookProcessor();
        var payload = CreateValidPayload();
        payload.Resource!.Status = "active";
        payload.EventType = "git.pullrequest.merged";

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert - should be false because status is not "completed"
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithMergedEventAndCompletedStatus_ShouldReturnTrue()
    {
        // Arrange - merged event with completed status should pass
        var processor = CreateWebhookProcessor();
        var payload = CreateValidPayload();
        payload.Resource!.Status = "completed";
        payload.EventType = "git.pullrequest.merged";

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ShouldProcess_WithCompletedPRToMain_ShouldReturnTrue()
    {
        // Arrange
        var processor = CreateWebhookProcessor();
        var payload = CreateValidPayload();

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void ShouldProcess_WithNonAllowedBranch_ShouldReturnFalse()
    {
        // Arrange
        var processor = CreateWebhookProcessor();
        var payload = CreateValidPayload();
        payload.Resource!.TargetRefName = "refs/heads/develop";

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithExcludedRepository_ShouldReturnFalse()
    {
        // Arrange
        var webhookSettings = new WebhookSettings
        {
            OnlyCompletedPullRequests = true,
            AllowedTargetBranches = ["refs/heads/main"],
            ExcludedRepositories = ["ExcludedRepo"]
        };
        var processor = CreateWebhookProcessor(webhookSettings: webhookSettings);
        var payload = CreateValidPayload();
        payload.Resource!.Repository!.Name = "ExcludedRepo";

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithExcludedLabel_ShouldReturnFalse()
    {
        // Arrange
        var processor = CreateWebhookProcessor();
        var payload = CreateValidPayload();
        payload.Resource!.Labels = [new LabelInfo { Name = "no-wiki", Active = true }];

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithRequiredLabelMissing_ShouldReturnFalse()
    {
        // Arrange
        var webhookSettings = new WebhookSettings
        {
            OnlyCompletedPullRequests = true,
            AllowedTargetBranches = ["refs/heads/main"],
            RequiredLabels = ["release-notes"]
        };
        var processor = CreateWebhookProcessor(webhookSettings: webhookSettings);
        var payload = CreateValidPayload();
        payload.Resource!.Labels = [];

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public void ShouldProcess_WithRequiredLabelPresent_ShouldReturnTrue()
    {
        // Arrange
        var webhookSettings = new WebhookSettings
        {
            OnlyCompletedPullRequests = true,
            AllowedTargetBranches = ["refs/heads/main"],
            RequiredLabels = ["release-notes"]
        };
        var processor = CreateWebhookProcessor(webhookSettings: webhookSettings);
        var payload = CreateValidPayload();
        payload.Resource!.Labels = [new LabelInfo { Name = "release-notes", Active = true }];

        // Act
        var result = processor.ShouldProcess(payload);

        // Assert
        result.Should().BeTrue();
    }

    private static WebhookProcessor CreateWebhookProcessor(
        WebhookSettings? webhookSettings = null)
    {
        var wikiServiceMock = new Mock<Core.Interfaces.IWikiService>();
        var prServiceMock = new Mock<Core.Interfaces.IPullRequestService>();
        var contentGeneratorMock = new Mock<Core.Interfaces.IWikiContentGenerator>();
        var loggerMock = new Mock<ILogger<WebhookProcessor>>();

        var wikiSettings = new WikiSettings
        {
            WikiName = "TestWiki",
            WikiProject = "TestProject",
            BasePath = "/Release-Notes"
        };

        webhookSettings ??= new WebhookSettings
        {
            OnlyCompletedPullRequests = true,
            AllowedTargetBranches = ["refs/heads/main", "refs/heads/master"],
            ExcludedLabels = ["no-wiki", "skip-release-notes"]
        };

        var wikiOptionsMock = new Mock<IOptions<WikiSettings>>();
        wikiOptionsMock.Setup(x => x.Value).Returns(wikiSettings);

        var webhookOptionsMock = new Mock<IOptions<WebhookSettings>>();
        webhookOptionsMock.Setup(x => x.Value).Returns(webhookSettings);

        var aiContentServiceMock = new Mock<IAIContentService>();
        aiContentServiceMock.Setup(x => x.IsEnabled).Returns(false);

        return new WebhookProcessor(
            wikiServiceMock.Object,
            prServiceMock.Object,
            contentGeneratorMock.Object,
            aiContentServiceMock.Object,
            wikiOptionsMock.Object,
            webhookOptionsMock.Object,
            loggerMock.Object);
    }

    private static PullRequestCompletedPayload CreateValidPayload()
    {
        return new PullRequestCompletedPayload
        {
            EventType = "git.pullrequest.merged",
            Resource = new PullRequestResource
            {
                PullRequestId = 123,
                Status = "completed",
                Title = "Test PR",
                TargetRefName = "refs/heads/main",
                SourceRefName = "refs/heads/feature/test",
                CreationDate = DateTimeOffset.UtcNow.AddDays(-1),
                ClosedDate = DateTimeOffset.UtcNow,
                Repository = new RepositoryInfo
                {
                    Id = "repo-123",
                    Name = "TestRepo",
                    Project = new ProjectInfo
                    {
                        Id = "project-123",
                        Name = "TestProject"
                    }
                },
                CreatedBy = new IdentityInfo
                {
                    DisplayName = "Test User",
                    UniqueName = "test@example.com"
                },
                Labels = []
            }
        };
    }
}
