using Microsoft.Azure.Devices.Client;

namespace IoTHubModule.client
{
    public interface IIoTEdgeClient
    {
        Task SendEventAsync(String outputname, string message);
        // Task CreateAsync();
        // Task RegisterInputHandlerAsync(string inputName);
        // Task DisposeAsync();
    }
    
}
