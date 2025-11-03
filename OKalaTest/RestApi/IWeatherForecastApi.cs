using RestEase;
using OKalaTest.Models;


namespace OKalaTest.RestApi
{
    public interface IWeatherForecastApi
    {
        [Get("data/2.5/weather")]
        Task<OpenWeatherMapResponse> GetWeatherAsync(
        [Query] string q,
        [Query] string appid,
        [Query] string units = "metric");

        [Get("data/2.5/air_pollution")]
        Task<OpenWeatherMapAirResponse> GetAirPollutionAsync(
        [Query] double lat,
        [Query] double lon,
        [Query] string appid);
    }
}
