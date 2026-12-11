using System.Net;
using System.Text.Json;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace FunctionApp;

public class CalculateVAT
{
    private readonly ILogger _logger;

    public CalculateVAT(ILoggerFactory loggerFactory)
    {
        _logger = loggerFactory.CreateLogger<CalculateVAT>();
    }

    [Function("CalculateVAT")]
    public async Task<HttpResponseData> Run(
        [HttpTrigger(AuthorizationLevel.Anonymous, "post")]
        HttpRequestData req)
    {
        using var reader = new StreamReader(req.Body);
var body = await reader.ReadToEndAsync();

_logger.LogInformation($"Request Body: {body}");

var request = JsonSerializer.Deserialize<VatRequest>(body,
    new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true
    });

        if (request == null || request.Price <= 0)
        {
            var badResponse =
                req.CreateResponse(HttpStatusCode.BadRequest);

            await badResponse.WriteAsJsonAsync(new
            {
                Error = "Price must be greater than NULL /zero"
            });

            return badResponse;
        }

        decimal vat = request.Price * 0.25m;

        decimal total = request.Price + vat;

        var response =
            req.CreateResponse(HttpStatusCode.OK);

        await response.WriteAsJsonAsync(new
        {
            PriceExVat = request.Price,
            Vat = vat,
            PriceIncVat = total
        });

        return response;
    }
}

public class VatRequest
{
    public decimal Price { get; set; }
}