using Microsoft.Extensions.Configuration;
using MyWeatherApi.Entities;
using MyWeatherApi.Results.Generics;
using MyWeatherApi.Services.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using RestSharp;

namespace MyWeatherApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IConfiguration _configuration;

        public WeatherService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<RequestResult<WeatherData>> GetCurrentAsync(string? city)
        {
            var result = RequestResult<WeatherData>.Create(false);

            if (string.IsNullOrWhiteSpace(city))
            {
                result.Message = "Please provide a valid 'city' parameter.";
            }
            else
            {
                try
                {
                    var restClient = new RestClient(_configuration["weatherapiUrl"]);
                    var restRequest = new RestRequest()
                        .AddParameter("key", _configuration["weatherapiKey"])
                        .AddParameter("q", city);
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

            return result;
        }
    }
}
