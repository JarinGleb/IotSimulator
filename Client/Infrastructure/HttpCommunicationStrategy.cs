
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;
using Emulator.Core.Models;
using Emulator.Core.Abstractions;

namespace Emulator.Infrastructure
{
    public class HttpCommunicationStrategy : ICommunicationStrategy
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint;
        public HttpCommunicationStrategy(HttpClient httpClient, string endpoint = "https://localhost:7225/api/telemetry/")
        {
            _httpClient = httpClient;
            _endpoint = endpoint;
        }

        public async Task SendTelemetryAsync(TelemetryData telemetryData, CancellationToken cancellationToken = default)
        {
            try
            {
                using HttpResponseMessage response = await _httpClient.PostAsJsonAsync(
                    _endpoint,
                    telemetryData,
                    cancellationToken
                );

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[HTTP Success] {telemetryData.DeviceId}");
                }
                else
                {
                    Console.WriteLine($"[HTTP Error] Server returned {response.StatusCode}");
                }
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"[HTTP Canceled] {telemetryData.DeviceId}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HTTP Exception] Failed to send: {ex.Message}");
            }
        }
    }
}
