namespace VedicSoftware_KT_Backend;

public class PhoneNumber
{
    public string PhoneNo { get; set; }
    public IEnumerable<string> GroubNumber { get; set; }
    public IEnumerable<string> Impact { get; set; }
    public IEnumerable<string> Results { get; set; }
    public int SumNumber { get; set; }
    public int TotalNumber { get; set; }
}
