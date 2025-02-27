namespace VedicSoftware_KT_Backend;

public class Yama
{
    public YamaData Yama_Day_One { get; set; }
    public YamaData Yama_Day_Two { get; set; }
    public YamaData Yama_Day_Three { get; set; }
    public YamaData Yama_Day_Four { get; set; }
    public YamaData Yama_Day_Five { get; set; }
    public YamaData Yama_Night_Six { get; set; }
    public YamaData Yama_Night_Seven { get; set; }
    public YamaData Yama_Night_Eight { get; set; }
    public YamaData Yama_Night_Nine { get; set; }
    public YamaData Yama_Night_Ten { get; set; }


    private Dictionary<int, YamaData> _yamaMap = new Dictionary<int, YamaData>();

    public Yama()
    {
        // *** Initialize ALL YamaData properties ***
        Yama_Day_One = new YamaData();
        Yama_Day_Two = new YamaData();
        Yama_Day_Three = new YamaData();
        Yama_Day_Four = new YamaData();
        Yama_Day_Five = new YamaData();
        Yama_Night_Six = new YamaData();
        Yama_Night_Seven = new YamaData();
        Yama_Night_Eight = new YamaData();
        Yama_Night_Nine = new YamaData();
        Yama_Night_Ten = new YamaData();

        _yamaMap.Add(1, Yama_Day_One);
        _yamaMap.Add(2, Yama_Day_Two);
        _yamaMap.Add(3, Yama_Day_Three);
        _yamaMap.Add(4, Yama_Day_Four);
        _yamaMap.Add(5, Yama_Day_Five);
        _yamaMap.Add(6, Yama_Night_Six);
        _yamaMap.Add(7, Yama_Night_Seven);
        _yamaMap.Add(8, Yama_Night_Eight);
        _yamaMap.Add(9, Yama_Night_Nine);
        _yamaMap.Add(10, Yama_Night_Ten);
    }

    public YamaData GetYamaData(int yamaNumber)
    {
        if (_yamaMap.ContainsKey(yamaNumber))
        {
            return _yamaMap[yamaNumber];
        }
        return null;
    }
}
