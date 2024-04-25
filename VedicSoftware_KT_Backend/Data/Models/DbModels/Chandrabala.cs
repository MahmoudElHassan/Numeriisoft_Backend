using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class Chandrabala
{
    public int ZodiacNum { get; set; }
    [MaxLength(30)]
    public string MoonZodiacSign { get; set; }
    [MaxLength(500)]
    public string ChandrabalaSign { get; set; }
}
