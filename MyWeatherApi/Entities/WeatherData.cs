namespace MyWeatherApi.Entities;

public class WeatherData
{
    public Location Location { get; set; } = new();
    public Current Current { get; set; } = new();
}
