using Azure.Identity;
using Azure.Storage.Blobs;
using FileUploadApi.Application.Common.Interfaces;
using FileUploadApi.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FileUploadApi.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<IBlobStorageService, BlobStorageService>();

        services.AddSingleton(sp =>
        {
            var accountName = configuration["BlobStorage:AccountName"]
                ?? throw new InvalidOperationException("BlobStorage:AccountName is not configured.");
            var uri = new Uri($"https://{accountName}.blob.core.windows.net");
            return new BlobServiceClient(uri, new DefaultAzureCredential());
        });

        return services;
    }
}