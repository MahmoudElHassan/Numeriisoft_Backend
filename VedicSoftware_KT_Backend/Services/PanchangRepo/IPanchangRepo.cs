namespace VedicSoftware_KT_Backend;

public interface IPanchangRepo
{
    Task<PanchangDTO> GetById(string id);

    Task<List<double>> calSunDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calMoonDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calMarsDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calMercuryDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calJupiterDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calVenusDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calSaturnDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calRahuDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calKetuDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calUranusDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calNeptuneDegree(DateTime timeZone, string date, string dateNext);
    Task<List<double>> calPlutoDegree(DateTime timeZone, string date, string dateNext);

    double GetDegreeMinSecInto_Sec(String position);
    double GetDegreeMinSecInto_Min(String position);
    string GetSec_IntoDegreeMinSec(double totalSecs);
    string GetMin_IntoDegreeMinSec(double totalMin);
    double GetSignDegreeMinSecInto_Deg(String position, double sign);
    //Task<double> GetSignDegreeMinSecInto_Long(String position);
}
