using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Moq;
using Net_Netwise.Domain.Interfaces;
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
            var repositoryMock = new Mock<ICatFactRepository>();
            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<FactWriterBackgroundService>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var facts = new[] { "Fact 1", "Fact 2", "Fact 3" };

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(FactEnumerator(facts));

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider,
                loggerMock.Object);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            // Act
            await service.StartAsync(cts.Token);
            await Task.Delay(500);
            await service.StopAsync(cts.Token);

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(It.IsAny<string>()),
                Times.AtLeastOnce,
                "Repository.SaveAsync should be called for each fact");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldCallRepositorySaveAsyncWithCorrectFact()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<FactWriterBackgroundService>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var expectedFact = "Cats spend 70% of their lives sleeping.";
            var facts = new[] { expectedFact };

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(FactEnumerator(facts));

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider,
                loggerMock.Object);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            // Act
            await service.StartAsync(cts.Token);
            await Task.Delay(500);
            await service.StopAsync(cts.Token);

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(expectedFact),
                Times.Once,
                "Repository.SaveAsync should be called with the correct fact");
        }

        [Fact]
        public async Task ExecuteAsync_ShouldContinueProcessingWhenRepositoryThrowsException()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            var callCount = 0;

            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .Callback(() =>
                {
                    callCount++;
                    if (callCount == 1)
                    {
                        throw new IOException("Disk error");
                    }
                })
                .Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<FactWriterBackgroundService>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var facts = new[] { "Fact 1", "Fact 2", "Fact 3" };

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(FactEnumerator(facts));

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider,
                loggerMock.Object);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            // Act
            await service.StartAsync(cts.Token);
            await Task.Delay(500);
            await service.StopAsync(cts.Token);

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(It.IsAny<string>()),
                Times.AtLeast(2),
                "Service should continue processing even after exception");
        }

        [Fact]
        public async Task StartAsync_ShouldLogWhenServiceStarts()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<FactWriterBackgroundService>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(EnumerateEmptyAsync());
        
            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider,
                loggerMock.Object);

            // Act
            var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));
            await service.StartAsync(cts.Token);
            await Task.Delay(200);
            await service.StopAsync(CancellationToken.None);

            // Assert
            loggerMock.Verify(
                x => x.Log(
                    It.IsAny<LogLevel>(),
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.AtLeastOnce);
        }

        private static async IAsyncEnumerable<string> EnumerateEmptyAsync()
        {
            await Task.Delay(100);
            yield break;
        }

        [Fact]
        public async Task ExecuteAsync_ShouldProcessAllFactsInQueue()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            var savedFacts = new List<string>();

            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .Callback<string>(f => savedFacts.Add(f))
                .Returns(Task.CompletedTask);

            var loggerMock = new Mock<ILogger<FactWriterBackgroundService>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var facts = new[] { "Fact 1", "Fact 2", "Fact 3", "Fact 4", "Fact 5" };

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(FactEnumerator(facts));

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider,
                loggerMock.Object);

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(3));

            // Act
            await service.StartAsync(cts.Token);
            await Task.Delay(1000);
            await service.StopAsync(cts.Token);

            // Assert
            Assert.True(savedFacts.Count >= facts.Length, "All facts should be processed");
        }

        private static async IAsyncEnumerable<string> FactEnumerator(string[] facts)
        {
            foreach (var fact in facts)
            {
                yield return fact;
                await Task.Delay(10);
            }
        }

        [Fact]
        public async Task StartAsync_ShouldHandleOperationCanceledExceptionGracefully()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            var loggerMock = new Mock<ILogger<FactWriterBackgroundService>>();

            var serviceCollection = new ServiceCollection();
            serviceCollection.AddScoped(_ => repositoryMock.Object);
            var serviceProvider = serviceCollection.BuildServiceProvider();

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.DequeueAllAsync(It.IsAny<CancellationToken>()))
                .Returns(CancelledEnumerator());

            var service = new FactWriterBackgroundService(
                factQueueMock.Object,
                serviceProvider,
                loggerMock.Object);

            var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(50));

            // Act & Assert - Should not throw
            var task = service.StartAsync(cts.Token);
            await Task.Delay(200);
            await service.StopAsync(CancellationToken.None);
        }

        private static async IAsyncEnumerable<string> CancelledEnumerator()
        {
            await Task.Delay(100);
            yield break;
        }
    }
}
