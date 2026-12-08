using Asp.Versioning;
using FileUploadApi.Application.Features.Uploads;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace FileUploadApi.Web.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
[EnableRateLimiting("upload")]
public class UploadsController : ControllerBase
{
    private readonly IUploadFileHandler _handler;

    public UploadsController(IUploadFileHandler handler) => _handler = handler;

    [HttpPost]
    [RequestSizeLimit(10 * 1024 * 1024)]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Upload(IFormFile file, CancellationToken ct)
    {
        if (file is null || file.Length == 0)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "No file uploaded",
                Detail = "A non-empty file is required.",
                Status = StatusCodes.Status400BadRequest,
                Instance = HttpContext.Request.Path
            });
        }

        await using var stream = file.OpenReadStream();
        var result = await _handler.HandleAsync(
            stream, file.FileName, file.ContentType, file.Length, ct);

        if (!result.IsSuccess)
        {
            return BadRequest(new ProblemDetails
            {
                Title = "Upload failed",
                Detail = result.Error,
                Status = StatusCodes.Status400BadRequest,
                Instance = HttpContext.Request.Path
            });
        }

        return CreatedAtAction(
            nameof(Upload),
            new { blobName = result.Value },
            new { blobName = result.Value, message = "File uploaded successfully." });
    }
}