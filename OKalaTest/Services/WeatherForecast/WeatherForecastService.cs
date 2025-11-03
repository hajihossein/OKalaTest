using RestEase;
using OKalaTest.Models;
using OKalaTest.RestApi;
using Microsoft.Extensions.Options;


namespace OKalaTest.Services
{
    public class WeatherForecastService : IWeatherForecastService
    {
        private readonly IWeatherForecastApi _weatherApi;
        private readonly IOptions<WeatherAppSettings> _options;
        public WeatherForecastService(IWeatherForecastApi weatherApi, IOptions<WeatherAppSettings> options)
        {
            _weatherApi = weatherApi;
            _options = options;
        }

        public async Task<WeatherResponse> Get(string cityName)
        {
            var weather = await _weatherApi.GetWeatherAsync(cityName, _options.Value.ApiKey);

            var air = await _weatherApi.GetAirPollutionAsync(weather.Coord.Lat, weather.Coord.Lon, _options.Value.ApiKey);
            var airData = air.List.FirstOrDefault();

            return new WeatherResponse
            {
                Latitude = weather.Coord?.Lat ?? 0,
                Longitude = weather.Coord?.Lon ?? 0,
                Temperature = weather.Main?.Temp ?? 0,
                Humidity = weather.Main?.Humidity ?? 0,
                WindSpeed = weather.Wind?.Speed ?? 0,
                AirQualityIndex = airData?.Main?.AQI ?? 0,
                MajorPollutants = airData?.Components != null ? new MajorPollutants
                {
                    PM2_5 = airData.Components.PM2_5,
                    PM10 = airData.Components.PM10,
                    CO = airData.Components.CO,
                    NO = airData.Components.NO,
                    NO2 = airData.Components.NO2,
                    SO2 = airData.Components.SO2,
                    O3 = airData.Components.O3,
                    NH3 = airData.Components.NH3
                } : new MajorPollutants()
            };
        }
    }
}
