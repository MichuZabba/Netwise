using Moq;
using Moq.Protected;
using Net_Netwise.Api.Dto;
using Net_Netwise.Application.Handlers;
using Net_Netwise.Application.Requests;
using Net_Netwise.Domain.Interfaces;
using Xunit;

namespace Net_Netwise.Tests.Application.Handlers
{
    public class FetchCatFactRequestHandlerTests
    {
        [Fact]
        public async Task Handle_ShouldReturnSuccessWithFactWhenApiReturnsValidData()
        {
            // Arrange
            var expectedFact = "Cats have 32 muscles in each ear.";
            var response = new CatFactResponse { Fact = expectedFact, Length = expectedFact.Length };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.EnqueueFactAsync(It.IsAny<string>()))
                .Returns(ValueTask.CompletedTask);

            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.NotNull(result.Fact);
            Assert.Equal(expectedFact, result.Fact);
            Assert.Null(result.ErrorMessage);
            factQueueMock.Verify(
                x => x.EnqueueFactAsync(expectedFact),
                Times.Once,
                "Fact should be enqueued after successful retrieval");
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureWhenApiReturnsNullFact()
        {
            // Arrange
            var response = new CatFactResponse { Fact = null!, Length = 0 };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.Null(result.Fact);
            Assert.NotNull(result.ErrorMessage);
            Assert.Contains("No fact available", result.ErrorMessage);
            factQueueMock.Verify(
                x => x.EnqueueFactAsync(It.IsAny<string>()),
                Times.Never,
                "Fact should not be enqueued when response is null");
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureWhenApiReturnsEmptyString()
        {
            // Arrange
            var response = new CatFactResponse { Fact = "", Length = 0 };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.Null(result.Fact);
            Assert.NotNull(result.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureWhenApiReturnsNull()
        {
            // Arrange
            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent("null")
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.Null(result.Fact);
            Assert.NotNull(result.ErrorMessage);
            Assert.Contains("No fact available", result.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureWhenHttpClientThrowsException()
        {
            // Arrange
            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Network error"));

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.Null(result.Fact);
            Assert.NotNull(result.ErrorMessage);
            Assert.Contains("error occurred", result.ErrorMessage);
            factQueueMock.Verify(
                x => x.EnqueueFactAsync(It.IsAny<string>()),
                Times.Never,
                "Fact should not be enqueued when an error occurs");
        }

        [Fact]
        public async Task Handle_ShouldEnqueueWhitespaceFactAsValid()
        {
            // Arrange - whitespace IS valid per IsNullOrEmpty check
            var response = new CatFactResponse { Fact = "   ", Length = 3 };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert - whitespace passes IsNullOrEmpty check
            Assert.NotNull(result.Fact);
            Assert.Equal("   ", result.Fact);
            Assert.Null(result.ErrorMessage);
            factQueueMock.Verify(
                x => x.EnqueueFactAsync("   "),
                Times.Once);
        }

        [Fact]
        public async Task Handle_ShouldPassCancellationTokenToHttpClient()
        {
            // Arrange
            var expectedFact = "Test fact";
            var response = new CatFactResponse { Fact = expectedFact, Length = expectedFact.Length };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);
            var cts = new CancellationTokenSource();

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.EnqueueFactAsync(It.IsAny<string>()))
                .Returns(ValueTask.CompletedTask);

            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), cts.Token);

            // Assert
            Assert.NotNull(result.Fact);
            Assert.Equal(expectedFact, result.Fact);
            httpMessageHandlerMock.Protected().Verify(
                "SendAsync",
                Times.Once(),
                ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>());
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureWhenTaskCanceledException()
        {
            // Arrange
            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new TaskCanceledException("Request timeout"));

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.Null(result.Fact);
            Assert.NotNull(result.ErrorMessage);
            Assert.Contains("error occurred", result.ErrorMessage);
        }

        [Fact]
        public async Task Handle_ShouldEnqueueFactWithCorrectContent()
        {
            // Arrange
            var expectedFact = "Cats can rotate their ears 180 degrees.";
            var response = new CatFactResponse { Fact = expectedFact, Length = expectedFact.Length };
            var enqueuedFact = string.Empty;

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.EnqueueFactAsync(It.IsAny<string>()))
                .Callback<string>(f => enqueuedFact = f)
                .Returns(ValueTask.CompletedTask);

            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.Equal(expectedFact, enqueuedFact);
        }

        [Fact]
        public async Task Handle_ShouldReturnSuccessRecord()
        {
            // Arrange
            var expectedFact = "Test fact";
            var response = new CatFactResponse { Fact = expectedFact, Length = expectedFact.Length };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(response))
            };
            mockResponse.Content.Headers.ContentType =
                new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ReturnsAsync(mockResponse);

            var factQueueMock = new Mock<IFactQueue>();
            factQueueMock
                .Setup(x => x.EnqueueFactAsync(It.IsAny<string>()))
                .Returns(ValueTask.CompletedTask);

            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.ErrorMessage);
            Assert.NotNull(result.Fact);
        }

        [Fact]
        public async Task Handle_ShouldReturnFailureRecord()
        {
            // Arrange
            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            httpMessageHandlerMock
                .Protected()
                .Setup<Task<HttpResponseMessage>>(
                    "SendAsync",
                    ItExpr.IsAny<HttpRequestMessage>(),
                    ItExpr.IsAny<CancellationToken>())
                .ThrowsAsync(new HttpRequestException("Network error"));

            var factQueueMock = new Mock<IFactQueue>();
            var handler = new FetchCatFactRequestHandler(httpClient, factQueueMock.Object);

            // Act
            var result = await handler.Handle(new FetchCatFactRequest(), CancellationToken.None);

            // Assert
            Assert.NotNull(result);
            Assert.Null(result.Fact);
            Assert.NotNull(result.ErrorMessage);
        }
    }
}
