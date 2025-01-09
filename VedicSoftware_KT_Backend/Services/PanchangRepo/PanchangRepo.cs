using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace VedicSoftware_KT_Backend;

public class PanchangRepo : IPanchangRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    public static PanchangRepo _panchang;

    #endregion

    #region Ctor
    public PanchangRepo(ApplicationDbContext context)
    {
        _panchang = this;
        _context = context;
    }
    #endregion

    #region Public Methods
    public async Task<PanchangDTO> GetById(string date)
    {
        try
        {
            PanchangDTO panchangDTO = new PanchangDTO();

            //string date = id;

            //if (id.Contains("%2F") is true)
            //    date = id.Replace("%2F", "/");

            var dbPanchang = _context.Set<Panchang>().Where(d => d.Date == date).FirstOrDefault();

            if (dbPanchang is null)
                return null;

            panchangDTO.date = dbPanchang.Date;
            panchangDTO.sun = dbPanchang.Sun;
            panchangDTO.moon = dbPanchang.Moon;
            panchangDTO.mars = dbPanchang.Mars;
            panchangDTO.marsDirection = dbPanchang.MarsDirection;
            panchangDTO.mercury = dbPanchang.Mercury;
            panchangDTO.mercDirection = dbPanchang.MercDirection;
            panchangDTO.jupiter = dbPanchang.Jupiter;
            panchangDTO.jupiterDirection = dbPanchang.JupiterDirection;
            panchangDTO.venus = dbPanchang.Venus;
            panchangDTO.venusDirection = dbPanchang.VenusDirection;
            panchangDTO.saturn = dbPanchang.Saturn;
            panchangDTO.saturnDirection = dbPanchang.SaturnDirection;
            panchangDTO.rahu = dbPanchang.Rahu;
            panchangDTO.rahuDirection = dbPanchang.RahuDirection;
            panchangDTO.ketu = dbPanchang.Ketu;
            panchangDTO.ketuDirection = dbPanchang.KetuDirection;
            panchangDTO.uranus = dbPanchang.Uranus;
            panchangDTO.neptune = dbPanchang.Neptune;
            panchangDTO.pluto = dbPanchang.Pluto;

            return await Task.FromResult(panchangDTO);
        }
        catch (Exception ex)
        {
            throw new NotImplementedException(ex.Message + " " + ex.StackTrace + " " + ex.Source);
        }
    }

    #region Plants Degrees

    public async Task<List<double>> calSunDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degSun, signSun;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Sun).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Sun).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degSun = PosDeg[0];
            signSun = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calMoonDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degMoon, signMoon;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Moon).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Moon).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degMoon = PosDeg[0];
            signMoon = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calMarsDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degMars, signMars;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Mars).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Mars).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degMars = PosDeg[0];
            signMars = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calMercuryDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degMercury, signMercury;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Mercury).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Mercury).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degMercury = PosDeg[0];
            signMercury = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calJupiterDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degJupiter, signJupiter;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Jupiter).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Jupiter).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degJupiter = PosDeg[0];
            signJupiter = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calVenusDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degVenus, signVenus;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Venus).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Venus).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degVenus = PosDeg[0];
            signVenus = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calSaturnDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degSaturn, signSaturn;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Saturn).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Saturn).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degSaturn = PosDeg[0];
            signSaturn = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calRahuDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degRahu, signRahu;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Rahu).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Rahu).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degRahu = PosDeg[0];
            signRahu = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calKetuDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degKetu, signKetu;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Ketu).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Ketu).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degKetu = PosDeg[0];
            signKetu = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calUranusDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degUranus, signUranus;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Uranus).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Uranus).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degUranus = PosDeg[0];
            signUranus = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calNeptuneDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degNeptune, signNeptune;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Neptune).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Neptune).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degNeptune = PosDeg[0];
            signNeptune = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<List<double>> calPlutoDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degPluto, signPluto;
            string reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Pluto).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Pluto).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time);
            degPluto = PosDeg[0];
            signPluto = PosDeg[1];

            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    #endregion

    #region Converting

    public string GetSec_IntoDegreeMinSec(double totalSecs)
    {
        double degree = Math.Truncate((totalSecs / 3600));
        double mins = Math.Truncate((totalSecs % 3600) / 60);
        double secs = Math.Truncate((totalSecs % 3600) % 60);
        string DMS = degree + ":" + mins + ":" + secs;
        return DMS;
    }
    public string GetMin_IntoDegreeMinSec(double totalMin)
    {
        double degree = Math.Truncate((totalMin / 60));
        double mins = Math.Truncate(totalMin % 60);
        double secs = Math.Truncate((totalMin % 60) % 60);
        string DMS = degree + ":" + mins + ":" + secs;
        return DMS;
    }

    public double GetDegreeMinSecInto_Min(String position)
    {
        String[] spilittedTime = position.Split(':');
        double degree = Convert.ToInt32(spilittedTime[0]);
        double mins = Convert.ToInt32(spilittedTime[1]);
        double totalMins = (degree * 60) + mins;
        return totalMins;
    }

    public double GetDegreeMinSecInto_Sec(String position)
    {
        String[] spilittedTime = position.Split(':');
        double degree = Convert.ToInt32(spilittedTime[0]);
        double mins = Convert.ToInt32(spilittedTime[1]);
        double secs = Convert.ToInt32(spilittedTime[2]);
        double totalSecs = (degree * 3600) + (mins * 60) + secs;
        return totalSecs;
    }

    public double GetSignDegreeMinSecInto_Deg(String position, double sign)
    {
        String[] spilittedTime = position.Split(':');
        sign -= 1;
        double degree = Convert.ToInt32(spilittedTime[0]);
        double mins = Convert.ToInt32(spilittedTime[1]);
        double secs = Convert.ToInt32(spilittedTime[2]);
        double totalDeg = (sign * 30) + degree + (mins / 60) + (secs / 3600);
        return Math.Round(totalDeg, 4);
    }

    #endregion

    #endregion

    #region Private Methods
    private static List<double> GetPositionAndZodiac(string from, string to, double time)
    {
        try
        {
            string reqTimeFrom, reqTimeTo;
            from = from.ToLower();
            to = to.ToLower();
            double diffInTime = 0, diffInPos = 0;
            int signFrom = 0, signTo = 0;
            signFrom = Convert.ToInt32(from.Substring(0, 2)) + 1;
            signTo = Convert.ToInt32(to.Substring(0, 2)) + 1;
            reqTimeFrom = from.Substring(3);
            reqTimeTo = to.Substring(3);
            int temp = signFrom, diffInsign = 0;

            //converting degree,min,secs into min;
            double dFrom = _panchang.GetDegreeMinSecInto_Sec(reqTimeFrom);
            double dTo = _panchang.GetDegreeMinSecInto_Sec(reqTimeTo);

            diffInPos = (diffInsign * 30 * 3600) + (dTo - dFrom);
            diffInTime = time - (19800); //converted 5:30 am into seconds
            double diffInPosperMin = Math.Round((diffInPos / 86400), 4); //24*60*60=86400
            diffInTime = diffInPosperMin * diffInTime;
            double totalRaInMin = diffInTime + dFrom;

            while (totalRaInMin < 0)
            {
                totalRaInMin = (30 * 60 * 60) + totalRaInMin;
                signFrom = signFrom - 1;
                if (signFrom == 0) signFrom = 12;
                if (signFrom > 12) signFrom = signFrom - 12;
            }
            if (totalRaInMin > (30 * 60 * 60))
            {
                totalRaInMin = totalRaInMin - (30 * 60 * 60);
                signFrom = signTo;
            }
            while (totalRaInMin >= (30 * 60 * 60))
            {
                totalRaInMin = totalRaInMin - (30 * 60 * 60);
                signFrom = signFrom + 1;
                if (signFrom == 0) signFrom = 12;
                if (signFrom > 12) signFrom = signFrom - 12;
            }

            List<double> result =
            [
                totalRaInMin,
                signFrom
            ];

            return result;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }

        //string reqTimeFrom, reqTimeTo;
        //double diffInTime = 0, diffInPos = 0;
        //int signFrom = 0, signTo = 0;

        //signFrom = Convert.ToInt32(from.Substring(0, 2)) + 1;
        //signTo = Convert.ToInt32(to.Substring(0, 2)) + 1;

        //reqTimeFrom = from.Substring(3);
        //reqTimeTo = to.Substring(3);

        ////converting degree,min,secs into min;
        //double dFrom = _panchang.GetDegreeMinSecInto_Sec(reqTimeFrom);
        //double dTo = _panchang.GetDegreeMinSecInto_Sec(reqTimeTo);

        //diffInPos = dTo - dFrom;
        //diffInTime = time - 19800; //converted 5:30 am into seconds
        //double diffInPosperMin = Math.Round((diffInPos / 86400), 4); //24*60*60=86400
        //diffInTime = diffInPosperMin * diffInTime;
        //double totalRaInMin = diffInTime + dFrom;


        //while (totalRaInMin < 0)
        //{
        //    totalRaInMin = (30 * 60 * 60) + totalRaInMin;
        //    signFrom = signFrom - 1;
        //    if (signFrom == 0) signFrom = 12;
        //    if (signFrom > 12) signFrom = signFrom - 12;
        //}
        //if (totalRaInMin > (30 * 60 * 60))
        //{
        //    totalRaInMin = totalRaInMin - (30 * 60 * 60);
        //    signFrom = signTo;
        //}
        //while (totalRaInMin >= (30 * 60 * 60))
        //{
        //    totalRaInMin = totalRaInMin - (30 * 60 * 60);
        //    signFrom = signFrom + 1;
        //    if (signFrom == 0) signFrom = 12;
        //    if (signFrom > 12) signFrom = signFrom - 12;
        //}
    }

    //private async Task<Dictionary<string, string>> GetLat_LongInString(double latitude, double longitude)
    //{
    //    string latitudeOfBirthCityD = latitude.ToString();
    //    string longitudeOfBirthCityD = longitude.ToString();

    //    if (latitudeOfBirthCityD.Contains("'")) latitudeOfBirthCityD = latitudeOfBirthCityD.Replace("'", ".");
    //    if (longitudeOfBirthCityD.Contains("'")) longitudeOfBirthCityD = longitudeOfBirthCityD.Replace("'", ".");


    //    if (!longitudeOfBirthCityD.Contains(".")) longitudeOfBirthCityD = longitudeOfBirthCityD + ".00";
    //    if (!latitudeOfBirthCityD.Contains(".")) latitudeOfBirthCityD = latitudeOfBirthCityD + ".00";

    //    if (latitude > 0)
    //    {
    //        double sec = latitude * 3600;

    //        double h = Math.Floor((sec / 3600));

    //        double m = Math.Floor((sec - (3600 * h)) / 60);

    //        double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);

    //        //for (int i = 0; i < m.Length; i++) d = d * 10;
    //        //double min =Math.Round((( Double.Parse(m) / d) * 60),0);
    //        latitudeOfBirthCityD = Math.Round(h, 0).ToString() + ":" + Math.Round(m, 0).ToString() + ":" + Math.Round(s, 0).ToString() + "N";
    //    }
    //    else
    //    {
    //        latitude = latitude * (-1);
    //        double sec = latitude * 3600;

    //        double h = Math.Floor((sec / 3600));

    //        double m = Math.Floor((sec - (3600 * h)) / 60);

    //        double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);

    //        //for (int i = 0; i < m.Length; i++) d = d * 10;
    //        //double min =Math.Round((( Double.Parse(m) / d) * 60),0);
    //        latitudeOfBirthCityD = Math.Round(h, 0).ToString() + ":" + Math.Round(m, 0).ToString() + ":" + Math.Round(s, 0).ToString() + "S";

    //        //latitudeOfBirthCityD = latitudeOfBirthCityD.Split(".")[0] + ":" + min.ToString() + ":00S";
    //    }
    //    //for longitude

    //    if (longitude > 0)
    //    {
    //        double sec = longitude * 3600;

    //        double h = Math.Floor(sec / 3600);

    //        double m = Math.Floor((sec - (3600 * h)) / 60);

    //        double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);
    //        /*string m = longitudeOfBirthCityD.Split(".")[1];
    //        int d = 1;
    //        for (int i = 0; i < m.Length; i++) d = d * 10;
    //        double min = Math.Round(((Double.Parse(m) / d) * 60), 0);*/
    //        longitudeOfBirthCityD = h.ToString() + ":" + m.ToString() + ":" + s.ToString() + "E";
    //    }
    //    else
    //    {
    //        longitude = longitude * (-1);
    //        double sec = longitude * 3600;

    //        double h = Math.Floor(sec / 3600);

    //        double m = Math.Floor((sec - (3600 * h)) / 60);

    //        double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);
    //        /*string m = longitudeOfBirthCityD.Split(".")[1];
    //        int d = 1;
    //        for (int i = 0; i < m.Length; i++) d = d * 10;
    //        double min = Math.Round(((Double.Parse(m) / d) * 60), 0);*/
    //        longitudeOfBirthCityD = h.ToString() + ":" + m.ToString() + ":" + s.ToString() + "W";
    //    }
    //    Dictionary<string, string> lat_long = new Dictionary<string, string>
    //    {
    //        { "logitude_direction", longitudeOfBirthCityD.Substring(longitudeOfBirthCityD.Length - 1, 1) },
    //        { "latitude_direction", latitudeOfBirthCityD.Substring(latitudeOfBirthCityD.Length - 1, 1) },
    //        { "latitude_magnitude", latitudeOfBirthCityD.Remove(latitudeOfBirthCityD.Length - 1, 1) },
    //        { "longitude_magnitude", longitudeOfBirthCityD.Remove(longitudeOfBirthCityD.Length - 1, 1) },
    //        { "latitude", latitudeOfBirthCityD },
    //        { "longitude", longitudeOfBirthCityD }
    //    };


    //    return await Task.FromResult(lat_long);
    //}

    #endregion
}