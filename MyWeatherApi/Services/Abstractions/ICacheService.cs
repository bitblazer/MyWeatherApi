using MyWeatherApi.Entities;

namespace MyWeatherApi.Services.Abstractions
{
    public interface ICacheService
    {
        CachedData? GetWeatherData(string city);
        void SaveWeatherData(string city, WeatherData weatherData);
    }
}
