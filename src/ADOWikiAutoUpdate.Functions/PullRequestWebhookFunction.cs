using System.Text.Json;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Models.Webhooks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace ADOWikiAutoUpdate.Functions;

/// <summary>
/// Azure Function that handles Azure DevOps pull request webhooks.
/// </summary>
public sealed class PullRequestWebhookFunction
{
    private readonly IWebhookProcessor _webhookProcessor;
    private readonly IWebhookValidator _webhookValidator;
    private readonly ILogger<PullRequestWebhookFunction> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public PullRequestWebhookFunction(
        IWebhookProcessor webhookProcessor,
        IWebhookValidator webhookValidator,
        ILogger<PullRequestWebhookFunction> logger)
    {
        _webhookProcessor = webhookProcessor;
        _webhookValidator = webhookValidator;
        _logger = logger;
    }

    /// <summary>
    /// HTTP trigger function that receives Azure DevOps webhooks for pull request events.
    /// </summary>
    [Function("PullRequestCompleted")]
    public async Task<IActionResult> RunAsync(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "webhooks/pullrequest")] 
        HttpRequest req,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Received pull request webhook");

        try
        {
            // Validate payload size
            if (!_webhookValidator.ValidatePayloadSize(req.ContentLength ?? 0))
            {
                _logger.LogWarning("Payload size exceeds maximum allowed");
                return new StatusCodeResult(StatusCodes.Status413PayloadTooLarge);
            }

            // Read the request body
            using var reader = new StreamReader(req.Body);
            var requestBody = await reader.ReadToEndAsync(cancellationToken);
            var requestBytes = System.Text.Encoding.UTF8.GetBytes(requestBody);

            // Validate signature if configured
            var signature = req.Headers["X-Hub-Signature"].FirstOrDefault();
            if (!_webhookValidator.ValidateSignature(requestBytes, signature))
            {
                _logger.LogWarning("Invalid webhook signature");
                return new UnauthorizedResult();
            }

            // Deserialize payload
            var payload = JsonSerializer.Deserialize<PullRequestCompletedPayload>(requestBody, JsonOptions);
            
            if (payload == null)
            {
                _logger.LogWarning("Failed to deserialize webhook payload");
                return new BadRequestObjectResult(new { error = "Invalid payload format" });
            }

            // Log event details
            _logger.LogInformation(
                "Processing webhook: EventType={EventType}, PR={PullRequestId}, Repository={Repository}",
                payload.EventType,
                payload.Resource?.PullRequestId,
                payload.Resource?.Repository?.Name);

            // Check if this event should be processed
            if (!_webhookProcessor.ShouldProcess(payload))
            {
                _logger.LogInformation("Webhook does not meet processing criteria, skipping");
                return new OkObjectResult(new { status = "skipped", reason = "Does not meet processing criteria" });
            }

            // Process the webhook
            var result = await _webhookProcessor.ProcessPullRequestCompletedAsync(payload, cancellationToken);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Successfully processed webhook for PR #{PullRequestId}",
                    result.PullRequestId);

                return new OkObjectResult(new
                {
                    status = "success",
                    pullRequestId = result.PullRequestId,
                    wikiPath = result.WikiPath,
                    timestamp = result.Timestamp
                });
            }
            else
            {
                _logger.LogError(
                    "Failed to process webhook for PR #{PullRequestId}: {Error}",
                    result.PullRequestId,
                    result.ErrorMessage);

                return new ObjectResult(new
                {
                    status = "error",
                    pullRequestId = result.PullRequestId,
                    error = result.ErrorMessage
                })
                {
                    StatusCode = StatusCodes.Status500InternalServerError
                };
            }
        }
        catch (JsonException ex)
        {
            _logger.LogError(ex, "Error deserializing webhook payload");
            return new BadRequestObjectResult(new { error = "Invalid JSON payload", details = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error processing webhook");
            return new ObjectResult(new { error = "Internal server error", details = ex.Message })
            {
                StatusCode = StatusCodes.Status500InternalServerError
            };
        }
    }

    /// <summary>
    /// Health check endpoint for the function app.
    /// </summary>
    [Function("HealthCheck")]
    public IActionResult HealthCheck(
        [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "health")] 
        HttpRequest req)
    {
        _logger.LogDebug("Health check requested");
        
        return new OkObjectResult(new
        {
            status = "healthy",
            timestamp = DateTimeOffset.UtcNow,
            version = typeof(PullRequestWebhookFunction).Assembly.GetName().Version?.ToString() ?? "1.0.0"
        });
    }
}
