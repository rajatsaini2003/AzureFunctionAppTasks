using Azure.Identity;
using Azure.Storage.Queues;
using Azure.Storage.Queues.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

using Azure.Storage.Blobs;
namespace FunctionAppTasksAndScenarios;

public class Task6
{
    private readonly ILogger<Task6> _logger;
    private readonly AzureSettings _settings;

    public Task6(
        ILoggerFactory loggerFactory,
        IOptions<AzureSettings> options)
    {
        _settings = options.Value;
        _logger = loggerFactory.CreateLogger<Task6>();
    }

    [Function("Task6")]
    public async Task Run([TimerTrigger("0 * * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        Console.WriteLine("\nCreating Queue Client...");
        QueueClient client = await GetQueueClient(_settings.QueueName);

        Console.WriteLine("\nReceiving messages from the queue...");
        // Get messages from the queue
        QueueMessage[] messages = await client.ReceiveMessagesAsync(maxMessages: 10);

        Console.WriteLine("\nCreating Blob Client...");
        BlobServiceClient blobClient = Task3.BlobStorageService(_settings.StorageAccountName);
        BlobContainerClient destinationContainer =
            blobClient.GetBlobContainerClient(_settings.DestinationContainerName);
        await destinationContainer.CreateIfNotExistsAsync();


        // Process and delete messages from the queue
        foreach (QueueMessage message in messages)
        {
            // "Process" the message = storing in blob
            if (message != null)
            {
                byte[] base64EncodedBytes = System.Convert.FromBase64String(message.MessageText);

                // 2. Convert the byte array back to a string using UTF-8 encoding
                string decodedMessage = System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
                Console.WriteLine($"Message: {decodedMessage}");
                string blobName = $"{DateTime.UtcNow:yyyyMMddHHmmss}-{message.MessageId}.txt";

                BinaryData data = BinaryData.FromString(decodedMessage);

                await destinationContainer.UploadBlobAsync(blobName, data);
                await client.DeleteMessageAsync(message.MessageId, message.PopReceipt);
            }

            // Let the service know we're finished with
            // the message and it can be safely deleted.
        }

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }
    public async Task<QueueClient> GetQueueClient(string queueName)
    {
        
        string storageAccountName = _settings.StorageAccountName;

        // Instantiate a QueueClient to create and interact with the queue
        QueueClient queueClient = new QueueClient(
            new Uri($"https://{storageAccountName}.queue.core.windows.net/{queueName}"),
            new DefaultAzureCredential());
        return queueClient;
    }
}