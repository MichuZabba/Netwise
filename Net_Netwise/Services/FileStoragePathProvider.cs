using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Net_Netwise.Domain.Interfaces;
using Net_Netwise.Infrastructure.Configuration;

namespace Net_Netwise.Infrastructure.Services;

public class FileStoragePathProvider : IFileStoragePathProvider
{
    public string DirectoryPath { get; }
    public string StorageFilePath { get; }
    public long MaxSizeBytes { get; }

    public FileStoragePathProvider(IOptions<FileStorageSettings> options, IWebHostEnvironment env, ILogger<FileStoragePathProvider> logger)
    {
        var settings = options.Value;

        DirectoryPath = Path.GetFullPath(Path.Combine(env.ContentRootPath, settings.DirectoryPath));
        StorageFilePath = Path.Combine(DirectoryPath, settings.CurrentFileNameStorage);
        MaxSizeBytes = settings.MaxFileSizeInBytes;

        logger.LogDebug(
            "FileStoragePathProvider configured. Directory: {DirectoryPath}, Pointer file: {StorageFilePath}, Max file size: {MaxSizeBytes} bytes",
            DirectoryPath, StorageFilePath, MaxSizeBytes);
    }
}