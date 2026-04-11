using Microsoft.AspNetCore.Mvc;
using Moq;
using Moq.Protected;
using Net_Netwise.Controllers;
using Net_Netwise.Domain.Dto;
using Net_Netwise.Domain.Interfaces;
using Xunit;

namespace Net_Netwise.Tests.Controllers
{
    public class CatFactControllerTests
    {
        [Fact]
        public async Task FetchCatFact_ShouldReturnOkWithDataWhenFactNotNull()
        {
            // Arrange
            var catFactServiceMock = new Mock<ICatFactService>();
            var httpClientMock = new Mock<HttpClient>();
            var factQueueMock = new Mock<IFactQueue>();

            var expectedResponse = new CatFactResponse 
            { 
                Fact = "Cats have 32 muscles in each ear.",
                Length = 30
            };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(expectedResponse))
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

            var controller = new CatFactController(
                catFactServiceMock.Object,
                httpClient,
                factQueueMock.Object);

            // Act
            var result = await controller.FetchCatFact();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
            factQueueMock.Verify(
                x => x.EnqueueFactAsync(expectedResponse.Fact),
                Times.Once,
                "Fact should be enqueued");
        }

        [Fact]
        public async Task FetchCatFact_ShouldReturnBadRequestWhenFactIsNull()
        {
            // Arrange
            var catFactServiceMock = new Mock<ICatFactService>();
            var factQueueMock = new Mock<IFactQueue>();

            var responseWithNullFact = new CatFactResponse 
            { 
                Fact = null,
                Length = 0
            };

            var httpMessageHandlerMock = new Mock<HttpMessageHandler>();
            var httpClient = new HttpClient(httpMessageHandlerMock.Object);

            var mockResponse = new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StringContent(System.Text.Json.JsonSerializer.Serialize(responseWithNullFact))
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

            var controller = new CatFactController(
                catFactServiceMock.Object,
                httpClient,
                factQueueMock.Object);

            // Act
            var result = await controller.FetchCatFact();

            // Assert
            Assert.IsType<BadRequestObjectResult>(result);
            factQueueMock.Verify(
                x => x.EnqueueFactAsync(It.IsAny<string>()),
                Times.Never,
                "Fact should not be enqueued when it's null");
        }

        [Fact]
        public async Task FetchCatFact_ShouldCallEnqueueFactAsyncWithCorrectValue()
        {
            // Arrange
            var catFactServiceMock = new Mock<ICatFactService>();
            var factQueueMock = new Mock<IFactQueue>();
            var expectedFact = "Cats spend 70% of their lives sleeping.";

            var response = new CatFactResponse 
            { 
                Fact = expectedFact,
                Length = expectedFact.Length
            };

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

            var controller = new CatFactController(
                catFactServiceMock.Object,
                httpClient,
                factQueueMock.Object);

            // Act
            await controller.FetchCatFact();

            // Assert
            factQueueMock.Verify(
                x => x.EnqueueFactAsync(expectedFact),
                Times.Once);
        }
    }
}
