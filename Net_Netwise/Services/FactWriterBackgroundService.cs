using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Services
{
    public class FactWriterBackgroundService : BackgroundService
    {
        private readonly IFactQueue _factQueue;
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<FactWriterBackgroundService> _logger;

        public FactWriterBackgroundService(
            IFactQueue factQueue,
            IServiceProvider serviceProvider,
            ILogger<FactWriterBackgroundService> logger)
        {
            _factQueue = factQueue;
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("FactWriterBackgroundService is starting and subcribing to the queue.");

            try
            {
                await foreach (var fact in _factQueue.DequeueAllAsync(stoppingToken).WithCancellation(stoppingToken))
                {
                    _logger.LogDebug("Processing fact received from queue: {FactPreview}...",
                        fact.Length > 30 ? fact.Substring(0, 30) : fact);

                    try
                    {
                        using (var scope = _serviceProvider.CreateScope())
                        {
                            var repository = scope.ServiceProvider.GetRequiredService<ICatFactRepository>();
                            await repository.SaveAsync(fact);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred while processing a cat fact. Fact content: {Fact}", fact);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("FactWriterBackgroundService is shutting down gracefully.");
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "Fatal error in FactWriterBackgroundService. The background task has terminated.");
            }
        }
    }
}