using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class HinduMonths
{
    public int YEAR { get; set; }
    public string HinduMonth { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}
