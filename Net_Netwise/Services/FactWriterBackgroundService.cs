using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Services
{
    public class FactWriterBackgroundService : BackgroundService
    {
        private readonly IFactQueue _factQueue;
        private readonly IServiceProvider serviceProvider;

        public FactWriterBackgroundService(IFactQueue factQueue, IServiceProvider serviceProvider)
        {
            _factQueue = factQueue;
            this.serviceProvider = serviceProvider;
        }
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await foreach (var fact in _factQueue.DequeueAllAsync(stoppingToken))
            {
                using var scope = serviceProvider.CreateScope();
                {
                    var repository = scope.ServiceProvider.GetRequiredService<ICatFactRepository>();
                    await repository.SaveAsync(fact);   
                }

            }
        }
    }
}
