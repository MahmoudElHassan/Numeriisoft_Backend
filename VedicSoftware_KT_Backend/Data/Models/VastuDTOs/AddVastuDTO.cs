using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class AddVastuDTO
{
    [Required]
    public string[] Direction { get; set; }
    [Required]
    public decimal[] Area { get; set; }
}
