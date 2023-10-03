using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyWeatherApi;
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
            .AddScoped<JWTGenerator>()
            .AddTransient<JWTValidator>()
            .AddHttpClient();
    })
    .Build();

host.Run();
