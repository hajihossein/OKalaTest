namespace OKalaTest.Models
{
    public class OpenWeatherMapResponse
    {
        public Coord Coord { get; set; }
        public Main Main { get; set; }
        public Wind Wind { get; set; }
    }

    public class Coord { public double Lon { get; set; } public double Lat { get; set; } }
    public class Main { public double Temp { get; set; } public int Humidity { get; set; } }
    public class Wind { public double Speed { get; set; } }
}
