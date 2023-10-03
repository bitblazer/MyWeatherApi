using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyWeatherApi;

var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureAppConfiguration(configuration =>
    {
        configuration.AddJsonFile("config.json", false, true);
    })
    .ConfigureServices(services =>
    {
        services.AddScoped<JWTGenerator>();
        services.AddTransient<JWTValidator>();
    })
    .Build();

host.Run();
