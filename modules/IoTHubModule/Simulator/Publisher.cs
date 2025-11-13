using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using IoTHubModule.client;
using IoTHubModule.data_model;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace IoTHubModule.Simulator
{
    // Implement the IHostedService interface
    public class PublisherService : IHostedService, IDisposable, IPublisherService
    {
        private static readonly Random Rng = new Random();
        private readonly IIoTEdgeClient _ioTEdgeClient;
        private readonly ILogger<PublisherService> _logger;
        private Task? _executingTask;
        private CancellationTokenSource? _stoppingCts;

        // Dependencies are now injected by the host!
        public PublisherService(IIoTEdgeClient ioTEdgeClient, ILogger<PublisherService> logger)
        {
            _ioTEdgeClient = ioTEdgeClient;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Publisher Service is starting.");
            _stoppingCts = new CancellationTokenSource();

            // Store the task we're executing
            _executingTask = PublishPayloadLoopAsync(_stoppingCts.Token);

            // If the task is completed then return it, otherwise it's running
            return _executingTask.IsCompleted ? _executingTask : Task.CompletedTask;
        }

        public async Task StopAsync(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Publisher Service is stopping.");

            if (_executingTask == null)
            {
                return;
            }

            try
            {
                // Signal cancellation to the executing method
                _stoppingCts?.Cancel();
            }
            finally
            {
                // Wait until the task completes or the stop token triggers
                await Task.WhenAny(_executingTask, Task.Delay(Timeout.Infinite, cancellationToken));
            }
        }

        private async Task PublishPayloadLoopAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                try
                {
                    var payload = CreatePayload();
                    var payloadString = JsonSerializer.Serialize(payload);

                    await _ioTEdgeClient.SendEventAsync("output1", payloadString);
                    _logger.LogInformation("Published simulated telemetry for device {DeviceId}", payload.IoTHubDeviceId);

                    await Task.Delay(5000, cancellationToken); // Publish every 5 seconds
                }
                catch (TaskCanceledException)
                {
                    // This is expected when stopping, so we can ignore it.
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred in the publisher service loop.");
                }
            }
        }

        private TelemetryInput CreatePayload()
        {
            return new TelemetryInput
            {
                IoTHubGatewayId = "dev-gateway-emu-01",
                IoTHubDeviceId = $"device-emu-0{Rng.Next(1, 8)}",
                Environment = "Development",
                Payload = new Dictionary<string, object>
                {
                    { "temperature", Math.Round(Rng.NextDouble() * 30 + 10, 2) }, // More realistic temp
                    { "humidity", Math.Round(Rng.NextDouble() * 50 + 40, 2) }, // More realistic humidity
                },
                GatewayTimestamp = DateTime.UtcNow.ToString("o")
            };
        }
        
        public void Dispose()
        {
            _stoppingCts?.Dispose();
        }
    }
}