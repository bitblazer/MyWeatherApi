using JWT;
using JWT.Algorithms;
using JWT.Serializers;

namespace MyWeatherApi
{
    public class GenerateJWT
    {
        private readonly IJwtAlgorithm _algorithm = new HMACSHA256Algorithm();
        private readonly IJsonSerializer _serializer = new JsonNetSerializer();
        private readonly IBase64UrlEncoder _base64Encoder = new JwtBase64UrlEncoder();
        private readonly IJwtEncoder _jwtEncoder;

        public GenerateJWT()
        {
            _jwtEncoder = new JwtEncoder(_algorithm, _serializer, _base64Encoder);
        }

        public string IssusingJWT(string user)
        {
            Dictionary<string, object> claims = new()
            {
                { "username", user },
                { "role", "admin" }
            };

            var jwt = _jwtEncoder.Encode(claims, "{1520A1C5-5B1A-4686-8055-27ABBB6E5E6D}");

            return jwt;
        }
    }
}
