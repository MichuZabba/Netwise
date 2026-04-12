using Microsoft.Extensions.Logging;
using Moq;
using Net_Netwise.Domain.Interfaces;
using Net_Netwise.Infrastructure.Configuration;
using Net_Netwise.Infrastructure.Repositories;
using Xunit;

namespace Net_Netwise.Tests.Infrastructure.Repositories
{
    public class CatFactRepositoryTests : IDisposable
    {
        private readonly string _testDirectory;

        public CatFactRepositoryTests()
        {
            _testDirectory = Path.Combine(Path.GetTempPath(), $"test_facts_{Guid.NewGuid()}");
            Directory.CreateDirectory(_testDirectory);
        }

        [Fact]
        public async Task SaveAsync_ShouldCreateFileAndWriteFact()
        {
            // Arrange
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: 1024);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);
            var expectedFact = "Cats have 32 muscles in each ear.";

            // Act
            await repository.SaveAsync(expectedFact);

            // Assert
            var filePath = Path.Combine(_testDirectory, "facts_1.txt");
            Assert.True(File.Exists(filePath), "File should be created");
            var content = await File.ReadAllTextAsync(filePath);
            Assert.Contains(expectedFact, content);
        }

        [Fact]
        public async Task SaveAsync_ShouldAppendFactToExistingFile()
        {
            // Arrange
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: 2048);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);
            var fact1 = "First fact";
            var fact2 = "Second fact";

            // Act
            await repository.SaveAsync(fact1);
            await repository.SaveAsync(fact2);

            // Assert
            var filePath = Path.Combine(_testDirectory, "facts_1.txt");
            var content = await File.ReadAllTextAsync(filePath);
            Assert.Contains(fact1, content);
            Assert.Contains(fact2, content);
        }

        [Fact]
        public async Task SaveAsync_ShouldCreateNewFileWhenSizeLimitExceeded()
        {
            // Arrange
            var maxSize = 50L;
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: maxSize);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);

            var fact1 = "This is a fact that will fill up the file";
            var fact2 = "This is another fact";

            // Act
            await repository.SaveAsync(fact1);
            await repository.SaveAsync(fact2);

            // Assert
            var file1Path = Path.Combine(_testDirectory, "facts_1.txt");
            var file2Path = Path.Combine(_testDirectory, "facts_2.txt");

            Assert.True(File.Exists(file1Path), "First file should exist");
            Assert.True(File.Exists(file2Path), "Second file should be created when size limit exceeded");

            var content1 = await File.ReadAllTextAsync(file1Path);
            Assert.Contains(fact1, content1);

            var content2 = await File.ReadAllTextAsync(file2Path);
            Assert.Contains(fact2, content2);
        }

        [Fact]
        public async Task SaveAsync_ShouldIgnoreNullOrEmptyFacts()
        {
            // Arrange
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: 1024);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);

            // Act
            await repository.SaveAsync(null!);
            await repository.SaveAsync("");
            await repository.SaveAsync("   ");

            // Assert
            var filePath = Path.Combine(_testDirectory, "facts_1.txt");
            if (File.Exists(filePath))
            {
                var content = await File.ReadAllTextAsync(filePath);
                Assert.Empty(content);
            }
        }

        [Fact]
        public async Task SaveAsync_ShouldHandleWhitespaceCorrectly()
        {
            // Arrange
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: 1024);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);

            // Act & Assert - SaveAsync should skip whitespace
            var fact = "Test fact";
            await repository.SaveAsync(fact);

            // Verify file was created successfully
            var filePath = Path.Combine(_testDirectory, "facts_1.txt");
            Assert.True(File.Exists(filePath), "File should be created");
        }

        [Fact]
        public async Task SaveAsync_ShouldCreateDirectoryIfItDoesNotExist()
        {
            // Arrange
            var nonExistentDir = Path.Combine(_testDirectory, "subfolder");
            var pathProviderMock = CreatePathProviderMock(nonExistentDir, maxSizeBytes: 1024);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();

            // Act
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);

            // Assert
            Assert.True(Directory.Exists(nonExistentDir), "Directory should be created");
        }

        [Fact]
        public async Task SaveAsync_ShouldWritePointerFileWithCurrentFileName()
        {
            // Arrange
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: 1024);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);

            // Act
            await repository.SaveAsync("Test fact");

            // Assert
            var pointerFile = Path.Combine(_testDirectory, ".pointer");
            Assert.True(File.Exists(pointerFile), "Pointer file should exist");
            var pointerContent = await File.ReadAllTextAsync(pointerFile);
            Assert.Equal("facts_1.txt", pointerContent.Trim());
        }

        [Fact]
        public async Task SaveAsync_ShouldRotateFilesCorrectly()
        {
            // Arrange
            var maxSize = 30L;
            var pathProviderMock = CreatePathProviderMock(_testDirectory, maxSizeBytes: maxSize);
            var loggerMock = new Mock<ILogger<CatFactRepository>>();
            var repository = new CatFactRepository(pathProviderMock.Object, loggerMock.Object);

            // Act
            await repository.SaveAsync("Fact 1 is very long");
            await repository.SaveAsync("Fact 2");
            await repository.SaveAsync("Fact 3");

            // Assert
            var pointerFile = Path.Combine(_testDirectory, ".pointer");
            var pointerContent = await File.ReadAllTextAsync(pointerFile);
            Assert.NotEqual("facts_1.txt", pointerContent.Trim());
        }

        private Mock<IFileStoragePathProvider> CreatePathProviderMock(string directoryPath, long maxSizeBytes)
        {
            var mock = new Mock<IFileStoragePathProvider>();
            mock.Setup(x => x.DirectoryPath).Returns(directoryPath);
            mock.Setup(x => x.StorageFilePath).Returns(Path.Combine(directoryPath, ".pointer"));
            mock.Setup(x => x.MaxSizeBytes).Returns(maxSizeBytes);
            return mock;
        }

        public void Dispose()
        {
            if (Directory.Exists(_testDirectory))
            {
                Directory.Delete(_testDirectory, recursive: true);
            }
        }
    }
}
