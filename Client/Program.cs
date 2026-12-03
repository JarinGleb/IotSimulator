using Emulator.Core;
using Emulator.Core.Abstractions;
using Emulator.Infrastructure;
using Emulator.Domain;


namespace Emulator
{
    internal class Program
    {
        private static readonly HttpCommunicationStrategy strategy = new HttpCommunicationStrategy(new HttpClient());

        static void Main(string[] args)
        {
            Console.WriteLine("=== DEPLOYMENT OF AN IoT SENSOR NETWORK ===");

            var Boards = new List<IVirtualBoard>
            {
                //new VirtualBoard { Id = "esp32-kitchen", IntervalMilliseconds = 2000, MinTemp = 22.0, MaxTemp = 28.0 },
                //new VirtualBoard { Id = "esp32-bedroom", IntervalMilliseconds = 3000, MinTemp = 19.0, MaxTemp = 22.0 },
                //new VirtualBoard { Id = "esp32-server-room", IntervalMilliseconds = 5000, MinTemp = 16.0, MaxTemp = 19.0 }
            };

            //Console.WriteLine($"All sensors ({sensorTasks.Count} pcs.) have been successfully initialized and launched.\n");

        }

    }
}
