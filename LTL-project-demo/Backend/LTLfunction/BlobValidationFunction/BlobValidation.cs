using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using SendGrid;
using SendGrid.Helpers.Mail;
using System.IO;

namespace BlobValidationFunction;

public class BlobValidation
{
    private readonly ILogger<BlobValidation> _logger;
    private readonly ISendGridClient _sendGridClient;

    // Dependencies are injected via the constructor
    public BlobValidation(ILogger<BlobValidation> logger, ISendGridClient sendGridClient)
    {
        _logger = logger;
        _sendGridClient = sendGridClient;
    }

    [Function(nameof(BlobValidation))]
    public async Task Run(
        [BlobTrigger("uploads/{name}", Connection = "AzureWebJobsStorage")] Stream blobStream,
        string name)
    {
        _logger.LogInformation("Blob trigger fired for: {BlobName}, Size: {Size} bytes", name, blobStream.Length);

        // 1. Validation Logic
        bool isValid = ValidateBlob(name, blobStream.Length);
        if (!isValid)
        {
            _logger.LogWarning("Validation failed for {BlobName}", name);
            await SendEmailAsync(
                "customer@example.com",
                "Upload Validation Failed",
                $"The file '{name}' did not pass validation.");
            return;
        }

        // 2. Success Notification
        _logger.LogInformation("Validation passed for {BlobName}", name);
        await SendEmailAsync(
            "customer@example.com",
            "Upload Validated Successfully",
            $"The file '{name}' has been successfully validated and processed.");
    }

    private bool ValidateBlob(string fileName, long sizeInBytes)
    {
        // Example validation: Allow only .pdf and .jpg files under 10 MB
        var allowedExtensions = new[] { ".pdf", ".jpg", ".jpeg" };
        var extension = Path.GetExtension(fileName).ToLowerInvariant();
        const long maxSize = 10 * 1024 * 1024; // 10 MB

        return allowedExtensions.Contains(extension) && sizeInBytes <= maxSize;
    }

    private async Task SendEmailAsync(string toEmail, string subject, string plainTextContent)
    {
        // The API key is read from an environment variable named "SendGridApiKey"
        var apiKey = Environment.GetEnvironmentVariable("SendGridApiKey");
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogError("SendGrid API key is not configured.");
            return;
        }

        var from = new EmailAddress("noreply@yourdomain.com", "Your App");
        var to = new EmailAddress(toEmail);
        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, null);

        var response = await _sendGridClient.SendEmailAsync(msg);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Failed to send email. Status: {Status}", response.StatusCode);
        }
    }
}