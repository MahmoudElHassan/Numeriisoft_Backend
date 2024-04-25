using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class Tarabala
{
    public int NakshatraNum { get; set; }
    [MaxLength(30)]
    public string MoonNakshatra { get; set; }
    [MaxLength(500)]
    public string TarabalaNakshatra { get; set; }
}
