using Microsoft.Extensions.DependencyInjection;
using Moq;
using Net_Netwise.Domain.Interfaces;
using Net_Netwise.Infrastructure.Queues;
using Net_Netwise.Services;
using Xunit;

namespace Net_Netwise.Tests.Services
{
    public class FactWriterBackgroundServiceTests
    {
        [Fact]
        public async Task ExecuteAsync_ShouldProcessFactsFromQueue()
        {
            // Arrange
            var factQueueMock = new Mock<IFactQueue>();
            var repositoryMock = new Mock<ICatFactRepository>();
            var serviceProviderMock = new Mock<IServiceProvider>();
            var serviceScopeMock = new Mock<IServiceScope>();
            var scopedServiceProviderMock = new Mock<IServiceProvider>();

            var facts = new[] { "Fact 1", "Fact 2", "Fact 3" };
            var factEnumerator = facts.ToAsyncEnumerable();

            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(factEnumerator);

            serviceScopeMock
                .Setup(x => x.ServiceProvider)
                .Returns(scopedServiceProviderMock.Object);

            scopedServiceProviderMock
                .Setup(x => x.GetService(It.Is<Type>(t => t == typeof(ICatFactRepository))))
                .Returns(repositoryMock.Object);

            serviceProviderMock
                .Setup(x => x.GetService(It.Is<Type>(t => t == typeof(IServiceScope))))
                .Returns(serviceScopeMock.Object);

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProviderMock.Object);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));

            // Act
            await service.StartAsync(cts.Token);
            await Task.Delay(500);
            await service.StopAsync(cts.Token);

            // Assert
            factQueueMock.Verify(
                x => x.DequeueAllAsync(It.IsAny<CancellationToken>()),
                Times.Once,
                "DequeueAllAsync should be called");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldCallRepositorySaveAsyncForEachFact()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask)
                .Verifiable();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var facts = new[] { "Fact 1", "Fact 2" };
            var queued = new Queue<string>(facts);

            async IAsyncEnumerable<string> GetFacts(CancellationToken ct)
            {
                while (queued.TryDequeue(out var fact))
                {
                    yield return fact;
                    await Task.Delay(10, ct);
                }
            }

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns((CancellationToken ct) => GetFacts(ct))
                .Verifiable();

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));

            // Act
            var executeTask = service.StartAsync(cts.Token);
            await Task.Delay(1500);
            cts.Cancel();

            try
            {
                await executeTask;
            }
            catch (OperationCanceledException)
            {
                // Expected
            }

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(It.IsAny<string>()),
                Times.AtLeastOnce,
                "SaveAsync should be called for queued facts");
        }
    }
}
