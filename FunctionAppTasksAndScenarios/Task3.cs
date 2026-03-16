using Azure.Identity;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;


namespace FunctionAppTasksAndScenarios;

public class Task3
{
    private readonly ILogger _logger;
    private readonly AzureSettings _settings;

    public Task3(
        ILoggerFactory loggerFactory,
        IOptions<AzureSettings> options)
    {
        _settings = options.Value;
        _logger = loggerFactory.CreateLogger<Task3>();
    }

    [Function("Task3")]
    public async Task Run([TimerTrigger("0 */2 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        BlobServiceClient client = BlobStorageService(_settings.StorageAccountName);
        BlobContainerClient sourceContainer =
            client.GetBlobContainerClient(_settings.SourceContainerName);

        BlobContainerClient destinationContainer =
            client.GetBlobContainerClient(_settings.DestinationContainerName);
        await destinationContainer.CreateIfNotExistsAsync();

        await foreach(BlobItem item in sourceContainer.GetBlobsAsync())
        {
            string blobName = item.Name;
            BlobClient sourceBlob = sourceContainer.GetBlobClient(blobName);
            BlobClient destinationBlob = destinationContainer.GetBlobClient(blobName);

            bool destinationExists = await destinationBlob.ExistsAsync();

            if (!destinationExists)
            {
                _logger.LogInformation("Copying blob {blob}", blobName);

                await destinationBlob.StartCopyFromUriAsync(sourceBlob.Uri);
            }
            else
            {
                _logger.LogInformation("Blob {blob} already exists in destination", blobName);
            }
        }

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }

    public static BlobServiceClient BlobStorageService(string storageAccountName)
    {
        // The URI for the storage account
        string blobStorageUri = $"https://{storageAccountName}.blob.core.windows.net";
        var credential = new DefaultAzureCredential();

        return new BlobServiceClient(new Uri(blobStorageUri), credential);
    }
}