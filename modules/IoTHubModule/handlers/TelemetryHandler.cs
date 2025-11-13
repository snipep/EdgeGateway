using System.Text;
using Microsoft.Azure.Devices.Client;
using IoTHubModule.client;
using System.Text.Json;
using IoTHubModule.data_model;
using Microsoft.Extensions.Logging;
using DotNetty.Codecs;

namespace IoTHubModule.handlers
{
    public class TelemetryHandler : ITelemetryHandler
    {
        private readonly ILogger<TelemetryHandler> _logger;

        public TelemetryHandler(ILogger<TelemetryHandler> logger)
        {
            _logger = logger;
        }

        public async Task<MessageResponse> HandleIncomingMessageAsync(Message message, object userContext)
        {
            if (userContext is not IoTEdgeClient client)
            {
                _logger.LogInformation("Error: Unable to get client from user context. Message cannot be processed.");
                return MessageResponse.Abandoned;
            }

            try
            {
                var messageBytes = message.GetBytes();
                var messageString = Encoding.UTF8.GetString(messageBytes);

                _logger.LogInformation("Received message on input {InputName} with {ByteCount} bytes", message.InputName, messageBytes.Length);

                if (message.InputName == "input1")
                {
                    var telemetry = JsonSerializer.Deserialize<TelemetryInput>(messageString);
                    if (telemetry != null)
                    {
                        telemetry.Payload["provessed_by_module"] = true;
                        telemetry.Payload["env"] = "Testing Environment";
                        telemetry.GatewayTimestamp = DateTime.UtcNow.ToString("o");

                        var outMessageString = JsonSerializer.Serialize(telemetry);

                        await client.SendEventAsync("output1", outMessageString);

                        _logger.LogInformation("Successfully processed & forwarded message.");
                    }
                }
                return MessageResponse.Completed;
            }
            catch (Exception ex)
            {
                _logger.LogInformation("Error processing message: {Message}", ex.Message);
                return MessageResponse.Abandoned;
            }
        }
    }
}