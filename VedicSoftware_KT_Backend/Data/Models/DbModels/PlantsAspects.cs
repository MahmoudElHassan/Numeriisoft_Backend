using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class PlantsAspects
{
    [Key]
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ShortForm { get; set; } = string.Empty;
    public double StartDegree { get; set; } = 0;
    public double EndDegree { get; set; } = 0;
}
