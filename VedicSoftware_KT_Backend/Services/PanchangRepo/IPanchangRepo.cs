namespace VedicSoftware_KT_Backend;

public interface IPanchangRepo
{
    Task<Panchang> GetById(string id);
    Task<List<double>> calSunDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calMoonDegree(DateTime timeZone, string date, string dateNext);
    Task<double> GetDegreeMinSecInto_Sec(String position);
    Task<double> GetDegreeMinSecInto_Min(String position);
    Task<string> GetSec_IntoDegreeMinSec(double totalSecs);
    Task<string> GetMin_IntoDegreeMinSec(double totalMin);
    Task<double> GetSignDegreeMinSecInto_Deg(String position, double sign);

}
