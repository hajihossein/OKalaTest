namespace OKalaTest.Models
{
    public class WeatherResponse
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double Temperature { get; set; }
        public double Humidity { get; set; }
        public double WindSpeed { get; set; }
        public double AirQualityIndex { get; set; }
        public MajorPollutants MajorPollutants { get; set; } = new MajorPollutants();
    }

    public class MajorPollutants
    {
        public double PM2_5 { get; set; }
        public double PM10 { get; set; }
        public double CO { get; set; }
        public double NO { get; set; }
        public double NO2 { get; set; }
        public double SO2 { get; set; }
        public double O3 { get; set; }
        public double NH3 { get; set; }
    }
}
