using Microsoft.IdentityModel.Tokens;

namespace VedicSoftware_KT_Backend;

public class PanchangRepo : IPanchangRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    #endregion

    #region Ctor
    public PanchangRepo(ApplicationDbContext context)
    {
        _context = context;
    }
    #endregion

    #region Public Methods
    public async Task<Panchang> GetById(string id)
    {
        string date = id;

        if (id.Contains("%2F") is true)
            date = id.Replace("%2F","/");

        var dbPanchang = _context.Set<Panchang>().Where(d => d.Date.Contains(date)).FirstOrDefault();

        if (dbPanchang is null)
            return null;

        return await Task.FromResult(dbPanchang);
    }


    public async Task<List<double>> calSunDegree(DateTime timeZone, string date, string dateNext)
    {
        try
        {
            double degSun, signSun;
            string? reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            List<double> PosDegNext = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Sun).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Sun).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time).Result;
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
            string? reqTimeFrom = "", reqTimeTo = "";
            List<double> PosDeg = new List<double>();
            List<double> PosDegNext = new List<double>();
            double time = timeZone.TimeOfDay.TotalSeconds;

            reqTimeFrom = _context.Panchang.Where(p => p.Date.Contains(date)).Select(l => l.Moon).FirstOrDefault();
            reqTimeTo = _context.Panchang.Where(p => p.Date.Contains(dateNext)).Select(l => l.Moon).FirstOrDefault();
            PosDeg = GetPositionAndZodiac(reqTimeFrom, reqTimeTo, time).Result;
            degMoon = PosDeg[0];
            signMoon = PosDeg[1];
            return await Task.FromResult(PosDeg);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    public async Task<string> GetSec_IntoDegreeMinSec(double totalSecs)
    {
        double degree = Math.Truncate((totalSecs / 3600));
        double mins = Math.Truncate((totalSecs % 3600) / 60);
        double secs = Math.Truncate((totalSecs % 3600) % 60);
        string DMS = degree + ":" + mins + ":" + secs;
        return await Task.FromResult(DMS);
    }
    public async Task<string> GetMin_IntoDegreeMinSec(double totalMin)
    {
        double degree = Math.Truncate((totalMin / 60));
        double mins = Math.Truncate(totalMin % 60);
        double secs = Math.Truncate((totalMin % 60) % 60);
        string DMS = degree + ":" + mins + ":" + secs;
        return await Task.FromResult(DMS);
    }

    public async Task<double> GetDegreeMinSecInto_Min(String position)
    {
        String[] spilittedTime = position.Split(':');
        double degree = Convert.ToInt32(spilittedTime[0]);
        double mins = Convert.ToInt32(spilittedTime[1]);
        double totalMins = (degree * 60) + mins;
        return await Task.FromResult(totalMins);
    }

    public async Task<double> GetDegreeMinSecInto_Sec(String position)
    {
        String[] spilittedTime = position.Split(':');
        double degree = Convert.ToInt32(spilittedTime[0]);
        double mins = Convert.ToInt32(spilittedTime[1]);
        double secs = Convert.ToInt32(spilittedTime[2]);
        double totalSecs = (degree * 3600) + (mins * 60) + secs;
        return await Task.FromResult(totalSecs);
    }

    public async Task<double> GetSignDegreeMinSecInto_Deg(String position, double sign)
    {
        String[] spilittedTime = position.Split(':');
        sign -= 1;
        double degree = Convert.ToInt32(spilittedTime[0]);
        double mins = Convert.ToInt32(spilittedTime[1]);
        double secs = Convert.ToInt32(spilittedTime[2]);
        double totalDeg = (sign * 30) + degree + (mins / 60) + (secs / 3600);
        return await Task.FromResult(Math.Round(totalDeg, 4));
    }

    #endregion

    #region Private Methods
    private async Task<List<double>> GetPositionAndZodiac(string from, string to, double time)
    {
        try
        {
            string reqTimeFrom, reqTimeTo;
            double diffInTime = 0, diffInPos = 0;
            int signFrom = 0, signTo = 0;
            bool retrograde = false;

            //from = from.ToLower();
            //to = to.ToLower();
            signFrom = Convert.ToInt32(from.Substring(0, 2)) + 1;
            signTo = Convert.ToInt32(to.Substring(0, 2)) + 1;             
            int temp = signFrom, temp1 = 0, diffInsign = 0;

            reqTimeFrom = from.Substring(3);
            reqTimeTo = to.Substring(3);
                
            if (retrograde is false)
            {
                for (int i = 1; i < 12; i++)
                {
                    temp = temp + 1;
                    temp1 = (temp > 12) ? (temp - 12) : temp;
                    if (temp1 == signTo)
                    {
                        diffInsign = i;
                        break;
                    }
                }
            }
    
            //converting degree,min,secs into min;
            double dFrom = GetDegreeMinSecInto_Sec(reqTimeFrom).Result;
            double dTo = GetDegreeMinSecInto_Sec(reqTimeTo).Result;
    
            diffInPos = (diffInsign * 30 * 3600) + (dTo - dFrom);
            diffInTime = time - 19800; //converted 5:30 am into seconds
            double diffInPosperMin = Math.Round((diffInPos / 86400),4); //24*60*60=86400
            diffInTime =  diffInPosperMin* diffInTime;
            double totalRaInMin =  diffInTime + dFrom;

            //double aya = 0;
            //if (ayansha.Contains("-"))
            //{
            //    ayansha = ayansha.Substring(1);
            //    aya = utility.GetDegreeMinSecInto_Sec(ayansha) * (-1);
            //}
            //else
            //{
            //    aya = utility.GetDegreeMinSecInto_Sec(ayansha);
            //}
            //totalRaInMin = totalRaInMin + aya;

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

            //string positionOfPlanet = GetSec_IntoDegreeMinSec(totalRaInMin).Result;
            List<double> result = new List<double>
            {
                totalRaInMin,
                signFrom
            };
                return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }


        //double SecFrom = 0, SecTo = 0, signFromSec = 0, signToSec = 0,diffInSec = 0, timeInDelhiInSec = 0, diffTimeInSec = 0, 
        //    diffDegreeInDay= 0, diffInSecPerHr = 0, sunriseInSec = 0;
        //int signFrom = 0, signTo = 0, currentSign = 0;

        //// Convert string Sign to int
        //signFrom = Convert.ToInt32(reqTimeFrom.Substring(0, 2)) + 1;
        //signTo = Convert.ToInt32(reqTimeTo.Substring(0, 2)) + 1;

        //// Substring the degree:mins:secs of the reqTimeFrom & reqTimeTo
        //reqTimeFrom = reqTimeFrom.Substring(3);
        //reqTimeTo = reqTimeTo.Substring(3);

        ////converting degree,min,secs into Sec;
        //SecFrom = GetDegreeMinSecInto_Sec(reqTimeFrom).Result;
        //SecTo = GetDegreeMinSecInto_Sec(reqTimeTo).Result;

        //signFromSec = (signFrom - 1) * 30 * 3600;
        //signToSec = (signTo - 1) * 30 * 3600;

        //if (signFrom < signTo)
        //{
        //    diffInSec = SecTo + (108000 - SecFrom);
        //}
        //else
        //{
        //    diffInSec = SecTo - SecFrom;
        //}

        //diffInSecPerHr = Math.Round((diffInSec) / 24, 2);
        //sunriseInSec = Math.Round(sunrise.TimeOfDay.TotalSeconds, 2);

        //if (sunriseInSec > 21600)
        //{
        //    timeInDelhiInSec = Math.Round(sunriseInSec - 21600, 2);
        //    diffDegreeInDay = Math.Round((timeInDelhiInSec / 3600) * diffInSecPerHr, 2);
        //    diffTimeInSec = SecFrom + diffDegreeInDay ;
        //}
        //else
        //{
        //    timeInDelhiInSec = 64800 - sunriseInSec;
        //    diffDegreeInDay = Math.Round((timeInDelhiInSec / 3600) * diffInSecPerHr, 2);
        //    diffTimeInSec = SecFrom - diffDegreeInDay ;
        //}

        //if (diffTimeInSec > 108000)
        //{
        //    diffTimeInSec -= 108000;
        //    currentSign = signTo;
        //}
        //else
        //{
        //    currentSign = signFrom;
        //}

        //List<double> result = new List<double>
        //{
        //    diffTimeInSec,
        //    currentSign
        //};
        //return await Task.FromResult(result);

    }

    private async Task<Dictionary<string, string>> GetLat_LongInString(double latitude, double longitude)
    {
        string latitudeOfBirthCityD = latitude.ToString();
        string longitudeOfBirthCityD = longitude.ToString();

        if (latitudeOfBirthCityD.Contains("'")) latitudeOfBirthCityD = latitudeOfBirthCityD.Replace("'", ".");
        if (longitudeOfBirthCityD.Contains("'")) longitudeOfBirthCityD = longitudeOfBirthCityD.Replace("'", ".");


        if (!longitudeOfBirthCityD.Contains(".")) longitudeOfBirthCityD = longitudeOfBirthCityD + ".00";
        if (!latitudeOfBirthCityD.Contains(".")) latitudeOfBirthCityD = latitudeOfBirthCityD + ".00";

        if (latitude > 0)
        {
            double sec = latitude * 3600;

            double h =Math.Floor( (sec / 3600));

            double m =Math.Floor( (sec - (3600 * h)) / 60);

            double s = Math.Round((sec - (3600 * h) - (m * 60)),0);

            //for (int i = 0; i < m.Length; i++) d = d * 10;
            //double min =Math.Round((( Double.Parse(m) / d) * 60),0);
            latitudeOfBirthCityD = Math.Round(h,0).ToString() + ":" + Math.Round(m, 0).ToString() + ":"+ Math.Round(s, 0).ToString()+"N";
        }
        else
        {
            latitude = latitude * (-1);
            double sec = latitude * 3600;

            double h = Math.Floor((sec / 3600));

            double m = Math.Floor((sec - (3600 * h)) / 60);

            double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);

            //for (int i = 0; i < m.Length; i++) d = d * 10;
            //double min =Math.Round((( Double.Parse(m) / d) * 60),0);
            latitudeOfBirthCityD = Math.Round(h, 0).ToString() + ":" + Math.Round(m, 0).ToString() + ":" + Math.Round(s, 0).ToString() + "S";

            //latitudeOfBirthCityD = latitudeOfBirthCityD.Split(".")[0] + ":" + min.ToString() + ":00S";
        }
        //for longitude

        if (longitude > 0)
        {
            double sec = longitude * 3600;

            double h = Math.Floor(sec / 3600);

            double m = Math.Floor((sec - (3600 * h)) / 60);

            double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);
            /*string m = longitudeOfBirthCityD.Split(".")[1];
            int d = 1;
            for (int i = 0; i < m.Length; i++) d = d * 10;
            double min = Math.Round(((Double.Parse(m) / d) * 60), 0);*/
            longitudeOfBirthCityD = h.ToString() + ":" + m.ToString() +":"+s.ToString()+ "E";
        }
        else
        {
            longitude = longitude * (-1);
            double sec = longitude * 3600;

            double h = Math.Floor(sec / 3600);

            double m = Math.Floor((sec - (3600 * h)) / 60);

            double s = Math.Round((sec - (3600 * h) - (m * 60)), 0);
            /*string m = longitudeOfBirthCityD.Split(".")[1];
            int d = 1;
            for (int i = 0; i < m.Length; i++) d = d * 10;
            double min = Math.Round(((Double.Parse(m) / d) * 60), 0);*/
            longitudeOfBirthCityD = h.ToString() + ":" + m.ToString() + ":" + s.ToString() + "W";
        }
        Dictionary<string, string> lat_long = new Dictionary<string, string>
        {
            { "logitude_direction", longitudeOfBirthCityD.Substring(longitudeOfBirthCityD.Length - 1, 1) },
            { "latitude_direction", latitudeOfBirthCityD.Substring(latitudeOfBirthCityD.Length - 1, 1) },
            { "latitude_magnitude", latitudeOfBirthCityD.Remove(latitudeOfBirthCityD.Length - 1, 1) },
            { "longitude_magnitude", longitudeOfBirthCityD.Remove(longitudeOfBirthCityD.Length - 1, 1) },
            { "latitude", latitudeOfBirthCityD },
            { "longitude", longitudeOfBirthCityD }
        };


        return await Task.FromResult(lat_long);
    }

    #endregion
}
