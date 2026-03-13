using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;

namespace FunctionAppTasksAndScenarios;

public class CalculatorFunction
{
    private readonly ILogger<CalculatorFunction> _logger;

    public CalculatorFunction(ILogger<CalculatorFunction> logger)
    {
        _logger = logger;
    }

    [Function("CalculatorFunction")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("Calculator function processed a request.");
        try
        {


            var data = await JsonSerializer.DeserializeAsync<CalculatorRequest>(req.Body);

            if (data == null)
                return new BadRequestObjectResult("Invalid request body");
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(data);

            bool isValid = Validator.TryValidateObject(
                data,
                validationContext,
                validationResults,
                true
            );

            if (!isValid)
            {
                var errors = validationResults.Select(v => v.ErrorMessage);
                return new BadRequestObjectResult(errors);
            }


            double result;

            switch (data.Operator)
            {
                case "+":
                    result = data.A + data.B;
                    break;

                case "-":
                    result = data.A - data.B;
                    break;

                case "*":
                    result = data.A * data.B;
                    break;

                case "/":
                    if (data.B == 0)
                        return new BadRequestObjectResult("Division by zero not allowed");
                    result = data.A / data.B;
                    break;

                default:
                    return new BadRequestObjectResult("Invalid operator");
            }

            return new OkObjectResult(new
            {
                a = data.A,
                b = data.B,
                operatorUsed = data.Operator,
                result = result
            });
        } catch (Exception ex)
        {
            Console.WriteLine(ex.ToString());
            return null;
        }
    }
}

public class CalculatorRequest
{
    [Required]
    public double A { get; set; }
    [Required]
    public double B { get; set; }
    [Required]
    public string Operator { get; set; }
}