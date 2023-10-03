using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using MyWeatherApi.Entities;
using Newtonsoft.Json;
using System.Net;

namespace MyWeatherApi.Functions.Auth
{
    public class UserAuthentication
    {
        private readonly ILogger _logger;
        private readonly JWTGenerator _jwtGenerator;

        public UserAuthentication(ILoggerFactory loggerFactory, JWTGenerator jwtGenerator)
        {
            _logger = loggerFactory.CreateLogger<UserAuthentication>();
            _jwtGenerator = jwtGenerator;
        }

        [Function(nameof(UserAuthentication))]
        public async Task<HttpResponseData> RunAsync([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData requestData)
        {
            _logger.LogInformation("C# HTTP trigger function processed a request.");

            var body = await new StreamReader(requestData.Body).ReadToEndAsync();
            var userCredentials = JsonConvert.DeserializeObject<UserCredentials>(body);

            bool authenticated = userCredentials?.User.Equals("Paul", StringComparison.InvariantCultureIgnoreCase) ?? false;
            var response = requestData.CreateResponse();

            if (!authenticated)
            {
                response.StatusCode = HttpStatusCode.Unauthorized;
            }
            else
            {
                var token = _jwtGenerator.IssusingJWT(userCredentials!.User);

                response.StatusCode = HttpStatusCode.OK;
                response.Headers.Add("Content-Type", "text/plain; charset=utf-8");
                await response.WriteStringAsync(token);
            }

            return response;
        }
    }
}
