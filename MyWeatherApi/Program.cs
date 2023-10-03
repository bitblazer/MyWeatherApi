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
            .AddScoped<IWeatherService, WeatherService>()
            .AddScoped<JWTGenerator>()
            .AddTransient<JWTValidator>();
    })
    .Build();

host.Run();
