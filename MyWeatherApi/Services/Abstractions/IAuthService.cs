using MyWeatherApi.Entities;

namespace MyWeatherApi.Services.Abstractions
{
    public interface IAuthService
    {
        bool AuthenticateUser(UserCredentials? userCredentials);
    }
}
