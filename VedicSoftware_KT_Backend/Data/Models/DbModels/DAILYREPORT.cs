using System.ComponentModel.DataAnnotations;

namespace VedicSoftware_KT_Backend;

public class DAILYREPORT
{
    [Key]
    public string ContentID { get; set; }
    public string Description { get; set; }
    public string Header { get; set; }
    public string Footer { get; set; }
    public string Title { get; set; }
    public bool? IsActive { get; set; } // Nullable bool
    public long DetailsID { get; set; } // Not nullable
    public int? SortOrder { get; set; } // Nullable int
    public string Category { get; set; }
    public string ReportType { get; set; }
}
