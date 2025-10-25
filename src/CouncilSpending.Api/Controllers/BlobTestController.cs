using Microsoft.AspNetCore.Mvc;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BlobTestController : ControllerBase
{
    private readonly IBlobStorageService _blobStorage;
    private readonly ILogger<BlobTestController> _logger;

    public BlobTestController(
        IBlobStorageService blobStorage,
        ILogger<BlobTestController> logger)
    {
        _blobStorage = blobStorage;
        _logger = logger;
    }

    [HttpPost("upload-test")]
    public async Task<IActionResult> TestUpload()
    {
        try
        {
            // Create a test file
            var testFilePath = Path.Combine(Path.GetTempPath(), "test-upload.txt");
            await System.IO.File.WriteAllTextAsync(testFilePath, "Hello from blob storage test!");

            _logger.LogInformation("Created test file: {FilePath}", testFilePath);

            // Upload to blob
            var blobPath = "test/test-upload.txt";
            var blobUrl = await _blobStorage.UploadFileAsync(testFilePath, blobPath);

            // Clean up local file
            System.IO.File.Delete(testFilePath);

            return Ok(new
            {
                success = true,
                message = "File uploaded successfully",
                blobUrl = blobUrl,
                blobPath = blobPath
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test upload failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }

    [HttpPost("download-test")]
    public async Task<IActionResult> TestDownload([FromQuery] string blobPath = "test/test-upload.txt")
    {
        try
        {
            // Download from blob
            var downloadPath = Path.Combine(Path.GetTempPath(), "test-download.txt");
            await _blobStorage.DownloadFileAsync(blobPath, downloadPath);

            // Read content
            var content = await System.IO.File.ReadAllTextAsync(downloadPath);

            // Clean up
            System.IO.File.Delete(downloadPath);

            return Ok(new
            {
                success = true,
                message = "File downloaded successfully",
                content = content
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Test download failed");
            return BadRequest(new
            {
                success = false,
                message = ex.Message
            });
        }
    }
}