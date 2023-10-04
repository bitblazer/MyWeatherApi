namespace MyWeatherApi.Services.Abstractions
{
    public interface IJWTGenerator
    {
        string IssusingJWT(string user);
    }
}
