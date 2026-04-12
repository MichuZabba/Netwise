using Net_Netwise.Infrastructure.Queues;
using Xunit;

namespace Net_Netwise.Tests.Infrastructure.Queues
{
    public class FactQueueTests
    {
        [Fact]
        public async Task EnqueueFactAsync_ShouldAddFactToQueue()
        {
            // Arrange
            var queue = new FactQueue();
            var fact = "Cats have over 20 vocalizations.";

            // Act
            await queue.EnqueueFactAsync(fact);

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var result = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();
            
            Assert.Equal(fact, result);
        }

        [Fact]
        public async Task DequeueAllAsync_ShouldReturnAllEnqueuedFacts()
        {
            // Arrange
            var queue = new FactQueue();
            var facts = new[] { "Fact 1", "Fact 2", "Fact 3" };

            foreach (var fact in facts)
            {
                await queue.EnqueueFactAsync(fact);
            }

            // Act
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var dequeuedFacts = new List<string>();
            
            await foreach (var fact in queue.DequeueAllAsync(cts.Token))
            {
                dequeuedFacts.Add(fact);
                if (dequeuedFacts.Count == facts.Length)
                {
                    break;
                }
            }

            // Assert
            Assert.Equal(facts.Length, dequeuedFacts.Count);
            for (int i = 0; i < facts.Length; i++)
            {
                Assert.Equal(facts[i], dequeuedFacts[i]);
            }
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldHandleMultipleConcurrentWrites()
        {
            // Arrange
            var queue = new FactQueue();
            var tasks = new List<Task>();
            var factCount = 100;

            // Act
            for (int i = 0; i < factCount; i++)
            {
                int index = i;
                tasks.Add(queue.EnqueueFactAsync($"Fact {index}").AsTask());
            }

            await Task.WhenAll(tasks);

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var count = 0;
            
            await foreach (var _ in queue.DequeueAllAsync(cts.Token))
            {
                count++;
                if (count == factCount) break;
            }

            Assert.Equal(factCount, count);
        }

        [Fact]
        public async Task DequeueAllAsync_ShouldRespectCancellationToken()
        {
            // Arrange
            var queue = new FactQueue();
            await queue.EnqueueFactAsync("Fact 1");

            var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(100));

            // Act & Assert
            await Assert.ThrowsAsync<OperationCanceledException>(
                async () =>
                {
                    var count = 0;
                    await foreach (var _ in queue.DequeueAllAsync(cts.Token))
                    {
                        count++;
                        await Task.Delay(50);
                    }
                });
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldHandleEmptyString()
        {
            // Arrange
            var queue = new FactQueue();

            // Act
            await queue.EnqueueFactAsync("");

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var result = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();
            
            Assert.Equal("", result);
        }

        [Fact]
        public async Task DequeueAllAsync_ShouldMaintainFIFOOrder()
        {
            // Arrange
            var queue = new FactQueue();
            var facts = new[] { "First", "Second", "Third", "Fourth", "Fifth" };

            foreach (var fact in facts)
            {
                await queue.EnqueueFactAsync(fact);
            }

            // Act
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var dequeuedFacts = new List<string>();
            
            await foreach (var fact in queue.DequeueAllAsync(cts.Token))
            {
                dequeuedFacts.Add(fact);
                if (dequeuedFacts.Count == facts.Length)
                {
                    break;
                }
            }

            // Assert
            Assert.Equal(facts, dequeuedFacts);
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldHandleLargeFacts()
        {
            // Arrange
            var queue = new FactQueue();
            var largeFact = new string('a', 10000);

            // Act
            await queue.EnqueueFactAsync(largeFact);

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var result = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();

            Assert.NotNull(result);
            Assert.Equal(largeFact, result);
            Assert.Equal(10000, result.Length);
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldHandleNullFact()
        {
            // Arrange
            var queue = new FactQueue();
            string? nullFact = null;

            // Act
            await queue.EnqueueFactAsync(nullFact!);

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var result = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();

            Assert.Null(result);
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldHandleUnicodeCharacters()
        {
            // Arrange
            var queue = new FactQueue();
            var unicodeFact = "Котики 😺 Кошки 🐱 and memes";

            // Act
            await queue.EnqueueFactAsync(unicodeFact);

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var result = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();

            Assert.Equal(unicodeFact, result);
        }

        [Fact]
        public async Task DequeueAllAsync_ShouldBlockUntilCancelled_WhenQueueIsEmpty()
        {
            // Arrange
            var queue = new FactQueue();
            var cts = new CancellationTokenSource(TimeSpan.FromMilliseconds(500));
            var wasCancelled = false;

            // Act
            try
            {
                await foreach (var _ in queue.DequeueAllAsync(cts.Token))
                {
                    Assert.Fail("Queue should not yield any items.");
                }
            }
            catch (OperationCanceledException)
            {
                wasCancelled = true;
            }

            // Assert
            Assert.True(wasCancelled, "Empty queue should block until cancellation.");
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldEnqueueAfterDequeue()
        {
            // Arrange
            var queue = new FactQueue();
            await queue.EnqueueFactAsync("Fact 1");

            // Act
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var firstFact = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();

            await queue.EnqueueFactAsync("Fact 2");
            var secondFact = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();

            // Assert
            Assert.Equal("Fact 1", firstFact);
            Assert.Equal("Fact 2", secondFact);
        }

        [Fact]
        public async Task DequeueAllAsync_ShouldYieldItemsImmediately()
        {
            // Arrange
            var queue = new FactQueue();
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();

            // Act
            var enqueueTask = Task.Run(async () =>
            {
                await Task.Delay(100);
                await queue.EnqueueFactAsync("Fact 1");
            });

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(5));
            var factReceived = false;

            await foreach (var fact in queue.DequeueAllAsync(cts.Token))
            {
                stopwatch.Stop();
                factReceived = fact == "Fact 1";
                break;
            }

            // Assert
            Assert.True(factReceived);
            Assert.True(stopwatch.ElapsedMilliseconds >= 100, "Should wait for item to be enqueued");
        }

        [Fact]
        public async Task Queue_ShouldHandleManySequentialOperations()
        {
            // Arrange
            var queue = new FactQueue();
            var operationCount = 50;

            // Act
            for (int i = 0; i < operationCount; i++)
            {
                await queue.EnqueueFactAsync($"Fact {i}");
            }

            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(2));
            var dequeuedCount = 0;

            await foreach (var _ in queue.DequeueAllAsync(cts.Token))
            {
                dequeuedCount++;
                if (dequeuedCount == operationCount) break;
            }

            // Assert
            Assert.Equal(operationCount, dequeuedCount);
        }

        [Fact]
        public async Task EnqueueFactAsync_ShouldHandleSpecialCharacters()
        {
            // Arrange
            var queue = new FactQueue();
            var specialFact = "Fact with special chars: !@#$%^&*()_+-=[]{}|;':\",./<>?";

            // Act
            await queue.EnqueueFactAsync(specialFact);

            // Assert
            var cts = new CancellationTokenSource(TimeSpan.FromSeconds(1));
            var result = await queue.DequeueAllAsync(cts.Token).FirstOrDefaultAsync();

            Assert.Equal(specialFact, result);
        }
    }
}
