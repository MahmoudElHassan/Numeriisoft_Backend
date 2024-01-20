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
    public string Vara { get; set; } = string.Empty;
    public IEnumerable<string>? Chaugadhiya { get; set; }
    public IEnumerable<string>? Hora { get; set; }
    public IEnumerable<DateTime>? Rahu_Kaal { get; set; }
    public bool IsDelete { get; set; } 
}