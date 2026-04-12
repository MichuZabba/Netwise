using Net_Netwise.Domain.Interfaces;
using System.Diagnostics;
using System.Threading.Channels;

namespace Net_Netwise.Infrastructure.Queues
{
    public class FactQueue : IFactQueue
    {
        private readonly Channel<string> _queue = Channel.CreateBounded<string>(1000);

        public async ValueTask EnqueueFactAsync(string fact) =>
            await _queue.Writer.WriteAsync(fact);

        public IAsyncEnumerable<string> DequeueAllAsync(CancellationToken ct) =>
            _queue.Reader.ReadAllAsync(ct);
    }
}
