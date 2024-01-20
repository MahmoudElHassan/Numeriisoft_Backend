namespace VedicSoftware_KT_Backend;

public class ReadGeographicDTO
{
    public Guid GeographicId { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public DateTime TimeZone { get; set; }
    public DateTime Sunrise { get; set; }
    public DateTime Sunset { get; set; }
    public DateTime SuriseOfNextDay { get; set; }
    public int DayLenght { get; set; }
    public int NightLenght { get; set; }
    public string Vara { get; set; }
    public IEnumerable<string>? Chaugadhiya { get; set; }
    public IEnumerable<string>? Hora { get; set; }
    public IEnumerable<DateTime>? Rahu_Kaal { get; set; }
    public bool IsDelete { get; set; }
}
