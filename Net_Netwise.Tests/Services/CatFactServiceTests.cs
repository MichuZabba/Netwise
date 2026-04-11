using Moq;
using Net_Netwise.Domain.Dto;
using Net_Netwise.Domain.Interfaces;
using Net_Netwise.Services;
using Xunit;

namespace Net_Netwise.Tests.Services
{
    public class CatFactServiceTests
    {
        [Fact]
        public async Task ProccesAndSaveAsync_ShouldCallRepositorySaveAsync()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            var service = new CatFactService(repositoryMock.Object);
            var data = new CatFactResponse { Fact = "Cats are great!" };

            // Act
            await service.ProccesAndSaveAsync(data);

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(data.Fact),
                Times.Once,
                "Repository.SaveAsync should be called exactly once");
        }

        [Fact]
        public async Task ProccesAndSaveAsync_ShouldPassCorrectFactToRepository()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            var service = new CatFactService(repositoryMock.Object);
            var expectedFact = "A cat's hearing is better than a dog's.";
            var data = new CatFactResponse { Fact = expectedFact };

            // Act
            await service.ProccesAndSaveAsync(data);

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(expectedFact),
                Times.Once);
        }

        [Fact]
        public async Task ProccesAndSaveAsync_ShouldThrowWhenRepositoryThrows()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            repositoryMock
                .Setup(x => x.SaveAsync(It.IsAny<string>()))
                .ThrowsAsync(new InvalidOperationException("Database error"));

            var service = new CatFactService(repositoryMock.Object);
            var data = new CatFactResponse { Fact = "Some fact" };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.ProccesAndSaveAsync(data));
        }

        [Fact]
        public async Task ProccesAndSaveAsync_ShouldHandleNullFact()
        {
            // Arrange
            var repositoryMock = new Mock<ICatFactRepository>();
            var service = new CatFactService(repositoryMock.Object);
            var data = new CatFactResponse { Fact = null };

            // Act
            await service.ProccesAndSaveAsync(data);

            // Assert
            repositoryMock.Verify(
                x => x.SaveAsync(null),
                Times.Once);
        }
    }
}
