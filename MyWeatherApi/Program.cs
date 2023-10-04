using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyWeatherApi.Services;
using MyWeatherApi.Services.Abstractions;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureAppConfiguration(configuration =>
    {
        configuration.AddJsonFile("config.json", false, true);
    })
    .ConfigureServices(services =>
    {
        services
            .AddSingleton<ICacheService, CacheService>()
            .AddScoped<IWeatherService, WeatherService>()
            .AddScoped<IAuthService, AuthService>()
            .AddScoped<IJWTGenerator, JWTGenerator>()
            .AddTransient<IJWTValidator, JWTValidator>()
            .AddHttpClient();
    })
    .Build();

host.Run();
