using FileUploadApi.Application.Common;
using FileUploadApi.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace FileUploadApi.Application.Features.Uploads;

public class UploadFileHandler : IUploadFileHandler
{
    private const long MaxBytes = 10 * 1024 * 1024; // 10 MB
    private static readonly HashSet<string> Allowed = new(StringComparer.OrdinalIgnoreCase)
    {
        "image/png", "image/jpeg", "application/pdf"
    };

    private readonly IBlobStorageService _blob;
    private readonly ILogger<UploadFileHandler> _logger;

    public UploadFileHandler(IBlobStorageService blob, ILogger<UploadFileHandler> logger)
    {
        _blob = blob; _logger = logger;
    }

    public async Task<Result<string>> HandleAsync(
        Stream stream, string fileName, string contentType, long sizeInBytes, CancellationToken ct)
    {
        if (sizeInBytes == 0)
            return Result<string>.Failure("File is empty.");

        if (sizeInBytes > MaxBytes)
            return Result<string>.Failure($"File exceeds {MaxBytes / 1024 / 1024} MB limit.");

        if (!Allowed.Contains(contentType))
            return Result<string>.Failure($"Unsupported content type: {contentType}.");

        try
        {
            var blobName = await _blob.UploadAsync(stream, fileName, contentType, ct);
            _logger.LogInformation("Uploaded {FileName} → {BlobName}", fileName, blobName);
            return Result<string>.Success(blobName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Upload failed for {FileName}", fileName);
            return Result<string>.Failure("Upload failed due to a server error.");
        }
    }
}