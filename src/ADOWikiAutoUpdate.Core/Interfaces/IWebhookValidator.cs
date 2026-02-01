namespace ADOWikiAutoUpdate.Core.Interfaces;

/// <summary>
/// Service for validating webhook signatures.
/// </summary>
public interface IWebhookValidator
{
    /// <summary>
    /// Validates the HMAC signature of a webhook payload.
    /// </summary>
    /// <param name="payload">The raw payload bytes.</param>
    /// <param name="signature">The signature from the request header.</param>
    /// <returns>True if the signature is valid.</returns>
    bool ValidateSignature(byte[] payload, string? signature);

    /// <summary>
    /// Validates the payload size.
    /// </summary>
    /// <param name="payloadSize">The size of the payload in bytes.</param>
    /// <returns>True if the size is within limits.</returns>
    bool ValidatePayloadSize(long payloadSize);
}
