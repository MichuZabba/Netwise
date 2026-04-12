using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Net_Netwise.Domain.Interfaces;
using System.IO;

namespace Net_Netwise.Infrastructure.Repositories
{
    public class CatFactRepository : ICatFactRepository
    {
        private readonly string _directoryPath;
        private readonly string _storageFilePath;
        private readonly long _maxSizeBytes;
        private readonly ILogger<CatFactRepository> _logger;

        public CatFactRepository(IConfiguration config, ILogger<CatFactRepository> logger)
        {
            _logger = logger;

            var settingPath = config["FileSettings:DirectoryPath"] ?? "App_Data/Facts";
            var storageName = config["FileSettings:CurrentFileNameStorage"] ?? "current_file.ptr";

            string projectRoot = Path.Combine(AppContext.BaseDirectory, "..", "..", "..");

            _directoryPath = Path.GetFullPath(Path.Combine(projectRoot, settingPath));
            _storageFilePath = Path.Combine(_directoryPath, storageName);
            _maxSizeBytes = long.TryParse(config["FileSettings:MaxFileSizeInBytes"], out var maxSize) ? maxSize : 5242880;

            _logger.LogInformation("Initializing CatFactRepository. Storage Directory: {DirectoryPath}", _directoryPath);

            if (!Directory.Exists(_directoryPath))
            {
                _logger.LogInformation("Storage directory does not exist. Creating: {DirectoryPath}", _directoryPath);
                Directory.CreateDirectory(_directoryPath);
            }
        }

        public async Task SaveAsync(string fact)
        {
            if (string.IsNullOrWhiteSpace(fact))
            {
                _logger.LogWarning("Discarding empty or null cat fact.");
                return;
            }

            try
            {
                string currentFileName = await GetCurrentFileNameFromStorage();
                string currentPath = Path.Combine(_directoryPath, currentFileName);

                string contentToWrite = fact + Environment.NewLine;
                long newContentSize = System.Text.Encoding.UTF8.GetByteCount(contentToWrite);
                long currentFileSize = File.Exists(currentPath) ? new FileInfo(currentPath).Length : 0;

                if (currentFileSize + newContentSize > _maxSizeBytes)
                {
                    string nextFileName = GenerateNextFileName(currentFileName);
                    _logger.LogInformation("File size limit reached for {CurrentFile}. Rotating to {NextFile}", currentFileName, nextFileName);

                    currentFileName = nextFileName;
                    currentPath = Path.Combine(_directoryPath, currentFileName);
                    await File.WriteAllTextAsync(_storageFilePath, currentFileName);
                }

                await File.AppendAllTextAsync(currentPath, contentToWrite);

                _logger.LogInformation("Successfully persisted cat fact to {FileName}. Size: {FileSize} bytes", currentFileName, new FileInfo(currentPath).Length);
            }
            catch (IOException ex)
            {
                _logger.LogError(ex, "IO Error occurred while saving cat fact to directory: {DirectoryPath}", _directoryPath);
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred in CatFactRepository.SaveAsync");
                throw;
            }
        }

        private async Task<string> GetCurrentFileNameFromStorage()
        {
            if (File.Exists(_storageFilePath))
            {
                string name = await File.ReadAllTextAsync(_storageFilePath);
                if (!string.IsNullOrWhiteSpace(name)) return name.Trim();
            }

            const string initialFile = "facts_1.txt";
            _logger.LogDebug("No storage pointer found. Defaulting to {InitialFile}", initialFile);
            await File.WriteAllTextAsync(_storageFilePath, initialFile);
            return initialFile;
        }

        private string GenerateNextFileName(string currentName)
        {
            try
            {
                string numberPart = currentName.Replace("facts_", "").Replace(".txt", "");
                if (int.TryParse(numberPart, out int number))
                {
                    return $"facts_{number + 1}.txt";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to parse file sequence from {CurrentName}", currentName);
            }
            return $"facts_{DateTime.UtcNow:yyyyMMddHHmmss}.txt";
        }
    }
}