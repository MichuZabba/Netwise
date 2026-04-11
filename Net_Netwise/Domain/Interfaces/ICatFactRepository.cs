namespace Net_Netwise.Domain.Interfaces
{
    public interface ICatFactRepository
    {
        Task SaveAsync(string content);
    }
}