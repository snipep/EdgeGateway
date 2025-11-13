using Microsoft.Azure.Devices.Client;

namespace IoTHubModule.handlers
{
    public interface ITelemetryHandler
    {
        Task<MessageResponse> HandleIncomingMessageAsync(Message message, object userContext);
    }
}