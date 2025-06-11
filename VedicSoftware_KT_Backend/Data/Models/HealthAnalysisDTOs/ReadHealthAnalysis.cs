namespace VedicSoftware_KT_Backend;

public class ReadHealthAnalysis
{
    public IEnumerable<int> requirement_one { get; set; }
    public string birthAndLifeBath_Number { get; set; }
    public Content birthAndLifeBath_Content { get; set; }
    public Content Health_Description { get; set; }
    public Content Pythagorean { get; set; }
    public int PersonalYearNumber { get; set; }
    public int PersonalMonthNumber { get; set; }
    public int PersonalDayNumber { get; set; }
    public Content PerYearContentId { get; set; }
    public Content PerMonContentId { get; set; }
    public Content PerDayContentId { get; set; }
    public Content TDLIContentId { get; set; }
    public Content TDLAContentId { get; set; }
    //public IEnumerable<Content> requirement_five { get; set; }
    public Alphabet Alphabet_Content { get; set; }
    public NameCompound Names_Compound { get; set; }
}


