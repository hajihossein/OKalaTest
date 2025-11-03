using RestEase;
using OKalaTest.RestApi;
using OKalaTest.Services;


namespace OKalaTest.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddHttpClient<IWeatherForecastApi>(c =>
            {
                c.BaseAddress = new Uri(configuration.GetSection("WeatherAppSettings")["BaseUrl"]);
            })
            .ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler())
            .AddTypedClient(client => RestClient.For<IWeatherForecastApi>(client));

            services.AddTransient<IWeatherForecastService, WeatherForecastService>();
            services.Configure<WeatherAppSettings>(configuration.GetSection("WeatherAppSettings"));
        }
    }
}
