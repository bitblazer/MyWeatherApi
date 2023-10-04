using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MyWeatherApi.Services.Abstractions;
using Newtonsoft.Json;
using System.Net;

namespace MyWeatherApi.Functions.Weather
{
    public class Current
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;
        private readonly IWeatherService _weatherService;
        private readonly IJWTValidator _jwtValidator;

        public Current(IConfiguration configuration, ILoggerFactory loggerFactory, IJWTValidator jwtValidator, IWeatherService weatherService)
        {
            _logger = loggerFactory.CreateLogger<Current>();
            _configuration = configuration;
            _jwtValidator = jwtValidator;
            _weatherService = weatherService;
        }

        [Function(nameof(Current))]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData requestData)
        {
            _logger.LogInformation("HTTP trigger function processed a request.");

            _jwtValidator.ValidateJWT(requestData);

            if (!_jwtValidator.IsValid)
            {
                return requestData.CreateResponse(HttpStatusCode.Unauthorized);
            }

            var parameter = requestData.Query["city"];
            var result = await _weatherService.GetCurrentAsync(parameter);
            var response = requestData.CreateResponse(HttpStatusCode.OK);

            response.Headers.Add("Content-Type", "application/json; charset=utf-8");

            var serialized = JsonConvert.SerializeObject(result);

            await response.WriteStringAsync(serialized);

            return response;
        }
    }
}
