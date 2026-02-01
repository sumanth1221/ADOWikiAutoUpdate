using System.Security.Cryptography;
using System.Text;
using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ADOWikiAutoUpdate.Core.Services;

/// <summary>
/// Validates webhook payloads and signatures.
/// </summary>
public sealed class WebhookValidator : IWebhookValidator
{
    private readonly WebhookSettings _settings;
    private readonly ILogger<WebhookValidator> _logger;

    public WebhookValidator(
        IOptions<WebhookSettings> settings,
        ILogger<WebhookValidator> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    /// <inheritdoc />
    public bool ValidateSignature(byte[] payload, string? signature)
    {
        if (!_settings.ValidateSignature)
        {
            _logger.LogDebug("Signature validation is disabled");
            return true;
        }

        if (string.IsNullOrWhiteSpace(_settings.SharedSecret))
        {
            _logger.LogWarning("Signature validation is enabled but no shared secret is configured");
            return true;
        }

        if (string.IsNullOrWhiteSpace(signature))
        {
            _logger.LogWarning("Signature validation failed: no signature provided");
            return false;
        }

        try
        {
            // Azure DevOps uses HMAC-SHA1 for webhook signatures
            using var hmac = new HMACSHA1(Encoding.UTF8.GetBytes(_settings.SharedSecret));
            var expectedSignature = Convert.ToBase64String(hmac.ComputeHash(payload));

            var isValid = string.Equals(signature, expectedSignature, StringComparison.Ordinal);
            
            if (!isValid)
            {
                _logger.LogWarning("Signature validation failed: signature mismatch");
            }

            return isValid;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error validating webhook signature");
            return false;
        }
    }

    /// <inheritdoc />
    public bool ValidatePayloadSize(long payloadSize)
    {
        var isValid = payloadSize <= _settings.MaxPayloadSizeBytes;
        
        if (!isValid)
        {
            _logger.LogWarning(
                "Payload size validation failed: {PayloadSize} bytes exceeds maximum of {MaxSize} bytes",
                payloadSize,
                _settings.MaxPayloadSizeBytes);
        }

        return isValid;
    }
}
