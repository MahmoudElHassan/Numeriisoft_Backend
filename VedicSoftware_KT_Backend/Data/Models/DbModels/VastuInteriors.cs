using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class VastuInteriors
{
    public string Category { get; set; }
    public string HouseholdEntity { get; set; }
    public string Directions { get; set; }
    public string Impact { get; set; }
    public string Results { get; set; }
    public string Remedies { get; set; }
}
