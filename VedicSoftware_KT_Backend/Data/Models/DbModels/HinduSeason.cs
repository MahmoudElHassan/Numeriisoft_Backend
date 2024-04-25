using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class HinduSeason
{
    public int YEAR { get; set; }
    public string HinduSeasons { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
