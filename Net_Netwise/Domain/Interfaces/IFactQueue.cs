namespace Net_Netwise.Domain.Interfaces
{
    public interface IFactQueue
    {
        ValueTask EnqueueFactAsync(string fact);
        IAsyncEnumerable<string> DequeueAllAsync(CancellationToken ct);
    }
}