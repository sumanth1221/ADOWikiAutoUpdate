using ADOWikiAutoUpdate.Core.Configuration;
using ADOWikiAutoUpdate.Core.Interfaces;
using ADOWikiAutoUpdate.Core.Services;
using ADOWikiAutoUpdate.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;
using Microsoft.Extensions.Options;
using Polly;

namespace ADOWikiAutoUpdate.Infrastructure.Extensions;

/// <summary>
/// Extension methods for service registration.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Adds all required services for the ADO Wiki Auto Update functionality.
    /// </summary>
    public static IServiceCollection AddAdoWikiAutoUpdate(this IServiceCollection services)
    {
        // Register configuration with validation
        services.AddOptions<AzureDevOpsSettings>()
            .BindConfiguration(AzureDevOpsSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<WikiSettings>()
            .BindConfiguration(WikiSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<WebhookSettings>()
            .BindConfiguration(WebhookSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<ResilienceSettings>()
            .BindConfiguration(ResilienceSettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddOptions<AISettings>()
            .BindConfiguration(AISettings.SectionName)
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Register core services
        services.AddScoped<IWikiContentGenerator, WikiContentGenerator>();
        services.AddScoped<IWebhookValidator, WebhookValidator>();
        services.AddScoped<IWebhookProcessor, WebhookProcessor>();

        // Register HTTP clients with resilience
        services.AddWikiHttpClient();
        services.AddPullRequestHttpClient();
        services.AddAIHttpClient();

        return services;
    }

    private static IServiceCollection AddWikiHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient<IWikiService, AzureDevOpsWikiService>()
            .ConfigureHttpClient((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<AzureDevOpsSettings>>().Value;
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            })
            .AddStandardResilienceHandler();

        return services;
    }

    private static IServiceCollection AddPullRequestHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient<IPullRequestService, AzureDevOpsPullRequestService>()
            .ConfigureHttpClient((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<AzureDevOpsSettings>>().Value;
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            })
            .AddStandardResilienceHandler();

        return services;
    }

    private static IServiceCollection AddAIHttpClient(this IServiceCollection services)
    {
        services.AddHttpClient<IAIContentService, AzureAIContentService>()
            .ConfigureHttpClient((sp, client) =>
            {
                var settings = sp.GetRequiredService<IOptions<AISettings>>().Value;
                client.Timeout = TimeSpan.FromSeconds(settings.TimeoutSeconds);
            })
            .AddStandardResilienceHandler();

        return services;
    }
}
