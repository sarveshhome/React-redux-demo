namespace FileUploadApi.Domain.Entities;

public class FileUpload
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string OriginalFileName { get; init; } = string.Empty;
    public string BlobName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public long SizeInBytes { get; init; }
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}