using System.Net;
using System.Text.Json;
using Azure.Communication.Email;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FunctionAppTasksAndScenarios;

public class Task7
{
    private readonly ILogger<Task7> _logger;
    private readonly AzureSettings _settings;

    public Task7(ILoggerFactory loggerFactory, IOptions<AzureSettings> options)
    {
        _settings = options.Value;
        _logger = loggerFactory.CreateLogger<Task7>();
    }

    [Function("MorningEmail")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Function,"get")] HttpRequestData req)
    {
        var httpClient = new HttpClient();
        var apiResponse = await httpClient.GetStringAsync("https://api.open-meteo.com/v1/forecast?latitude=28.6&longitude=77.2&current_weather=true");
        _logger.LogInformation(apiResponse);
        using var json = JsonDocument.Parse(apiResponse);

        var weather = json.RootElement.GetProperty("current_weather");
        double temperature = weather.GetProperty("temperature").GetDouble();

        string body = $"Today's Temperature: {temperature}°C";


        EmailClient emailClient = new EmailClient(_settings.ACSEMAILCONNECTIONSTRING);

        var message = new EmailMessage(
            senderAddress: $"DoNotReply@{_settings.SenderDomain}",
            content: new EmailContent("Morning Weather Update")
            {
                PlainText = body
            },
            recipients: new EmailRecipients(
                new[] { new EmailAddress(_settings.Recipent) }
            )
        );
        await emailClient.SendAsync(Azure.WaitUntil.Completed, message);

        var response = req.CreateResponse(HttpStatusCode.OK);
        await response.WriteStringAsync("Email sent");

        return response;
    }
}