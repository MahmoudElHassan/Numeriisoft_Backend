using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class MobileTwoDigits
{
    public string Number { get; set; }
    public string Impact { get; set; }
    public string Results { get; set; }
}
