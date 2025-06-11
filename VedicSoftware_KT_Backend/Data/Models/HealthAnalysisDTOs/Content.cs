namespace VedicSoftware_KT_Backend;

public class Content
{
    public string Description { get; set; }
    public string Title { get; set; }
}

public class AlphabetContent
{
    public string Alphabet { get; set; }
    public string Description { get; set; }
    public string Title { get; set; }
}

public class Alphabet
{
    public AlphabetContent FirstLetter { get; set; }
    public AlphabetContent VowelLetter { get; set; }
    public AlphabetContent LastLetter { get; set; }
}


public class NamesContent
{
    public string Value { get; set; }
    public string Description { get; set; }
}

public class NameCompound 
{
    public NamesContent FirstName { get; set; }
    public NamesContent AllNames { get; set; }
}