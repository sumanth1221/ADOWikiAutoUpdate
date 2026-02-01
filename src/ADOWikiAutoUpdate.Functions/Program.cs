using ADOWikiAutoUpdate.Infrastructure.Extensions;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var host = new HostBuilder()
    .ConfigureFunctionsWebApplication()
    .ConfigureServices((context, services) =>
    {
        // Add Application Insights telemetry
        services.AddApplicationInsightsTelemetryWorkerService();
        services.ConfigureFunctionsApplicationInsights();

        // Add all ADO Wiki Auto Update services
        services.AddAdoWikiAutoUpdate();

        // Configure logging
        services.AddLogging(logging =>
        {
            logging.AddConfiguration(context.Configuration.GetSection("Logging"));
            logging.SetMinimumLevel(LogLevel.Information);
        });
    })
    .Build();

host.Run();
