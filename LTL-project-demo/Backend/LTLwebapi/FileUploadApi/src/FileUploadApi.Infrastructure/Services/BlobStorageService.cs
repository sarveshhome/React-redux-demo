using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using FileUploadApi.Application.Common.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace FileUploadApi.Infrastructure.Services;

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _client;
    private readonly string _containerName;
    private readonly ILogger<BlobStorageService> _logger;

    public BlobStorageService(
        BlobServiceClient client, IConfiguration config, ILogger<BlobStorageService> logger)
    {
        _client = client;
        _containerName = config["BlobStorage:ContainerName"]
            ?? throw new InvalidOperationException("BlobStorage:ContainerName is not configured.");
        _logger = logger;
    }

    public async Task<string> UploadAsync(
        Stream stream, string fileName, string contentType, CancellationToken ct = default)
    {
        var container = _client.GetBlobContainerClient(_containerName);
        await container.CreateIfNotExistsAsync(cancellationToken: ct);

        var blobName = $"{Guid.NewGuid():N}{Path.GetExtension(fileName)}";
        var blob = container.GetBlobClient(blobName);

        await blob.UploadAsync(
            stream,
            new BlobHttpHeaders { ContentType = contentType },
            cancellationToken: ct);

        _logger.LogInformation("Blob {BlobName} uploaded to {Container}", blobName, _containerName);
        return blobName;
    }
}