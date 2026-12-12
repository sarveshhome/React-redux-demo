using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SendGrid;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services.AddSingleton<ISendGridClient>(_ =>
{
    var apiKey = Environment.GetEnvironmentVariable("SendGridApiKey");
    return new SendGridClient(apiKey);
});

var app = builder.Build();

app.Run();
