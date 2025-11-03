using OKalaTest.Models;

namespace OKalaTest.Services
{
    public interface IWeatherForecastService
    {
        Task<WeatherResponse> Get(string cityName);
    }
}
