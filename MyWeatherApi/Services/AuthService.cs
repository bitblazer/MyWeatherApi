using MyWeatherApi.Entities;
using MyWeatherApi.Services.Abstractions;

namespace MyWeatherApi.Services
{
    public class AuthService : IAuthService
    {
        public bool AuthenticateUser(UserCredentials? userCredentials)
        {
            if (userCredentials == null)
            {
                return false;
            }

            if (userCredentials.User == "paul" && userCredentials.Password == "paul")
            {
                return true;
            }

            return false;
        }
    }
}
