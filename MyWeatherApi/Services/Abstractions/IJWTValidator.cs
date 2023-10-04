using Microsoft.Azure.Functions.Worker.Http;

namespace MyWeatherApi.Services.Abstractions
{
    public interface IJWTValidator
    {
        bool IsValid { get; }
        string? Username { get; }
        string? Role { get; }
        void ValidateJWT(HttpRequestData requestData);
    }
}
