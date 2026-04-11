using Net_Netwise.Domain.Dto;

namespace Net_Netwise.Domain.Interfaces
{
    public interface ICatFactService
    {
        Task ProccesAndSaveAsync(CatFactResponse data);
    }
}