using System.ComponentModel.DataAnnotations;

namespace ADOWikiAutoUpdate.Core.Configuration;

/// <summary>
/// Configuration for resilience policies.
/// </summary>
public sealed class ResilienceSettings
{
    /// <summary>
    /// Configuration section name.
    /// </summary>
    public const string SectionName = "Resilience";

    /// <summary>
    /// Maximum number of retry attempts.
    /// </summary>
    [Range(0, 10, ErrorMessage = "Retry count must be between 0 and 10")]
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    /// Initial delay between retries in milliseconds.
    /// </summary>
    [Range(100, 30000, ErrorMessage = "Retry delay must be between 100ms and 30s")]
    public int RetryDelayMilliseconds { get; set; } = 1000;

    /// <summary>
    /// Whether to use exponential backoff for retries.
    /// </summary>
    public bool UseExponentialBackoff { get; set; } = true;

    /// <summary>
    /// Maximum delay between retries in milliseconds.
    /// </summary>
    [Range(1000, 120000, ErrorMessage = "Max retry delay must be between 1s and 120s")]
    public int MaxRetryDelayMilliseconds { get; set; } = 30000;

    /// <summary>
    /// Circuit breaker failure threshold.
    /// </summary>
    [Range(1, 100, ErrorMessage = "Failure threshold must be between 1 and 100")]
    public int CircuitBreakerFailureThreshold { get; set; } = 5;

    /// <summary>
    /// Circuit breaker sampling duration in seconds.
    /// </summary>
    [Range(10, 300, ErrorMessage = "Sampling duration must be between 10s and 300s")]
    public int CircuitBreakerSamplingDurationSeconds { get; set; } = 30;

    /// <summary>
    /// Circuit breaker break duration in seconds.
    /// </summary>
    [Range(5, 300, ErrorMessage = "Break duration must be between 5s and 300s")]
    public int CircuitBreakerBreakDurationSeconds { get; set; } = 30;

    /// <summary>
    /// Request timeout in seconds.
    /// </summary>
    [Range(5, 120, ErrorMessage = "Timeout must be between 5s and 120s")]
    public int TimeoutSeconds { get; set; } = 30;
}
