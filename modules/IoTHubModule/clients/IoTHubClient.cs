using System.Configuration;
using System.Text;
using IoTHubModule.handlers;
using Microsoft.Azure.Devices.Client;
using Microsoft.Azure.Devices.Client.Transport.Mqtt;
using Microsoft.Extensions.Logging;

namespace IoTHubModule.client;

public sealed class IoTEdgeClient : IAsyncDisposable, IIoTEdgeClient
{
    private readonly ILogger<IoTEdgeClient> _logger;

    private readonly ModuleClient _client;
    private readonly ITelemetryHandler _telemetryHandler;

    private IoTEdgeClient(ModuleClient client, ITelemetryHandler telemetryHandler, ILogger<IoTEdgeClient> logger)
    {
        _client = client;
        _telemetryHandler = telemetryHandler;
        _logger = logger;
    }

    public static async Task<IoTEdgeClient> CreateAsync(ITelemetryHandler telemetryHandler, ILogger<IoTEdgeClient> logger)
    {
        var transportSettings = new MqttTransportSettings(TransportType.Mqtt_Tcp_Only);
        ITransportSettings[] settings = { transportSettings };

        var client = await ModuleClient.CreateFromEnvironmentAsync(settings);
        await client.OpenAsync();
        logger.LogInformation("IoT Hub Module Client Opened and initialized.");

        var edgeClient = new IoTEdgeClient(client, telemetryHandler, logger);
        await edgeClient.RegisterInputHandlerAsync("input1");

        return edgeClient;
    }

    public async Task SendEventAsync(string outputName, string message)
    {
        var msg = new Message(Encoding.UTF8.GetBytes(message));
        await _client.SendEventAsync(outputName, msg);
        _logger.LogInformation($"Telemetry sent to output '{outputName}'");
    }

    private async Task RegisterInputHandlerAsync(string inputName)
    {
        await _client.SetInputMessageHandlerAsync(
            inputName,
            (message, userContext) => _telemetryHandler.HandleIncomingMessageAsync(message, userContext),
            this);

        Console.WriteLine($"Message handler registered for input: '{inputName}'");
    }

    public async ValueTask DisposeAsync()
    {
        if (_client is not null)
        {
            try
            {
                Console.WriteLine("Closing IoT Hub Module Client.");
                await _client.CloseAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during client closure: {ex.Message}");
            }
            finally
            {
                _client.Dispose();
                Console.WriteLine("IoT Hub Module Client disposed.");
            }
        }
    }
}