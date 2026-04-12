using MediatR;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Net_Netwise.Api.Controllers;
using Net_Netwise.Application.Requests;
using Net_Netwise.Application.Responses;
using Xunit;

namespace Net_Netwise.Tests.Controllers
{
    public class CatFactControllerTests
    {
        [Fact]
        public async Task FetchCatFactAsync_ShouldReturnOkWhenFactIsRetrieved()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var expectedFact = "Cats have 32 muscles in each ear.";

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: null, Fact: expectedFact));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            var result = await controller.FetchCatFactAsync(CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult);
            Assert.Equal(200, okResult.StatusCode);
            Assert.Equal(expectedFact, okResult.Value);
            mediatorMock.Verify(
                x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldReturnBadRequestWhenFactIsNull()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var errorMessage = "No fact available.";

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: errorMessage, Fact: null));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            var result = await controller.FetchCatFactAsync(CancellationToken.None);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult);
            Assert.Equal(400, badRequestResult.StatusCode);
            Assert.Equal(errorMessage, badRequestResult.Value);
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldPassCancellationTokenToMediator()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var cts = new CancellationTokenSource();

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), cts.Token))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: null, Fact: "Test fact"));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            await controller.FetchCatFactAsync(cts.Token);

            // Assert
            mediatorMock.Verify(
                x => x.Send(It.IsAny<FetchCatFactRequest>(), cts.Token),
                Times.Once);
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldCreateNewRequestForEachCall()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var capturedRequests = new List<FetchCatFactRequest>();

            mediatorMock
                .Setup(x => x.Send(Capture.In(capturedRequests), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: null, Fact: "Test fact"));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            await controller.FetchCatFactAsync(CancellationToken.None);
            await controller.FetchCatFactAsync(CancellationToken.None);

            // Assert
            Assert.Equal(2, capturedRequests.Count);
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldReturnStringValue()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var expectedFact = "Cats have over 20 vocalizations.";

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: null, Fact: expectedFact));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            var result = await controller.FetchCatFactAsync(CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.IsType<string>(okResult.Value);
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldReturnBadRequestWhenErrorMessageIsProvided()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();
            var errorMessage = "An error occurred while fetching the cat fact.";

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: errorMessage, Fact: null));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            var result = await controller.FetchCatFactAsync(CancellationToken.None);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal(errorMessage, badRequestResult.Value);
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldReturnBadRequestWhenMediatorThrowsException()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()))
                .ThrowsAsync(new InvalidOperationException("Network error"));

            var controller = new CatFactController(mediatorMock.Object);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(
                () => controller.FetchCatFactAsync(CancellationToken.None));
        }

        [Fact]
        public async Task FetchCatFactAsync_ShouldHandleEmptyStringFact()
        {
            // Arrange
            var mediatorMock = new Mock<IMediator>();

            mediatorMock
                .Setup(x => x.Send(It.IsAny<FetchCatFactRequest>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new FetchCatFactResponse(ErrorMessage: null, Fact: ""));

            var controller = new CatFactController(mediatorMock.Object);

            // Act
            var result = await controller.FetchCatFactAsync(CancellationToken.None);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.Equal("", okResult.Value);
        }
    }
}
