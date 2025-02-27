using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace VedicSoftware_KT_Backend;

[Keyless]
public class PANCHPAKSHI
{
    public int YAMA { get; set; }
    public string day { get; set; }
    public string Paksha { get; set; }
    public string BirdName { get; set; }
    public string Activities { get; set; }
}