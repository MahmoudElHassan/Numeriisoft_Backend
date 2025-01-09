using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class Muhurat
{
    public string EventsName { get; set; }
    public string MoonNakshatra { get; set; }
    public string Tithi { get; set; }
    public string Vaara { get; set; }
    public string Sunzodiacsign { get; set; }
    public string HinduMonth { get; set; }
    public string Yoga { get; set; }
    public string Karana { get; set; }
    public string Specialcriteria { get; set; }
    public string Comments1 { get; set; }
    public string Comments2 { get; set; }
}
