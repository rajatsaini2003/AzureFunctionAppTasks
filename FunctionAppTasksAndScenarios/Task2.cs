using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace FunctionAppTasksAndScenarios;

public class Task2
{
    private readonly ILogger<Task2> _logger;

    public class MarksRequest
    {
        public List<int>?Marks { get; set; }
    }
    public Task2(ILogger<Task2> logger)
    {
        _logger = logger;
    }

    [Function("Task2")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
    {
        _logger.LogInformation("Processing marks request.");
        string requestBody = await new StreamReader(req.Body).ReadToEndAsync();
        MarksRequest? Data = JsonSerializer.Deserialize<MarksRequest>(requestBody);
        HttpResponseData response = req.CreateResponse();
        if(Data?.Marks == null || Data.Marks.Count == 0 )
        {
            response.StatusCode = HttpStatusCode.BadRequest;
            await response.WriteStringAsync("Marks array is required.");
            return response;
        }
        double average = Data.Marks.Average();
        response.StatusCode = HttpStatusCode.OK;
        await response.WriteAsJsonAsync(new
        {
            average = average
        });
        return response;
    }
}