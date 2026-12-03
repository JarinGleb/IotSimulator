using IotSimulator.Core;
using IotSimulator.Models;
using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace IotSimulator.Infrastructure
{
    public class HttpCommunicationStrategy : ICommunicationStrategy
    {
        private readonly HttpClient _httpClient = new();
        private readonly string _serverUrl;

        public HttpCommunicationStrategy(string serverUrl)
        {
            _serverUrl = serverUrl;
        }

        public Task ConnectAsync()
        {
            return Task.CompletedTask;
        }

        public async Task SendTelemetryAsync(TelemetryData telemetryData)
        {
            try
            {
                var payload = new { DeviceId = telemetryData.DeviceId, Temperature = telemetryData.Temperature, Timestamp = telemetryData.Timestamp };
                HttpResponseMessage response = await _httpClient.PostAsJsonAsync(_serverUrl, payload);

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"[HTTP Success] {telemetryData.DeviceId} -> {telemetryData.Temperature}°C");
                }
                else
                {
                    Console.WriteLine($"[HTTP Error] Server returned {response.StatusCode}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HTTP Exception] Failed to send: {ex.Message}");
            }
        }
    }
}
