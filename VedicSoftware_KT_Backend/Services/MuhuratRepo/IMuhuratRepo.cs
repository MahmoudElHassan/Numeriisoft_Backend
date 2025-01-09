namespace VedicSoftware_KT_Backend;

public interface IMuhuratRepo
{
    MuhuratDTO GetMuhurat(string moonNakshatra, string tithi, string varaa, string yoga, string karanFirst, string karanSecond);
}
