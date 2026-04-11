using Net_Netwise.Domain.Dto;
using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Services
{
    public class CatFactService : ICatFactService
    {
        private readonly ICatFactRepository _repository;

        public CatFactService(ICatFactRepository repository)
        {
            _repository = repository;
        }

        public async Task ProccesAndSaveAsync(CatFactResponse data)
        {
            await _repository.SaveAsync(data.Fact);
        }
    }
}
