using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using CouncilSpending.Application.Interfaces;

namespace CouncilSpending.Infrastructure.Services;

public class BlobStorageService : IBlobStorageService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly string _containerName;
    private readonly ILogger<BlobStorageService> _logger;

    public BlobStorageService(
        IConfiguration configuration,
        ILogger<BlobStorageService> logger)
    {
        _logger = logger;
        
        // Get connection string from config
        var connectionString = configuration.GetValue<string>("Azure:BlobStorage:ConnectionString");
        
        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException(
                "Azure Blob Storage connection string not found in configuration");
        }

        // Get container name from config
        _containerName = configuration.GetValue<string>("Azure:BlobStorage:ContainerName") 
            ?? "council-expense";

        // Create blob service client
        _blobServiceClient = new BlobServiceClient(connectionString);
        
        _logger.LogInformation(
            "BlobStorageService initialized with container: {ContainerName}", 
            _containerName);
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

            _logger.LogInformation(
                "Uploading file to blob storage: {BlobPath}", 
                blobPath);

           
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);

            // container exists?
            await containerClient.CreateIfNotExistsAsync(
                PublicAccessType.None, 
                cancellationToken: cancellationToken);

            // blob client
            var blobClient = containerClient.GetBlobClient(blobPath);

            // Upload file
            using var fileStream = File.OpenRead(localFilePath);
            await blobClient.UploadAsync(
                fileStream, 
                overwrite: true, 
                cancellationToken: cancellationToken);

            _logger.LogInformation(
                "Successfully uploaded file to: {BlobUri}", 
                blobClient.Uri);

            // blob URL
            return blobClient.Uri.ToString();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error uploading file {LocalPath} to blob {BlobPath}", 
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
                "Downloading blob to local file: {BlobPath} -> {LocalPath}", 
                blobPath, 
                localFilePath);

            // Get container client
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);

            // Get blob client
            var blobClient = containerClient.GetBlobClient(blobPath);

            // Check if blob exists
            if (!await blobClient.ExistsAsync(cancellationToken))
            {
                throw new FileNotFoundException($"Blob not found: {blobPath}");
            }

            // Ensure directory exists
            var directory = Path.GetDirectoryName(localFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Download blob
            await blobClient.DownloadToAsync(localFilePath, cancellationToken);

            _logger.LogInformation(
                "Successfully downloaded blob to: {LocalPath}", 
                localFilePath);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, 
                "Error downloading blob {BlobPath} to {LocalPath}", 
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
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            var blobClient = containerClient.GetBlobClient(blobPath);
            
            return await blobClient.ExistsAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking blob existence: {BlobPath}", blobPath);
            return false;
        }
    }
}