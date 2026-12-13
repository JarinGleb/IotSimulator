using Emulator.Core;
using Emulator.Core.Abstractions;
using Emulator.Infrastructure;
using Emulator.Domain;
using Emulator.Domain.VirtualBoards;
using Emulator.Domain.VirtualSensors;


namespace Emulator
{
    internal class Program
    {
        private static readonly HttpCommunicationStrategy Strategy = new HttpCommunicationStrategy(new HttpClient());

        static async Task Main(string[] args)
        {
            Console.WriteLine("=== DEPLOYMENT OF AN IoT SENSOR NETWORK ===");

            var boards = new List<IVirtualBoard>
            {
                new VirtualBoard(Guid.NewGuid(), Strategy)
                    .AttachSensor(new TemperatureSensor(Guid.NewGuid(), "Temperature Sensor")),
            };

            using var cts = new CancellationTokenSource();
            Console.CancelKeyPress += (sender, e) =>
            {
                e.Cancel = true;
                cts.Cancel();
            };

            
            var boardTasks = boards.Select(board => board.StartAsync(cts.Token)).ToList();

            Console.WriteLine($"All Virtual boards ({boards.Count} pcs.) have been successfully initialized and launched.\n");
            
            await Task.WhenAll(boardTasks);

        }

    }
}
