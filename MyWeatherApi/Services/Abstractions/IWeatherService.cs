using MyWeatherApi.Entities;
using MyWeatherApi.Results.Generics;

namespace MyWeatherApi.Services.Abstractions
{
    public interface IWeatherService
    {
        Task<RequestResult<WeatherData>> GetCurrentAsync(string? city);
    }
}
