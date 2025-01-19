
using Microsoft.EntityFrameworkCore;

namespace VedicSoftware_KT_Backend;

public class PlantsAspectsRepo : IPlantsAspectsRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    private readonly IPanchangRepo _panchang;
    #endregion

    #region Ctor
    public PlantsAspectsRepo(ApplicationDbContext context, IPanchangRepo panchang)
    {
        _context = context;
        _panchang = panchang;
    }
    #endregion

    #region Public Methods

    public async Task<SunAspects> AddSunAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new SunAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects & save in Database
            dbModel.Moon = CalculateAspect(longtitude[0], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[0], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[0], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[0], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[0], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[0], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[0], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[0], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[0], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[0], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[0], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }


    public async Task<MoonAspects> AddMoonAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new MoonAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[1], longtitude[0]);
            dbModel.Mars = CalculateAspect(longtitude[1], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[1], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[1], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[1], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[1], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[1], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[1], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[1], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[1], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[1], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<MarsAspects> AddMarsAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new MarsAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[2], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[2], longtitude[1]);
            dbModel.Mercury = CalculateAspect(longtitude[2], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[2], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[2], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[2], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[2], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[2], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[2], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[2], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[2], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<MercuryAspects> AddMercuryAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new MercuryAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[3], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[3], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[3], longtitude[2]);
            dbModel.Jupiter = CalculateAspect(longtitude[3], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[3], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[3], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[3], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[3], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[3], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[3], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[3], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<JupiterAspects> AddJupiterAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new JupiterAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[4], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[4], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[4], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[4], longtitude[3]);
            dbModel.Venus = CalculateAspect(longtitude[4], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[4], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[4], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[4], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[4], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[4], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[4], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<VenusAspects> AddVenusAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new VenusAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[5], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[5], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[5], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[5], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[5], longtitude[4]);
            dbModel.Saturn = CalculateAspect(longtitude[5], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[5], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[5], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[5], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[5], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[5], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<SaturnAspects> AddSaturnAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new SaturnAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[6], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[6], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[6], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[6], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[6], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[6], longtitude[5]);
            dbModel.Rahu = CalculateAspect(longtitude[6], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[6], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[6], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[6], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[6], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<RahuAspects> AddRahuAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new RahuAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[7], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[7], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[7], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[7], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[7], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[7], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[7], longtitude[6]);
            dbModel.Ketu = CalculateAspect(longtitude[7], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[7], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[7], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[7], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<KetuAspects> AdKKetuAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new KetuAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[8], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[8], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[8], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[8], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[8], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[8], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[8], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[8], longtitude[7]);
            dbModel.Uranus = CalculateAspect(longtitude[8], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[8], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[8], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<UranusAspects> AddUranusAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new UranusAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[9], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[9], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[9], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[9], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[9], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[9], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[9], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[9], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[9], longtitude[8]);
            dbModel.Neptune = CalculateAspect(longtitude[9], longtitude[10]);
            dbModel.Pluto = CalculateAspect(longtitude[9], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<NeptuneAspects> AddNeptuneAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new NeptuneAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[10], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[10], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[10], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[10], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[10], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[10], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[10], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[10], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[10], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[10], longtitude[9]);
            dbModel.Pluto = CalculateAspect(longtitude[10], longtitude[11]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<PlutoAspects> AddPlutoAspects(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            var dbModel = new PlutoAspects();

            // Longtitude in double
            double[] longtitude = new double[12];

            longtitude = GetPlantsLongtitude(timeZone, date, dateNext);

            // Calculate Aspects 
            dbModel.Sun = CalculateAspect(longtitude[11], longtitude[0]);
            dbModel.Moon = CalculateAspect(longtitude[11], longtitude[1]);
            dbModel.Mars = CalculateAspect(longtitude[11], longtitude[2]);
            dbModel.Mercury = CalculateAspect(longtitude[11], longtitude[3]);
            dbModel.Jupiter = CalculateAspect(longtitude[11], longtitude[4]);
            dbModel.Venus = CalculateAspect(longtitude[11], longtitude[5]);
            dbModel.Saturn = CalculateAspect(longtitude[11], longtitude[6]);
            dbModel.Rahu = CalculateAspect(longtitude[11], longtitude[7]);
            dbModel.Ketu = CalculateAspect(longtitude[11], longtitude[8]);
            dbModel.Uranus = CalculateAspect(longtitude[11], longtitude[9]);
            dbModel.Neptune = CalculateAspect(longtitude[11], longtitude[10]);

            return await Task.FromResult(dbModel);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    #endregion

    #region Private Methods

    private double[] GetPlantsLongtitude(DateTime timeZone, string date, string dateNext)
    {
        double[] longtitude = new double[12];

        List<double> SunDegree = new List<double>(_panchang.calSunDegree(timeZone, date, dateNext).Result);
        string sunDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(SunDegree[0]).ToString();
        longtitude[0] = _panchang.GetSignDegreeMinSecInto_Deg(sunDegreeInStr, (int)SunDegree[1]);

        List<double> MoonDegree = new List<double>(_panchang.calMoonDegree(timeZone, date, dateNext).Result);
        string moonDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(MoonDegree[0]).ToString();
        longtitude[1] = _panchang.GetSignDegreeMinSecInto_Deg(moonDegreeInStr, (int)MoonDegree[1]);

        List<double> MarsDegree = new List<double>(_panchang.calMarsDegree(timeZone, date, dateNext).Result);
        string marsDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(MarsDegree[0]).ToString();
        longtitude[2] = _panchang.GetSignDegreeMinSecInto_Deg(marsDegreeInStr, (int)MarsDegree[1]);

        List<double> MercuryDegree = new List<double>(_panchang.calMercuryDegree(timeZone, date, dateNext).Result);
        string mercuryDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(MercuryDegree[0]).ToString();
        longtitude[3] = _panchang.GetSignDegreeMinSecInto_Deg(mercuryDegreeInStr, (int)MercuryDegree[1]);

        List<double> JupiterDegree = new List<double>(_panchang.calJupiterDegree(timeZone, date, dateNext).Result);
        string jupiterDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(JupiterDegree[0]).ToString();
        longtitude[4] = _panchang.GetSignDegreeMinSecInto_Deg(jupiterDegreeInStr, (int)JupiterDegree[1]);

        List<double> VenusDegree = new List<double>(_panchang.calJupiterDegree(timeZone, date, dateNext).Result);
        string venusDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(VenusDegree[0]).ToString();
        longtitude[5] = _panchang.GetSignDegreeMinSecInto_Deg(venusDegreeInStr, (int)VenusDegree[1]);

        List<double> SaturnDegree = new List<double>(_panchang.calSaturnDegree(timeZone, date, dateNext).Result);
        string saturnDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(SaturnDegree[0]).ToString();
        longtitude[6] = _panchang.GetSignDegreeMinSecInto_Deg(saturnDegreeInStr, (int)SaturnDegree[1]);

        List<double> RahuDegree = new List<double>(_panchang.calRahuDegree(timeZone, date, dateNext).Result);
        string rahuDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(RahuDegree[0]).ToString();
        longtitude[7] = _panchang.GetSignDegreeMinSecInto_Deg(rahuDegreeInStr, (int)RahuDegree[1]);

        List<double> KetuDegree = new List<double>(_panchang.calKetuDegree(timeZone, date, dateNext).Result);
        string ketuDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(KetuDegree[0]).ToString();
        longtitude[8] = _panchang.GetSignDegreeMinSecInto_Deg(ketuDegreeInStr, (int)KetuDegree[1]);

        List<double> UranusDegree = new List<double>(_panchang.calUranusDegree(timeZone, date, dateNext).Result);
        string uranusDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(UranusDegree[0]).ToString();
        longtitude[9] = _panchang.GetSignDegreeMinSecInto_Deg(uranusDegreeInStr, (int)UranusDegree[1]);

        List<double> NeptuneDegree = new List<double>(_panchang.calNeptuneDegree(timeZone, date, dateNext).Result);
        string neptuneDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(NeptuneDegree[0]).ToString();
        longtitude[10] = _panchang.GetSignDegreeMinSecInto_Deg(neptuneDegreeInStr, (int)NeptuneDegree[1]);

        List<double> PlutoDegree = new List<double>(_panchang.calPlutoDegree(timeZone, date, dateNext).Result);
        string plutoDegreeInStr = _panchang.GetSec_IntoDegreeMinSec(PlutoDegree[0]).ToString();
        longtitude[11] = _panchang.GetSignDegreeMinSecInto_Deg(plutoDegreeInStr, (int)PlutoDegree[1]);

        return longtitude;
    }

    private string CalculateAspect(double plantA, double plantB)
    {
        double aspectDegree = 0;
        string result = "";
        List<PlantsAspects> plantsAspects = _context.Set<PlantsAspects>().Select(x => x).ToList();

        if (plantA <= plantB)
        {
            aspectDegree = plantB - plantA;
        }
        else if (plantA > plantB)
        {
            aspectDegree = plantA - plantB;
        }

        foreach (var dt in plantsAspects)
        {
            if (dt.StartDegree <= aspectDegree && aspectDegree <= dt.EndDegree)
            {
                result = dt.ShortForm + " - " + Math.Round(aspectDegree, 4);
                break;
            }
            else
            {
                result = "";
            }
        }

        return result;
    }

    #endregion
}