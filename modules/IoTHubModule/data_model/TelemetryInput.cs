using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace IoTHubModule.data_model
{
    public class TelemetryInput
    {
        [JsonPropertyName("iothub_gateway_id")]
        public string IoTHubGatewayId { get; set; } = string.Empty;
        [JsonPropertyName("iothub_device_id")]
        public string IoTHubDeviceId { get; set; } = string.Empty;
        [JsonPropertyName("env")]
        public string Environment { get; set; } = string.Empty;

        [JsonPropertyName("payload")]
        public Dictionary<string, object> Payload { get; set; } = new();
        [JsonPropertyName("gateway_timestamp")]
        public string GatewayTimestamp { get; set; } = string.Empty;
        public string DeviceID { get; internal set; }
    }
}