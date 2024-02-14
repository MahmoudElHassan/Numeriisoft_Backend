using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class Geographic
{
    [Key]
    public Guid GeographicId { get; set; }
    [Required]
    public double Latitude { get; set;} = 0;
    [Required]
    public double Longitude { get; set; } = 0;
    [Required]
    public DateTime TimeZone { get; set; } = DateTime.UtcNow;
    public DateTime Sunrise { get; set; } = new DateTime();
    public DateTime Sunset { get; set; } = new DateTime();
    public DateTime SuriseOfNextDay { get; set; } = new DateTime();
    public int DayLenght { get; set; } = 0;
    public int NightLenght { get; set; } = 0;
    public string SunDegree { get; set; } = string.Empty;
    public string MoonDegree { get; set; } = string.Empty;
    public string SunSign { get; set; } = string.Empty;
    public string MoonSign { get; set; } = string.Empty;
    public double SunLongitude { get; set; } = 0;
    public double MoonLongitude { get; set; } = 0;
    public string Vara { get; set; } = string.Empty;
    public string Yoga { get; set; } = string.Empty;
    public DateTime YogaEndTime { get; set; } = new DateTime();
    public string Tithi { get; set; } = string.Empty;
    public DateTime TithiEndTime { get; set; } = new DateTime();
    public IEnumerable<string>? Chaugadhiya { get; set; }
    public IEnumerable<string>? Hora { get; set; }
    public IEnumerable<DateTime>? Rahu_Kaal { get; set; }
    public IEnumerable<string>? Karan { get; set; }

    public bool IsDelete { get; set; }
}