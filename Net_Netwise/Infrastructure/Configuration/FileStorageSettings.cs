using System.ComponentModel.DataAnnotations;

namespace Net_Netwise.Infrastructure.Configuration;

public class FileStorageSettings
{
    public const string SectionName = "FileSettings";

    [Required]
    public string DirectoryPath { get; set; } = null!;

    [Required]
    public string CurrentFileNameStorage { get; set; } = null!;

    [Range(1, long.MaxValue)]
    public long MaxFileSizeInBytes { get; set; }
}

