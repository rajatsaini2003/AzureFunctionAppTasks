using System;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace FunctionAppTasksAndScenarios;

public class Task5
{
    private readonly ILogger _logger;

    public Task5(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<Task5>();
    }

    [Function("Task5")]
    public void Run([TimerTrigger("0 */1 * * * *")] TimerInfo myTimer)
    {
        _logger.LogInformation("C# Timer trigger function executed at: {executionTime}", DateTime.Now);

        _logger.LogCritical("Drink Water");

        if (myTimer.ScheduleStatus is not null)
        {
            _logger.LogInformation("Next timer schedule at: {nextSchedule}", myTimer.ScheduleStatus.Next);
        }
    }
}