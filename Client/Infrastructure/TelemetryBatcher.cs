using System.Threading.Channels;

namespace Emulator.Infrastructure
{
    public class TelemetryBatcher<T> : IAsyncDisposable
    {
        private readonly Channel<T> _channel;
        private readonly int _batchSize;
        private readonly TimeSpan _flushInterval;
        private readonly Func<IReadOnlyList<T>, CancellationToken, Task> _onBatchReady;
        private readonly CancellationTokenSource _cts = new();
        private readonly Task _workerTask;

        public TelemetryBatcher(int maxBufferSize, int batchSize, TimeSpan flushInterval, Func<IReadOnlyList<T>, CancellationToken, Task> onBatchReady)
        {
            _batchSize = batchSize;
            _flushInterval = flushInterval;
            _onBatchReady = onBatchReady;

            var options = new BoundedChannelOptions(maxBufferSize)
            {
                FullMode = BoundedChannelFullMode.DropOldest,
                SingleReader = true,
                SingleWriter = false
            };

            _channel = Channel.CreateBounded<T>(options);
            _workerTask = Task.Run(ProcessBatchesAsync);
        }
        
        public void Enqueue(T item)
        {
            _channel.Writer.TryWrite(item);
        }

        private async Task ProcessBatchesAsync()
        {
            var batch = new List<T>(_batchSize);
            var reader = _channel.Reader;

            try
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    if (!await reader.WaitToReadAsync(_cts.Token))
                        break;

                    using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
                    timeoutCts.CancelAfter(_flushInterval);
                    
                    while (batch.Count < _batchSize)
                    {
                        try
                        {
                            if (reader.TryRead(out var item))
                            {
                                batch.Add(item);
                            }
                            else
                            {
                                await reader.WaitToReadAsync(timeoutCts.Token);
                            }
                        }
                        catch (OperationCanceledException) when (!_cts.Token.IsCancellationRequested)
                        {
                            break;
                        }
                    }

                    if (batch.Count > 0)
                    {
                        await _onBatchReady(batch, _cts.Token);
                        batch.Clear();
                    }
                }
            }
            catch (OperationCanceledException)
            {
                
            }
        }

        public async ValueTask DisposeAsync()
        {
            _channel.Writer.Complete();
            await _cts.CancelAsync();
            await _workerTask;
            _cts.Dispose();
        }
    }
}