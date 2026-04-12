using Microsoft.Extensions.Logging;
using Net_Netwise.Domain.Interfaces;

namespace Net_Netwise.Services;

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
        _logger.LogInformation("{Service} started, listening for facts.", nameof(FactWriterBackgroundService));

        try
        {
            await foreach (var fact in _factQueue.DequeueAllAsync(stoppingToken))
            {
                _logger.LogDebug("Dequeued fact: {Fact}", fact);

                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<ICatFactRepository>();
                    await repository.SaveAsync(fact);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Failed to persist fact. Skipping.");
                }
            }
        }
        catch (OperationCanceledException)
        {
            _logger.LogInformation("{Service} is shutting down gracefully.", nameof(FactWriterBackgroundService));
        }
        catch (Exception ex)
        {
            _logger.LogCritical(ex, "{Service} encountered a fatal error and has stopped.", nameof(FactWriterBackgroundService));
        }
    }
}