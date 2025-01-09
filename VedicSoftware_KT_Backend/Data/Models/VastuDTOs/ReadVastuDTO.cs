using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class ReadVastuDTO
{
    public string[] Direction { get; set; }
    public decimal[] Area { get; set; }
    //public decimal[] Average { get; set; }
    //public decimal[] Upper_Limit { get; set; }
    //public decimal[] Lower_Limit { get; set; }
    public decimal[][] Average_Upper_Lower { get; set; }
}
