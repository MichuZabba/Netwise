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

            // Act
            for (int i = 0; i < 100; i++)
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
                if (count == 100) break;
            }

            Assert.Equal(100, count);
        }
    }
}
