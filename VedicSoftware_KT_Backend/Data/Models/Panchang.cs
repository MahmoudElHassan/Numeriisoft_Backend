using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class Panchang
{
    [Key]
    public string? Date { get; set; } 
    public string? Sun { get; set; }
    public string? Moon { get; set; }
    public string? Mars { get; set; }
    public string? MarsDirection { get; set; }
    public string? Mercury { get; set; }
    public string? MercDirection { get; set; }
    public string? Jupiter { get; set; }
    public string? JupiterDirection { get; set; }
    public string? Venus { get; set; }
    public string? VenusDirection { get; set; }
    public string? Saturn { get; set; }
    public string? SaturnDirection { get; set; }
    public string? Rahu { get; set; }
    public string? RahuDirection { get; set; }
    public string? Ketu { get; set; }
    public string? KetuDirection { get; set; }
    public string? Uranus { get; set; }
    public string? Neptune { get; set; }
    public string? Pluto { get; set; }
}
