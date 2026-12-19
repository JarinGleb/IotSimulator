using IotSimulatorBackend.Application.Interfaces;
using IotSimulatorBackend.Domain;
using IotSimulatorBackend.Presentation.Models;

namespace IotSimulatorBackend.Application.Services
{
    public class TelemetryService
    {
        private readonly ITelemetryRepository _repository;

        public TelemetryService(ITelemetryRepository repository)
        {
            _repository = repository;
        }

        public async Task ProcessTelemetryAsync( TelemetryData telemetryData)
        {
            var record = new TelemetryRecord(Guid.NewGuid(), telemetryData);
            await _repository.SaveAsync(record);
        }

        public async Task<IEnumerable<TelemetryRecord>> GetRecentHistoryAsync(int count)
        {
            return await _repository.GetLatestAsync(count);
        }
    }
}
