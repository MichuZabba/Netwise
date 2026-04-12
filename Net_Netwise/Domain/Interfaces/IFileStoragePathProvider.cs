namespace Net_Netwise.Domain.Interfaces;

public interface IFileStoragePathProvider
{
    string DirectoryPath { get; }
    string StorageFilePath { get; }
    long MaxSizeBytes { get; }
}