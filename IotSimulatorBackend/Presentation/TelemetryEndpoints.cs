using System.Globalization;
using IotSimulatorBackend.Application.Services;
using IotSimulatorBackend.Presentation.Hubs;
using IotSimulatorBackend.Presentation.Models;
using Microsoft.AspNetCore.SignalR;

namespace IotSimulatorBackend.Presentation
{
    public static class TelemetryEndpoints
    {
        public static void MapTelemetryEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/api/telemetry");

            group.MapPost("/", async (TelemetryData telemetryData, TelemetryService telemetryService, IHubContext<TelemetryHub> hubContext) =>
            {
                await telemetryService.ProcessTelemetryAsync(telemetryData);

                await hubContext.Clients.All.SendAsync("ReceiveTelemetry", new
                {
                    deviceId = telemetryData.DeviceId.ToString(),
                    temperature = telemetryData.Readings,
                    timestamp = telemetryData.Timestamp.ToString("HH:mm:ss", CultureInfo.InvariantCulture)
                });

                return Results.Ok(new { message = "Data received and translating" });

            });

            group.MapGet("/latest", async (TelemetryService telemetryService) =>
            {
                var history = await telemetryService.GetRecentHistoryAsync(10);
                return Results.Ok(history);
            });
        }
    }
}
