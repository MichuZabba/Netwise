using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Net_Netwise.Infrastructure.Configuration;
using Net_Netwise.Infrastructure.Services;
using Xunit;

namespace Net_Netwise.Tests.Infrastructure.Configuration
{
    public class FileStoragePathProviderTests
    {
        [Fact]
        public void Constructor_ShouldSetDirectoryPath()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.NotEmpty(provider.DirectoryPath);
            Assert.EndsWith("TestDir", provider.DirectoryPath);
        }

        [Fact]
        public void Constructor_ShouldSetStorageFilePath()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.NotEmpty(provider.StorageFilePath);
            Assert.EndsWith(".pointer", provider.StorageFilePath);
        }

        [Fact]
        public void Constructor_ShouldSetMaxSizeBytes()
        {
            // Arrange
            var expectedMaxSize = 2048L;
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = expectedMaxSize
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.Equal(expectedMaxSize, provider.MaxSizeBytes);
        }

        [Fact]
        public void Constructor_ShouldLogConfiguration()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            loggerMock.Verify(
                x => x.Log(
                    LogLevel.Debug,
                    It.IsAny<EventId>(),
                    It.IsAny<It.IsAnyType>(),
                    It.IsAny<Exception?>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public void Constructor_ShouldHandleLongPaths()
        {
            // Arrange
            var longPath = "VeryLongDirectory/With/Multiple/Levels/Of/Nesting";
            var settings = new FileStorageSettings
            {
                DirectoryPath = longPath,
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.NotEmpty(provider.DirectoryPath);
            Assert.Contains("Nesting", provider.DirectoryPath);
        }

        [Fact]
        public void Constructor_ShouldHandleDifferentFileNames()
        {
            // Arrange
            var customFileName = "custom_pointer.dat";
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = customFileName,
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.EndsWith(customFileName, provider.StorageFilePath);
        }

        [Fact]
        public void Constructor_ShouldHandleLargeMaxSize()
        {
            // Arrange
            var largeSize = long.MaxValue;
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = largeSize
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.Equal(largeSize, provider.MaxSizeBytes);
        }

        [Fact]
        public void Constructor_ShouldHandleSmallMaxSize()
        {
            // Arrange
            var smallSize = 1L;
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = smallSize
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.Equal(smallSize, provider.MaxSizeBytes);
        }

        [Fact]
        public void DirectoryPath_ShouldBeAbsolutePath()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.True(Path.IsPathRooted(provider.DirectoryPath), "DirectoryPath should be absolute");
        }

        [Fact]
        public void StorageFilePath_ShouldCombineDirectoryAndFileName()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = "pointer.txt",
                MaxFileSizeInBytes = 1024 * 1024
            };

            var optionsMock = Options.Create(settings);
            var envMock = new Mock<IWebHostEnvironment>();
            envMock.Setup(e => e.ContentRootPath).Returns(AppContext.BaseDirectory);
            var loggerMock = new Mock<ILogger<FileStoragePathProvider>>();

            // Act
            var provider = new FileStoragePathProvider(optionsMock, envMock.Object, loggerMock.Object);

            // Assert
            Assert.Contains(provider.DirectoryPath, provider.StorageFilePath);
            Assert.Contains("pointer.txt", provider.StorageFilePath);
        }
    }
}
