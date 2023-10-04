using Microsoft.Extensions.Configuration;
using MyWeatherApi.Entities;
using MyWeatherApi.Results.Generics;
using MyWeatherApi.Services.Abstractions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace MyWeatherApi.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly IConfiguration _configuration;
        private readonly ICacheService _cacheService;
        private readonly IHttpClientFactory _httpClientFactory;

        public WeatherService(IConfiguration configuration, ICacheService cacheService, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _cacheService = cacheService;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<RequestResult<WeatherData>> GetCurrentAsync(string? city)
        {
            var result = RequestResult<WeatherData>.Create(false);

            if (string.IsNullOrWhiteSpace(city))
            {
                result.Message = "Please provide a valid 'city' parameter.";

                return result;
            }

            var cachedData = _cacheService.GetWeatherData(city);

            if (cachedData != null && cachedData.LastUpdate >= DateTime.UtcNow.Subtract(TimeSpan.FromHours(1)))
            {
                result.Data = cachedData.WeatherData;
                result.Successful = true;

                return result;
            }

            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var apiUrl = _configuration["weatherapiUrl"];
                var apiKey = _configuration["weatherapiKey"];
                var restResponse = await httpClient.GetAsync($"{apiUrl}?key={apiKey}&q={city}");

                if (restResponse.IsSuccessStatusCode)
                {
                    var content = await restResponse.Content.ReadAsStringAsync();
                    var settings = new JsonSerializerSettings
                    {
                        ContractResolver = new DefaultContractResolver { NamingStrategy = new SnakeCaseNamingStrategy() },
                    };
                    var weatherData = JsonConvert.DeserializeObject<WeatherData>(content, settings);

                    if (weatherData != null)
                    {
                        _cacheService.SaveWeatherData(city, weatherData);
                        result.Data = weatherData;
                        result.Successful = true;
                    }
                }
                else
                {
                    result.Message = $"{restResponse.StatusCode} {restResponse.ReasonPhrase}";
                }
            }
            catch (Exception e)
            {
                result.Message = e.Message;
            }

            return result;
        }
    }
}