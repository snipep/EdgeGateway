using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using System;
using System.Threading.Tasks;
using IoTHubModule.client;
using IoTHubModule.handlers;
using IoTHubModule.Simulator;

namespace IoTHubModule
{
    class Program
    {
        static async Task Main(string[] args)
        {
            Log.Logger = new LoggerConfiguration()
                .ReadFrom.Configuration(new ConfigurationBuilder()
                    .AddJsonFile("appsettings.json")
                    .Build())
                .CreateLogger();

            try
            {
                Log.Information("IoT Hub Module Starting Up...");
                Log.Information("Configuring host...");

                var host = Host.CreateDefaultBuilder(args)
                    .UseSerilog()
                    .ConfigureServices((ContextBoundObject, service) =>
                    {
                        service.AddSingleton<ITelemetryHandler, TelemetryHandler>();
                        service.AddSingleton<IIoTEdgeClient>(serviceProvider =>
                        {
                            var telemetryHandler = serviceProvider.GetRequiredService<ITelemetryHandler>();
                            var logger = serviceProvider.GetRequiredService<ILogger<IoTEdgeClient>>();
                            
                            // This safely calls the async method during startup
                            return IoTEdgeClient.CreateAsync(telemetryHandler, logger)
                                                .GetAwaiter()
                                                .GetResult();
                        });
                        service.AddHostedService<PublisherService>();
                    })
                    .Build();

                Log.Information("Application is running. Press Ctrl+C to shut down.");
                await host.RunAsync();
            }
            catch (Exception ex)
            {
                Log.Fatal(ex, "Application failed to start correctly.");
            }
            finally
            {
                Log.Fatal("Shutting down...");
                await Log.CloseAndFlushAsync();
            }
        }
    }
}