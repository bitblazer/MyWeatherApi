using JWT;
using JWT.Algorithms;
using JWT.Serializers;
using Microsoft.Extensions.Configuration;
using MyWeatherApi.Services.Abstractions;

namespace MyWeatherApi.Services
{
    public class JWTGenerator : IJWTGenerator
    {
        private readonly IJwtAlgorithm _algorithm = new HMACSHA256Algorithm();
        private readonly IJsonSerializer _serializer = new JsonNetSerializer();
        private readonly IBase64UrlEncoder _base64Encoder = new JwtBase64UrlEncoder();
        private readonly IJwtEncoder _jwtEncoder;
        private readonly IConfiguration _configuration;

        public JWTGenerator(IConfiguration configuration)
        {
            _jwtEncoder = new JwtEncoder(_algorithm, _serializer, _base64Encoder);
            _configuration = configuration;
        }

        public string IssusingJWT(string user)
        {
            Dictionary<string, object> claims = new()
            {
                { "username", user },
                { "role", "admin" }
            };

            var jwt = _jwtEncoder.Encode(claims, _configuration["jwtSecret"]);

            return jwt;
        }
    }
}
