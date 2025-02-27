using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class AdditionalPanchang
{
    public string Chandrabala { get; set; }
    public GhatakData GhatakData { get; set; }
    public string Tarabala { get; set; }
    public TaraChakra TaraChakra { get; set; }

}
