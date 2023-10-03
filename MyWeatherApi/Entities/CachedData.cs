namespace MyWeatherApi.Entities
{
    public class CachedData
    {
        public string CityName { get; set; }
        public DateTime LastUpdate { get; set; }
        public WeatherData WeatherData { get; set; }

        public CachedData(string cityName, DateTime lastUpdate, WeatherData weatherData)
        {
            CityName = cityName;
            LastUpdate = lastUpdate;
            WeatherData = weatherData;
        }
    }
}
