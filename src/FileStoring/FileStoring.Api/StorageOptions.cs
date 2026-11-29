namespace FileStoring.Api;

public sealed class StorageOptions
{
    public const string SectionName = "Storage";

    public string Root { get; init; } = string.Empty;
    public long MaxFileSizeBytes { get; init; }
}
