using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class AddVastuAreaDTO
{
    [Required]
    public int Width { get; set; }
    [Required]
    public int Length { get; set; }
    [Required]
    public int Height { get; set; }
    //[Required]
    public int HomeOwner_Nakshatra { get; set; }
}
