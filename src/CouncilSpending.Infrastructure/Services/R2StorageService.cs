using Amazon.Runtime;
using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services;

/// <summary>
/// Cloudflare R2 implementation of blob storage via the S3-compatible API.
/// Replaces the former Azure Blob Storage implementation; upload returns a
/// path-style URL (endpoint/bucket/key) so ExtractBlobPath keeps working.
/// </summary>
public class R2StorageService : IBlobStorageService
{
    private readonly IAmazonS3 _s3;
    private readonly string _bucketName;
    private readonly string _endpoint;
    private readonly ILogger<R2StorageService> _logger;

    public R2StorageService(
        IConfiguration configuration,
        ILogger<R2StorageService> logger)
    {
        _logger = logger;

        var accountId = configuration.GetValue<string>("R2:AccountId");
        var accessKeyId = configuration.GetValue<string>("R2:AccessKeyId");
        var secretAccessKey = configuration.GetValue<string>("R2:SecretAccessKey");
        _bucketName = configuration.GetValue<string>("R2:BucketName") ?? "council-spending";

        if (string.IsNullOrEmpty(accountId) ||
            string.IsNullOrEmpty(accessKeyId) ||
            string.IsNullOrEmpty(secretAccessKey))
        {
            throw new InvalidOperationException(
                "R2 configuration missing: R2:AccountId, R2:AccessKeyId and R2:SecretAccessKey are required");
        }

        _endpoint = $"https://{accountId}.r2.cloudflarestorage.com";

        var config = new AmazonS3Config
        {
            ServiceURL = _endpoint,
            ForcePathStyle = true,
            // R2 rejects the AWS SDK v4 default CRC32 checksums
            RequestChecksumCalculation = RequestChecksumCalculation.WHEN_REQUIRED,
            ResponseChecksumValidation = ResponseChecksumValidation.WHEN_REQUIRED,
        };

        _s3 = new AmazonS3Client(new BasicAWSCredentials(accessKeyId, secretAccessKey), config);

        _logger.LogInformation(
            "R2StorageService initialized with bucket: {BucketName}",
            _bucketName);
    }

    public async Task<string> UploadFileAsync(
        string localFilePath,
        string blobPath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            if (!File.Exists(localFilePath))
            {
                throw new FileNotFoundException($"Local file not found: {localFilePath}");
            }

            _logger.LogInformation("Uploading file to R2: {BlobPath}", blobPath);

            var request = new PutObjectRequest
            {
                BucketName = _bucketName,
                Key = blobPath,
                FilePath = localFilePath,
                // R2 does not support aws-chunked (STREAMING-AWS4-HMAC-SHA256-PAYLOAD)
                UseChunkEncoding = false,
            };

            await _s3.PutObjectAsync(request, cancellationToken);

            var url = $"{_endpoint}/{_bucketName}/{blobPath}";
            _logger.LogInformation("Successfully uploaded file to: {BlobUri}", url);
            return url;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error uploading file {LocalPath} to R2 object {BlobPath}",
                localFilePath,
                blobPath);
            throw;
        }
    }

    public async Task DownloadFileAsync(
        string blobPath,
        string localFilePath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation(
                "Downloading R2 object to local file: {BlobPath} -> {LocalPath}",
                blobPath,
                localFilePath);

            var directory = Path.GetDirectoryName(localFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var response = await _s3.GetObjectAsync(_bucketName, blobPath, cancellationToken);
            await response.WriteResponseStreamToFileAsync(localFilePath, false, cancellationToken);

            _logger.LogInformation("Successfully downloaded object to: {LocalPath}", localFilePath);
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            throw new FileNotFoundException($"Blob not found: {blobPath}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error downloading R2 object {BlobPath} to {LocalPath}",
                blobPath,
                localFilePath);
            throw;
        }
    }

    public async Task<bool> BlobExistsAsync(
        string blobPath,
        CancellationToken cancellationToken = default)
    {
        try
        {
            await _s3.GetObjectMetadataAsync(_bucketName, blobPath, cancellationToken);
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking R2 object existence: {BlobPath}", blobPath);
            return false;
        }
    }
}
