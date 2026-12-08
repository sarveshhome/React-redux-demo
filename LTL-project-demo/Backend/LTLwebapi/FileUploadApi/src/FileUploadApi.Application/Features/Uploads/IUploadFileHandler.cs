using FileUploadApi.Application.Common;

namespace FileUploadApi.Application.Features.Uploads;

public interface IUploadFileHandler
{
    Task<Result<string>> HandleAsync(
        Stream stream, string fileName, string contentType, long sizeInBytes, CancellationToken ct);
}