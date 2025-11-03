namespace OKalaTest.Models
{
    public class OpenWeatherMapAirResponse
    {
        public List<AirList> List { get; set; }
    }

    public class AirList
    {
        public MainAir Main { get; set; }
        public Components Components { get; set; }
    }

    public class MainAir
    {
        public int AQI { get; set; }
    }

    public class Components
    {
        public double CO { get; set; }
        public double NO { get; set; }
        public double NO2 { get; set; }
        public double O3 { get; set; }
        public double SO2 { get; set; }
        public double PM2_5 { get; set; }
        public double PM10 { get; set; }
        public double NH3 { get; set; }
    }

}
