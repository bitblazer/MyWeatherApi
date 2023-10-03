using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using MyWeatherApi.Entities;
using System.Net;

namespace MyWeatherApi.Functions.Auth
{
    public class UserAuthentication
    {
        private readonly ILogger _logger;

        public UserAuthentication(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<UserAuthentication>();
        }

        [Function(nameof(UserAuthentication))]
        public async Task<HttpResponseData> RunAsync(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req,
            [FromBody] UserCredentials userCredentials)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            bool authenticated = userCredentials?.User.Equals("Paul", StringComparison.InvariantCultureIgnoreCase) ?? false;
            var response = req.CreateResponse();

            if (!authenticated)
            {
                response.StatusCode = HttpStatusCode.Unauthorized;
            }
            else
            {
                var jwtGenerator = new GenerateJWT();
                var token = jwtGenerator.IssusingJWT(userCredentials!.User);

                response.StatusCode = HttpStatusCode.OK;
                response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
                await response.WriteStringAsync(token);
            }

            return response;
        }
    }
}
