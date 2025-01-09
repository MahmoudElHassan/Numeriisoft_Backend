using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class NumberDescriptions
{
    [Key]
    public string ContentID { get; set; }
    public string Description { get; set; }
    public string Header { get; set; }
    public string Footer { get; set; }
    public string Title { get; set; }
    public bool? IsActive { get; set; } // Use bool? for nullable bit
    public long DetailsID { get; set; }
    public int? SortOrder { get; set; } // Use int? for nullable int
    public string Category { get; set; }
    public string ReportType { get; set; }
}
