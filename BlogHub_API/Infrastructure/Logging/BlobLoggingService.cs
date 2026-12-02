using Azure.Storage.Blobs;
using System.Text;

namespace BlogHub_API.Infrastructure.Logging;

public class BlobLoggingService : IBlobLoggingService
{
    private readonly BlobServiceClient _blobServiceClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<BlobLoggingService> _logger;

    public BlobLoggingService(
        BlobServiceClient blobServiceClient,
        IConfiguration configuration,
        ILogger<BlobLoggingService> logger)
    {
        _blobServiceClient = blobServiceClient;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task LogAsync(string message)
    {
        try
        {
            var containerName =
                _configuration["Storage:ContainerName"] ?? "logs";

            var containerClient = _blobServiceClient
                .GetBlobContainerClient(containerName);

            await containerClient.CreateIfNotExistsAsync();

            var fileName =
                $"log-{DateTime.UtcNow:yyyy-MM-dd-HH-mm-ss-fff}-{Guid.NewGuid():N}.txt";

            var blobClient = containerClient.GetBlobClient(fileName);

            var content = $"{DateTime.UtcNow:O}: {message}";
            var bytes = Encoding.UTF8.GetBytes(content);

            using var stream = new MemoryStream(bytes);

            await blobClient.UploadAsync(stream, overwrite: false);
        }
        catch (Exception ex)
        {
            // Logging failures must not invalidate successful API operations.
            _logger.LogError(ex, "Failed to write log to Azure Blob Storage.");
        }
    }
}