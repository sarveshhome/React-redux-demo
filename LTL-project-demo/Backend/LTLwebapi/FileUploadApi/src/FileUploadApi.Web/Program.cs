using Asp.Versioning;
using Azure.Identity;
using FileUploadApi.Application;
using FileUploadApi.Infrastructure;
using Microsoft.AspNetCore.RateLimiting;
using Serilog;
using System.Threading.RateLimiting;

// --- Serilog bootstrap ---
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);
    builder.Host.UseSerilog();

    // --- Key Vault (production only) ---
    if (!builder.Environment.IsDevelopment())
    {
        var kvUri = builder.Configuration["AzureURIs:KeyVault"];
        if (!string.IsNullOrWhiteSpace(kvUri))
        {
            builder.Configuration.AddAzureKeyVault(
                new Uri(kvUri), new DefaultAzureCredential());
        }
    }
    else
    {
        builder.Configuration.AddUserSecrets<Program>();
    }

    // --- API versioning ---
    builder.Services
        .AddApiVersioning(o =>
        {
            o.DefaultApiVersion = new ApiVersion(1, 0);
            o.AssumeDefaultVersionWhenUnspecified = true;
            o.ReportApiVersions = true;
            o.ApiVersionReader = new UrlSegmentApiVersionReader();
        })
        .AddMvc()
        .AddApiExplorer(o =>
        {
            o.GroupNameFormat = "'v'VVV";
            o.SubstituteApiVersionInUrl = true;
        });

    // --- Rate limiting ---
    builder.Services.AddRateLimiter(o =>
    {
        o.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        o.AddFixedWindowLimiter("upload", cfg =>
        {
            cfg.PermitLimit = 100;
            cfg.Window = TimeSpan.FromMinutes(1);
            cfg.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
            cfg.QueueLimit = 10;
        });
    });

    // --- Layers ---
    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);

    // --- Controllers + ProblemDetails ---
    builder.Services.AddControllers();
    builder.Services.AddProblemDetails();

    var app = builder.Build();

    // --- Middleware pipeline (order matters) ---
    app.UseExceptionHandler();      // 500 ProblemDetails
    app.UseStatusCodePages();       // fills empty response bodies
    app.UseSerilogRequestLogging(); // structured HTTP logs
    app.UseHttpsRedirection();
    app.UseRateLimiter();
    app.UseAuthentication();
    app.UseAuthorization();
    app.MapControllers();

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}