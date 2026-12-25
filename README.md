# IoT Edge Gateway

An Azure IoT Edge solution in C# (.NET 8). The `IoTHubModule` sends telemetry to Azure IoT Hub and handles commands sent back to the device.

| Path | Contents |
| --- | --- |
| `modules/IoTHubModule/` | Edge module. See its [README](modules/IoTHubModule/README.md) |
| `modules/IoTHubModule.Tests/` | Tests |
| `deployment.template.json` | IoT Edge deployment template |

## Build

```bash
dotnet build modules/IoTHubModule/IoTHubModule.csproj
```

Keep connection strings and registry credentials in a local `.env` file, which Git ignores.
