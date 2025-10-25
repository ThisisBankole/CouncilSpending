namespace CouncilSpending.Application.Interfaces;

public interface IBlobStorageService
{
    /// <summary>
    /// Upload a file to Azure Blob Storage
    /// </summary>
    /// <param name="localFilePath">Path to local file</param>
    /// <param name="blobPath">Path in blob storage (e.g., "salford/april-2025.csv")</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The full blob URL</returns>
    Task<string> UploadFileAsync(
        string localFilePath, 
        string blobPath, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Download a file from Azure Blob Storage
    /// </summary>
    /// <param name="blobPath">Path in blob storage</param>
    /// <param name="localFilePath">Where to save the downloaded file</param>
    /// <param name="cancellationToken">Cancellation token</param>
    Task DownloadFileAsync(
        string blobPath, 
        string localFilePath, 
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if a blob exists
    /// </summary>
    /// <param name="blobPath">Path in blob storage</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>True if blob exists</returns>
    Task<bool> BlobExistsAsync(
        string blobPath, 
        CancellationToken cancellationToken = default);
}