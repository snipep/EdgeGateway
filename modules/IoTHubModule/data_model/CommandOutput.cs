using System.Text.Json.Serialization;

namespace IoTHubModule.data_model
{
    public class CommandOutput
    {
        [JsonPropertyName("target_device_id")]
        public string TargetDeviceId { get; set; } = string.Empty;

        [JsonPropertyName("source_type")]
        public string SourceType { get; set; } = string.Empty;
        [JsonPropertyName("command_name")]
        public string CommandName { get; set; } = string.Empty;
        [JsonPropertyName("command_value")]
        public object? CommandValue { get; set; }
    }
}