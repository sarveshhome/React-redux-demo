using FileUploadApi.Application.Features.Uploads;
using Microsoft.Extensions.DependencyInjection;

namespace FileUploadApi.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IUploadFileHandler, UploadFileHandler>();
        return services;
    }
}