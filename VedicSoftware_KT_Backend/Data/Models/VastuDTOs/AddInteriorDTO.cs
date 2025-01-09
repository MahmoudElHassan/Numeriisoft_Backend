using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class AddInteriorDTO
{
    [Required]
    public string Category { get; set; }
    [Required]
    public string HouseholdEntity { get; set; }
    [Required]
    public string Direction { get; set; }
}
