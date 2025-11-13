using IoTHubModule.client;
using IoTHubModule.Simulator;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using Microsoft.Extensions.Logging; 



namespace IoTHubModule.Tests;

public class PublisherServiceTests
{
    [Fact]
    public async Task StartAsync_WhenRun_PublishesTelemetryAtLeastOnce()
    {
        var mockIoTHubClient = new Mock<IIoTEdgeClient>();
        var mockLogger = new Mock<ILogger<PublisherService>>();
        var publisherService = new PublisherService(mockIoTHubClient.Object, mockLogger.Object);

        await publisherService.StartAsync(CancellationToken.None);
        
        await Task.Delay(1000);

        await publisherService.StopAsync(CancellationToken.None);


        //Asert
        mockIoTHubClient.Verify(
            client => client.SendEventAsync("output1", It.Is<string>(s => !string.IsNullOrEmpty(s))),
            Times.AtLeastOnce);
    }
}