using Microsoft.Extensions.Options;
using Moq;
using OKalaTest.Models;
using OKalaTest.RestApi;
using OKalaTest.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace OKalaTest.Tests
{
    public class WeatherForecastServiceTests
    {
        [Fact]
        public async Task Get_ReturnsCorrectWeatherResponse()
        {
            var mockApi = new Mock<IWeatherForecastApi>();
            var options = Options.Create(new WeatherAppSettings { ApiKey = "fake-api-key" });

            var fakeWeather = new OpenWeatherMapResponse
            {
                Coord = new Coord { Lat = 35.6895, Lon = 51.3890 },
                Main = new Main { Temp = 25, Humidity = 50 },
                Wind = new Wind { Speed = 5 }
            };

            var fakeAir = new OpenWeatherMapAirResponse
            {
                List = new List<AirList>
            {
                new AirList
                {
                    Main = new MainAir { AQI = 2 },
                    Components = new Components
                    {
                        PM2_5 = 12,
                        PM10 = 20,
                        CO = 0.5,
                        NO = 0.02,
                        NO2 = 0.03,
                        SO2 = 0.01,
                        O3 = 0.04,
                        NH3 = 0.1
                    }
                }
            }
            };

            mockApi.Setup(x => x.GetWeatherAsync(It.IsAny<string>(), It.IsAny<string>(), "metric"))
                   .ReturnsAsync(fakeWeather);

            mockApi.Setup(x => x.GetAirPollutionAsync(fakeWeather.Coord.Lat, fakeWeather.Coord.Lon, It.IsAny<string>()))
                   .ReturnsAsync(fakeAir);

            var service = new WeatherForecastService(mockApi.Object, options);

            var result = await service.Get("Tehran");

            Assert.NotNull(result);
            Assert.Equal(35.6895, result.Latitude);
            Assert.Equal(51.3890, result.Longitude);
            Assert.Equal(25, result.Temperature);
            Assert.Equal(50, result.Humidity);
            Assert.Equal(5, result.WindSpeed);
            Assert.Equal(2, result.AirQualityIndex);

            Assert.Equal(12, result.MajorPollutants.PM2_5);
            Assert.Equal(20, result.MajorPollutants.PM10);
            Assert.Equal(0.5, result.MajorPollutants.CO);
            Assert.Equal(0.02, result.MajorPollutants.NO);
            Assert.Equal(0.03, result.MajorPollutants.NO2);
            Assert.Equal(0.01, result.MajorPollutants.SO2);
            Assert.Equal(0.04, result.MajorPollutants.O3);
            Assert.Equal(0.1, result.MajorPollutants.NH3);
        }
    }
}
