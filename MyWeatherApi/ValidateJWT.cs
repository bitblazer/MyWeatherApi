using JWT.Algorithms;
using JWT.Builder;
using Microsoft.Azure.Functions.Worker.Http;

namespace MyWeatherApi
{
    public class ValidateJWT
    {
        public bool IsValid { get; } = false;
        public string? Username { get; } = string.Empty;
        public string? Role { get; } = string.Empty;

        public ValidateJWT(HttpRequestData requestData)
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
                    .WithSecret("{1520A1C5-5B1A-4686-8055-27ABBB6E5E6D}")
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
