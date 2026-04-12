using Microsoft.Extensions.Logging;
using Net_Netwise.Domain.Interfaces;
using System.Text;

namespace Net_Netwise.Infrastructure.Repositories;

public class CatFactRepository : ICatFactRepository
{
    private readonly string _directoryPath;
    private readonly string _storageFilePath;
    private readonly long _maxSizeBytes;
    private readonly ILogger<CatFactRepository> _logger;

    public CatFactRepository(IFileStoragePathProvider pathProvider, ILogger<CatFactRepository> logger)
    {
        _logger = logger;
        _directoryPath = pathProvider.DirectoryPath;
        _storageFilePath = pathProvider.StorageFilePath;
        _maxSizeBytes = pathProvider.MaxSizeBytes;

        if (!Directory.Exists(_directoryPath))
        {
            _logger.LogInformation("Storage directory not found, creating it. Path: {DirectoryPath}", _directoryPath);
            Directory.CreateDirectory(_directoryPath);
        }
    }

    public async Task SaveAsync(string fact)
    {
        if (string.IsNullOrWhiteSpace(fact))
        {
            _logger.LogWarning("Received an empty or whitespace fact. Skipping.");
            return;
        }

        try
        {
            string currentFileName = await GetCurrentFileNameAsync();
            string currentPath = Path.Combine(_directoryPath, currentFileName);

            string contentToWrite = fact + Environment.NewLine;
            long contentSize = Encoding.UTF8.GetByteCount(contentToWrite);
            long currentFileSize = File.Exists(currentPath) ? new FileInfo(currentPath).Length : 0;

            if (currentFileSize + contentSize > _maxSizeBytes)
            {
                string nextFileName = GenerateNextFileName(currentFileName);

                _logger.LogInformation(
                    "File size limit reached. Rotating from {CurrentFile} ({CurrentSize} bytes) to {NextFile}",
                    currentFileName, currentFileSize, nextFileName);

                currentFileName = nextFileName;
                currentPath = Path.Combine(_directoryPath, currentFileName);
                await File.WriteAllTextAsync(_storageFilePath, currentFileName);
            }

            await File.AppendAllTextAsync(currentPath, contentToWrite);

            _logger.LogInformation(
                "Fact saved to {FileName}. File size after write: {FileSize} bytes",
                currentFileName, new FileInfo(currentPath).Length);
        }
        catch (IOException ex)
        {
            _logger.LogError(ex, "IO error while saving fact. Directory: {DirectoryPath}", _directoryPath);
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error in {Method}", nameof(SaveAsync));
            throw;
        }
    }

    private async Task<string> GetCurrentFileNameAsync()
    {
        if (File.Exists(_storageFilePath))
        {
            string stored = await File.ReadAllTextAsync(_storageFilePath);
            if (!string.IsNullOrWhiteSpace(stored))
            {
                _logger.LogDebug("Current file resolved from pointer: {FileName}", stored.Trim());
                return stored.Trim();
            }
        }

        const string initialFile = "facts_1.txt";
        _logger.LogInformation("Pointer file not found or empty. Initializing with {FileName}", initialFile);
        await File.WriteAllTextAsync(_storageFilePath, initialFile);
        return initialFile;
    }

    private string GenerateNextFileName(string currentName)
    {
        string numberPart = currentName.Replace("facts_", "").Replace(".txt", "");

        if (int.TryParse(numberPart, out int number))
        {
            string nextName = $"facts_{number + 1}.txt";
            _logger.LogDebug("Next file name generated: {NextFileName}", nextName);
            return nextName;
        }

        string fallbackName = $"facts_{DateTime.UtcNow:yyyyMMddHHmmss}.txt";
        _logger.LogWarning(
            "Could not parse sequence number from {CurrentName}. Falling back to timestamp-based name: {FallbackName}",
            currentName, fallbackName);
        return fallbackName;
    }
}