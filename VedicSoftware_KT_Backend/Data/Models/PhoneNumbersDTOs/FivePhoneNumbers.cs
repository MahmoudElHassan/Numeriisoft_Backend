using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class FivePhoneNumbers
{
    [Required]
    public string PhoneNo_One { get; set; }
    public string PhoneNo_Two { get; set; } = "";
    public string PhoneNo_Three { get; set; } = "";
    public string PhoneNo_Four { get; set; } = "";
    public string PhoneNo_Five { get; set; } = "";
}
