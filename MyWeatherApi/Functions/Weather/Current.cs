using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MyWeatherApi.Entities;
using MyWeatherApi.Results.Generics;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RestSharp;
using System.Net;

namespace MyWeatherApi.Functions.Weather
{
    public class Current
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger _logger;
        private readonly JWTValidator _jwtValidator;

        public Current(IConfiguration configuration, ILoggerFactory loggerFactory, JWTValidator jwtValidator)
        {
            _configuration = configuration;
            _logger = loggerFactory.CreateLogger<Current>();
            _jwtValidator = jwtValidator;
        }

        [Function(nameof(Current))]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get")] HttpRequestData requestData)
        {
            _logger.LogInformation("HTTP trigger function processed a request.");

            _jwtValidator.ValidateJWT(requestData);

            if (!_jwtValidator.IsValid)
            {
                var unauthorizedResponse = requestData.CreateResponse(HttpStatusCode.Unauthorized);

                return unauthorizedResponse;
            }

            var result = RequestResult<WeatherData>.Create(false);
            var parameter = requestData.Query["city"];

            if (string.IsNullOrWhiteSpace(parameter))
            {
                result.Message = "Please provide a valid 'city' parameter.";
            }
            else
            {
                var restClient = new RestClient("http://api.weatherapi.com/v1/current.json");
                var restRequest = new RestRequest()
                    .AddParameter("key", _configuration["weatherapiKey"])
                    .AddParameter("q", parameter);

                try
                {
                    var restResponse = await restClient.GetAsync(restRequest);

                    if (restResponse.Content != null && restResponse.IsSuccessStatusCode)
                    {
                        var settings = new JsonSerializerSettings
                        {
                            ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() },
                        };
                        result.Data = JsonConvert.DeserializeObject<WeatherData>(restResponse.Content, settings);
                        result.Successful = true;
                    }
                    else
                    {
                        throw new Exception(restResponse.StatusCode + " " + restResponse.ErrorMessage + " " + restResponse.Content);
                    }
                }
                catch (Exception e)
                {
                    result.Message = e.Message;
                }
            }

            var response = requestData.CreateResponse(HttpStatusCode.OK);
            response.Headers.Add("Content-Type", "application/json; charset=utf-8");

            var serialized = JsonConvert.SerializeObject(result);

            await response.WriteStringAsync(serialized);

            return response;
        }
    }
}
