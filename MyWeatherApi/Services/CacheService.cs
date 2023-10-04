using MyWeatherApi.Entities;
using MyWeatherApi.Services.Abstractions;

namespace MyWeatherApi.Services
{
    public class CacheService : ICacheService
    {
        private readonly Dictionary<string, CachedData> _cache = new();

        public CachedData? GetWeatherData(string city)
        {
            try
            {
                return _cache[city.ToLowerInvariant()];
            }
            catch
            {
                return null;
            }
        }

        public void SaveWeatherData(string city, WeatherData weatherData)
        {
            var exists = _cache.TryGetValue(city.ToLowerInvariant(), out _);

            if (exists)
            {
                _cache[city].WeatherData = weatherData;
                _cache[city].LastUpdate = DateTime.UtcNow;
            }
            else
            {
                try
                {
                    var cachedData = new CachedData(city.ToLowerInvariant(), DateTime.UtcNow, weatherData);
                   _cache.Add(city, cachedData);
                }
                catch (Exception)
                {
                }
            }
        }
    }
}
