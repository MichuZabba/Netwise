using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Infrastructure.Repositories
{
    public class CatFactRepository : ICatFactRepository
    {
        private const string FilePath = "facts.txt";

        public async Task SaveAsync(string content)
        {
            await File.AppendAllTextAsync(FilePath, content + Environment.NewLine);
        }
    }
}
