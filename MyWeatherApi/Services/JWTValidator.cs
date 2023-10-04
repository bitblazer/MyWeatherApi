using JWT.Algorithms;
using JWT.Builder;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Configuration;
using MyWeatherApi.Services.Abstractions;

namespace MyWeatherApi.Services
{
    public class JWTValidator : IJWTValidator
    {
        private readonly IConfiguration _configuration;

        public bool IsValid { get; private set; } = false;
        public string? Username { get; private set; } = string.Empty;
        public string? Role { get; private set; } = string.Empty;

        public JWTValidator(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void ValidateJWT(HttpRequestData requestData)
        {
            if (!requestData.Headers.Contains("Authorization"))
            {
                return;
            }

            var authorizationHeader = requestData.Headers.GetValues("Authorization").FirstOrDefault();

            if (string.IsNullOrWhiteSpace(authorizationHeader))
            {
                return;
            }

            IDictionary<string, object>? claims;

            try
            {
                if (authorizationHeader.StartsWith("Bearer"))
                {
                    authorizationHeader = authorizationHeader.Substring(7);
                }

                claims = new JwtBuilder()
                    .WithAlgorithm(new HMACSHA256Algorithm())
                    .WithSecret(_configuration["jwtSecret"])
                    .MustVerifySignature()
                    .Decode<IDictionary<string, object>>(authorizationHeader);
            }
            catch (Exception)
            {
                return;
            }

            Username = Convert.ToString(claims["username"]);
            Role = Convert.ToString(claims["role"]);
            IsValid = true;
        }
    }
}
