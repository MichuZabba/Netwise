using System.ComponentModel.DataAnnotations;
using Net_Netwise.Infrastructure.Configuration;
using Xunit;

namespace Net_Netwise.Tests.Infrastructure.Configuration
{
    public class FileStorageSettingsTests
    {
        [Fact]
        public void SectionName_ShouldBeFileSettings()
        {
            // Assert
            Assert.Equal("FileSettings", FileStorageSettings.SectionName);
        }

        [Fact]
        public void Constructor_ShouldCreateInstance()
        {
            // Act
            var settings = new FileStorageSettings();

            // Assert
            Assert.NotNull(settings);
        }

        [Fact]
        public void DirectoryPath_ShouldBeRequired()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = null!,
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(settings.DirectoryPath)));
        }

        [Fact]
        public void CurrentFileNameStorage_ShouldBeRequired()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = null!,
                MaxFileSizeInBytes = 1024
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(settings.CurrentFileNameStorage)));
        }

        [Fact]
        public void MaxFileSizeInBytes_ShouldBeGreaterThanZero()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 0
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.Contains(results, r => r.MemberNames.Contains(nameof(settings.MaxFileSizeInBytes)));
        }

        [Fact]
        public void MaxFileSizeInBytes_ShouldAcceptOne()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void MaxFileSizeInBytes_ShouldAcceptLargeValue()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = long.MaxValue
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.True(isValid);
        }

        [Fact]
        public void ValidSettings_ShouldPassValidation()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "App_Data/Facts",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 1024 * 1024 * 100
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.True(isValid);
            Assert.Empty(results);
        }

        [Fact]
        public void DirectoryPath_ShouldAllowVariousValues()
        {
            // Arrange & Act & Assert
            var testPaths = new[]
            {
                "App_Data",
                "data/facts",
                "C:\\Users\\data\\facts",
                "/var/data/facts",
                "facts"
            };

            foreach (var path in testPaths)
            {
                var settings = new FileStorageSettings
                {
                    DirectoryPath = path,
                    CurrentFileNameStorage = ".pointer",
                    MaxFileSizeInBytes = 1024
                };

                var context = new ValidationContext(settings);
                var results = new List<ValidationResult>();

                var isValid = Validator.TryValidateObject(settings, context, results, true);

                Assert.True(isValid, $"Path '{path}' should be valid");
            }
        }

        [Fact]
        public void CurrentFileNameStorage_ShouldAllowVariousFileNames()
        {
            // Arrange & Act & Assert
            var testFileNames = new[]
            {
                ".pointer",
                "pointer.txt",
                "CurrentFile",
                ".current_file_storage",
                "storage_pointer.dat"
            };

            foreach (var fileName in testFileNames)
            {
                var settings = new FileStorageSettings
                {
                    DirectoryPath = "TestDir",
                    CurrentFileNameStorage = fileName,
                    MaxFileSizeInBytes = 1024
                };

                var context = new ValidationContext(settings);
                var results = new List<ValidationResult>();

                var isValid = Validator.TryValidateObject(settings, context, results, true);

                Assert.True(isValid, $"File name '{fileName}' should be valid");
            }
        }

        [Fact]
        public void MultipleValidationErrors_ShouldBeReported()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = null!,
                CurrentFileNameStorage = null!,
                MaxFileSizeInBytes = 0
            };

            var context = new ValidationContext(settings);
            var results = new List<ValidationResult>();

            // Act
            var isValid = Validator.TryValidateObject(settings, context, results, true);

            // Assert
            Assert.False(isValid);
            Assert.NotEmpty(results);
            Assert.True(results.Count >= 2, "Should have multiple validation errors");
        }

        [Fact]
        public void Properties_ShouldBeSettable()
        {
            // Arrange
            var settings = new FileStorageSettings();

            // Act
            settings.DirectoryPath = "TestDir";
            settings.CurrentFileNameStorage = ".pointer";
            settings.MaxFileSizeInBytes = 1024;

            // Assert
            Assert.Equal("TestDir", settings.DirectoryPath);
            Assert.Equal(".pointer", settings.CurrentFileNameStorage);
            Assert.Equal(1024, settings.MaxFileSizeInBytes);
        }

        [Fact]
        public void Properties_ShouldBeGettable()
        {
            // Arrange
            var settings = new FileStorageSettings
            {
                DirectoryPath = "TestDir",
                CurrentFileNameStorage = ".pointer",
                MaxFileSizeInBytes = 2048
            };

            // Act & Assert
            Assert.Equal("TestDir", settings.DirectoryPath);
            Assert.Equal(".pointer", settings.CurrentFileNameStorage);
            Assert.Equal(2048, settings.MaxFileSizeInBytes);
        }
    }
}
