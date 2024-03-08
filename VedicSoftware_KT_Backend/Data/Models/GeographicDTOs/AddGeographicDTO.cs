using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class AddGeographicDTO
{
    [Required]
    public DateTime DateTime { get; set; }
    //[Required]
    //public string Time { get; set; }
    [Required]
    public double Latitude { get; set; } = 0;
    [Required]
    public double Longitude { get; set; } = 0;
    [Required]
    public int Timezone { get; set; } = 0;
    public string DateLightSaving { get; set; }
    public string Place { get; set; }
}
