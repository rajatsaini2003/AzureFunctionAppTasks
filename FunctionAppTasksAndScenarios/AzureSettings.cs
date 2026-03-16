public class AzureSettings
{
    public string StorageAccountName { get; set; } = string.Empty;
    public string SourceContainerName { get; set; } = string.Empty;
    public string DestinationContainerName { get; set; } = string.Empty;
    public string QueueName {  get; set; } = string.Empty;
    public string SenderDomain {  get; set; } = string.Empty;
    public string Recipent {  get; set; } = string.Empty;
    public string ACSEMAILCONNECTIONSTRING {  get; set; } = string.Empty;
}