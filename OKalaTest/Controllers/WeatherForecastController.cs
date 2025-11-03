using OKalaTest.Models;
using OKalaTest.Services;
using Microsoft.AspNetCore.Mvc;


namespace OKalaTest.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly IWeatherForecastService _weatherService;

        public WeatherForecastController(IWeatherForecastService weatherService)
        {
            _weatherService = weatherService;
        }

        [HttpGet]
        public async Task<ActionResult<WeatherResponse>> Get(string cityName)
        {
            return await _weatherService.Get(cityName);
        }
    }
}