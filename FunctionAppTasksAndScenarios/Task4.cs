using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Net;

namespace FunctionAppTasksAndScenarios;

public class Task4
{
    private readonly ILogger<Task4> _logger;
    private readonly AzureSettings _settings;

    public Task4(
        ILoggerFactory loggerFactory,
        IOptions<AzureSettings> options)
    {
        _settings = options.Value;
        _logger = loggerFactory.CreateLogger<Task4>();
    }

    [Function("Task4")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get", Route = "users/{id}")] HttpRequestData req,
        [TableInput(
        tableName: "task4",
        partitionKey: "rajat123",
        rowKey: "{id}",
        Connection = "ConnectionString"
        )] UserEntity user)
    {
        var response = req.CreateResponse();

        if (user == null)
        {
            response.StatusCode = HttpStatusCode.NotFound;
            return response;
        }

        response.StatusCode = HttpStatusCode.OK;
        await response.WriteAsJsonAsync(user);
        return response;
    }
}