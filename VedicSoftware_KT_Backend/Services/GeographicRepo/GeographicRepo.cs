using AutoMapper;
using Innovative.SolarCalculator;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Data;
using System.Linq;
using System.Numerics;

namespace VedicSoftware_KT_Backend;

public class GeographicRepo : IGeographicRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    private readonly IPanchangRepo _panchangRepo;
    private readonly IPlantsAspectsRepo _plants;
    #endregion

    #region Ctor
    public GeographicRepo(ApplicationDbContext context, IPanchangRepo panchangRepo,
        IPlantsAspectsRepo plants)
    {
        _context = context;
        _panchangRepo = panchangRepo;
        _plants = plants;
    }
    #endregion

    #region Public Methods

    public virtual async Task<Geographic> Add(AddGeographicDTO geographic)
    {
        var dbModel = new Geographic();

        #region Date, Time, Longitude, Latitude, TimeZone, Place & DateLightSaving
        dbModel.Date = geographic.DateTime.ToString("dd/MM/yyyy");
        dbModel.Time = geographic.DateTime.ToString("hh:mm:ss");
        dbModel.Longitude = geographic.Longitude;
        dbModel.Latitude = geographic.Latitude;
        dbModel.Timezone = geographic.Timezone;
        dbModel.Place = geographic.Place;
        dbModel.DateLightSaving = geographic.DateLightSaving;
        #endregion

        #region Dates in String
        string date = geographic.DateTime.ToUniversalTime().ToString("dd/MM/yyyy");
        string dateNext = geographic.DateTime.ToUniversalTime().AddDays(1).ToString("dd/MM/yyyy");
        //string dateNext2 = geographic.DateTime.ToUniversalTime().AddDays(2).ToString("dd/MM/yyyy");
        #endregion

        #region Sunrise & Sunset equations
        TimeZoneInfo cst = TimeZoneInfo.Utc;
        SolarTimes solarTimes = new SolarTimes(geographic.DateTime.ToUniversalTime(), dbModel.Latitude, dbModel.Longitude);
        dbModel.Sunrise = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunrise, cst).AddMinutes(dbModel.Timezone);
        dbModel.Sunset = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunset, cst).AddMinutes(dbModel.Timezone);
        #endregion

        #region Sunset Of NextDay equation
        var sunriseOfNextDay = geographic.DateTime.AddDays(1).ToUniversalTime();
        SolarTimes solarTimesOfNextDay = new SolarTimes(sunriseOfNextDay, dbModel.Latitude, dbModel.Longitude);
        dbModel.SuriseOfNextDay = TimeZoneInfo.ConvertTimeFromUtc(solarTimesOfNextDay.Sunrise, cst).ToUniversalTime().AddMinutes(dbModel.Timezone);
        #endregion

        #region Day Lenght
        var sunriseInSec = dbModel.Sunrise.ToUniversalTime().TimeOfDay.TotalSeconds;
        var sunsetInSec = dbModel.Sunset.ToUniversalTime().TimeOfDay.TotalSeconds;
        dbModel.DayLenght = ((int)sunsetInSec) - ((int)sunriseInSec);
        #endregion

        #region Night Lenght
        var sunriseOfNextDayInSec = dbModel.SuriseOfNextDay.ToUniversalTime().TimeOfDay.TotalSeconds;
        var sunsetTillMidnightInSec = 86400 - dbModel.Sunset.ToUniversalTime().TimeOfDay.TotalSeconds;
        dbModel.NightLenght = ((int)sunsetTillMidnightInSec) + ((int)sunriseOfNextDayInSec);
        #endregion

        #region Chaugadhiya , Hora , Rahu Kaal & Vara
        dbModel.Chaugadhiya = AddChaugadhiya(dbModel.Sunrise.ToUniversalTime());
        dbModel.Hora = AddHora(geographic.DateTime.ToUniversalTime());
        dbModel.Rahu_Kaal = AddRahu_Kaal(dbModel.Sunrise.ToUniversalTime(), dbModel.Sunset.ToUniversalTime());
        dbModel.Vara = geographic.DateTime.DayOfWeek.ToString();
        #endregion

        #region Sun & Moon (Degree, Sign & Longtitude)

        List<double> Sun = new List<double>(_panchangRepo.calSunDegree(geographic.DateTime.ToUniversalTime(), date, dateNext).Result);
        List<double> Moon = new List<double>(_panchangRepo.calMoonDegree(geographic.DateTime.ToUniversalTime(), date, dateNext).Result);

        //List<double> SunNext = new List<double>(_panchangRepo.calSunDegree(geographic.DateTime.ToUniversalTime(), dateNext, dateNext2).Result);
        //List<double> MoonNext = new List<double>(_panchangRepo.calMoonDegree(geographic.DateTime.ToUniversalTime(), dateNext, dateNext2).Result);

        dbModel.SunDegree = _panchangRepo.GetSec_IntoDegreeMinSec(Sun[0]).ToString();
        dbModel.MoonDegree = _panchangRepo.GetSec_IntoDegreeMinSec(Moon[0]).ToString();

        dbModel.SunSign = AddSign(Sun[1]);
        dbModel.MoonSign = AddSign(Moon[1]);

        dbModel.SunLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(dbModel.SunDegree, Sun[1]);
        dbModel.MoonLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(dbModel.MoonDegree, Moon[1]);

        #endregion

        #region Nakshatra , Yoga , Tithi & Karan

        dbModel.Nakshatra = AddNakshatra(dbModel.MoonDegree, dbModel.MoonSign);

        //var sunDegreeNext = _panchangRepo.GetSec_IntoDegreeMinSec(SunNext[0]).ToString();
        //var moonDegreeNext = _panchangRepo.GetSec_IntoDegreeMinSec(MoonNext[0]).ToString();

        //var sunLongitudeNext = _panchangRepo.GetSignDegreeMinSecInto_Deg(sunDegreeNext, SunNext[1]);
        //var moonLongitudeNext = _panchangRepo.GetSignDegreeMinSecInto_Deg(moonDegreeNext, MoonNext[1]);

        string[] yogaResult = AddYoga(dbModel.Sunrise.ToUniversalTime(), dbModel.SunLongitude, dbModel.MoonLongitude);

        dbModel.Yoga = yogaResult[0];

        //dbModel.YogaEndTime = Convert.ToDateTime(yogaResult[1]).AddMinutes(dbModel.Timezone);

        List<string> TithiAndKaranList = new List<string>(AddTithiAndKaran(dbModel.Sunrise.ToUniversalTime(), dbModel.SunLongitude, dbModel.MoonLongitude));

        dbModel.Karan = TithiAndKaranList.GetRange(0, 2);

        dbModel.Tithi = TithiAndKaranList[2];

        //dbModel.TithiEndTime = Convert.ToDateTime(TithiAndKaranList[3]).AddMinutes(dbModel.Timezone);
        #endregion

        #region Plants Aspects

        dbModel.SunAspects = _plants.AddSunAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.MoonAspects = _plants.AddMoonAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.MarsAspects = _plants.AddMarsAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.MercuryAspects = _plants.AddMercuryAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.JupiterAspects = _plants.AddJupiterAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.MoonAspects = _plants.AddMoonAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.VenusAspects = _plants.AddVenusAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.SaturnAspects = _plants.AddSaturnAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.RahuAspects = _plants.AddRahuAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.KetuAspects = _plants.AdKKetuAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.UranusAspects = _plants.AddUranusAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.NeptuneAspects = _plants.AddNeptuneAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;
        dbModel.PlutoAspects = _plants.AddPlutoAspects(geographic.DateTime.ToUniversalTime(), date, dateNext).Result;

        #endregion

        return await Task.FromResult(dbModel);
    }

    #endregion

    #region Private Method

    private static string[] AddChaugadhiya(DateTime Time)
    {
        Dictionary<string, int> dicOfDays_day = new Dictionary<string, int>()
            {
                {"monday",0 },
                {"tuesday",3 },
                {"wednesday",6 },
                {"thursday",2 },
                {"friday", 5 },
                {"saturday",1 },
                {"sunday",4 },
            };

        Dictionary<string, int> dicOfDays_night = new Dictionary<string, int>()
            {
                {"monday",5 },
                {"tuesday",1 },
                {"wednesday",4 },
                {"thursday",0 },
                {"friday", 3 },
                {"saturday",6 },
                {"sunday",2 },
            };

        string[] planetDay = new string[7] { "AMRIT", "KAAL", "SHUBH", "ROG", "UDVEG", "CHAL", "LABH" };
        string[] planetNight = new string[7] { "AMRIT", "CHAL", "ROG", "KAAL", "LABH", "UDVEG", "SHUBH" };

        var dayOfWeek = Time.DayOfWeek.ToString().ToLower();

        string[] chaugadhiya = new string[16];

        int startIndexDay = dicOfDays_day[dayOfWeek];

        if (dicOfDays_day.ContainsKey(dayOfWeek))
        {
            for (int i = 0; i < 8; i++)
            {
                chaugadhiya[i] = planetDay[startIndexDay];
                startIndexDay = (startIndexDay == 6) ? 0 : (startIndexDay + 1);
            }
        }

        int startIndexNight = dicOfDays_night[dayOfWeek];
        if (dicOfDays_night.ContainsKey(dayOfWeek))
        {
            for (int i = 8; i < 16; i++)
            {
                chaugadhiya[i] = planetNight[startIndexNight];
                startIndexNight = (startIndexNight == 6) ? 0 : (startIndexNight + 1);
            }
        }

        return chaugadhiya;
    }

    private static string[] AddHora(DateTime Time)
    {
        Dictionary<string, int> dicOfDays = new Dictionary<string, int>()
            {
                {"monday",3 },
                {"tuesday",6 },
                {"wednesday",2 },
                {"thursday",5 },
                {"friday",1 },
                {"saturday",4 },
                {"sunday",0 },
            };
        string[] planet = new string[7] { "Sun", "Venus", "Mercury", "Moon", "Saturn", "Jupiter", "Mars" };
        string[] hora = new string[24];

        var dayOfWeek = Time.DayOfWeek.ToString().ToLower();

        int startIndex = dicOfDays[dayOfWeek];

        if (dicOfDays.ContainsKey(dayOfWeek))
        {
            for (int i = 0; i < 24; i++)
            {
                hora[i] = planet[startIndex];
                startIndex = (startIndex == 6) ? 0 : (startIndex + 1);
            }
        }

        return hora;
    }

    private DateTime[] AddRahu_Kaal(DateTime sunrise, DateTime sunset)
    {
        Dictionary<string, int> dicOfDays = new Dictionary<string, int>()
            {
                {"monday", 1 },
                {"saturday", 2 },
                {"friday", 3 },
                {"wednesday", 4 },
                {"thursday", 5 },
                {"tuesday", 6 },
                {"sunday", 7 },
            };

        DateTime[] rahuKaal = new DateTime[2];

        var dayOfWeek = sunrise.DayOfWeek.ToString().ToLower();
        int startIndex = dicOfDays[dayOfWeek];

        var dayLength = sunset - sunrise;
        var part = dayLength / 8;

        var start = part * startIndex;
        var end = part * (startIndex + 1);

        if (dicOfDays.ContainsKey(dayOfWeek))
        {
            rahuKaal[0] = sunrise.Add(start);
            rahuKaal[1] = sunrise.Add(end);
        }

        return rahuKaal;
    }

    private static string AddSign(double signNo)
    {
        Dictionary<double, string> zodiacDic = new Dictionary<double, string>()
            {
                {0, "Aries"},
                {1 , "Taurus" },
                {2 , "Gemini" },
                {3 , "Cancer" },
                {4 , "Leo" },
                {5 , "Virgo" },
                {6 , "Libra" },
                {7 , "Scorpio" },
                {8 , "Sagittarius" },
                {9 , "Capricorn" },
                {10 , "Aquarius" },
                {11 , "Pisces" },
            };

        string signName = zodiacDic[(signNo - 1)];

        return signName;
    }

    private string AddNakshatra(string moonDegree, string moonSign)
    {
        string nakshtra = "";
        var moonDegInSec = _panchangRepo.GetDegreeMinSecInto_Sec(moonDegree);

        List<AvakhadaChakra> dtb = _context.Set<AvakhadaChakra>().Where(x => x.ZodiacSign.Contains(moonSign)).Select(x => x).ToList();
        foreach (var dt in dtb)
        {
            if ((_panchangRepo.GetDegreeMinSecInto_Sec(dt.StartDegree) < moonDegInSec) &&
                (moonDegInSec <= _panchangRepo.GetDegreeMinSecInto_Sec(dt.EndDegree)))
            {
                nakshtra = dt.NakshatraNameToBeDisplayed;
                break;
            }
        }
        return nakshtra;
    }

    private static string[] AddYoga(DateTime sunrise, double sunLongitude, double moonLongitude)
    {
        var yoga = new string[1];

        Dictionary<int, string> yogaDic = new Dictionary<int, string>()
        {
            {1,"VISHKAMBHA" },
            {2,"PRITI" },
            {3,"AYUSHMAN" },
            {4,"SAUBHAGYA" },
            {5,"SOBHANA" },
            {6,"ATIGANDA" },
            {7,"SUKARMA" },
            {8,"DHRITI" },
            {9,"SOOLA" },
            {10,"GANDA" },
            {11,"VRIDDHA" },
            {12,"DHRUVA" },
            {13,"VYAGATHA" },
            {14,"HARSHANA" },
            {15,"VAJRA" },
            {16,"SIDDHI" },
            {17,"VYATAPATA" },
            {18,"VARIYAN" },
            {19,"PARIGHA" },
            {20,"SIVA" },
            {21,"SIDDHA" },
            {22,"SADHYA" },
            {23,"SUBHA" },
            {24,"SUKLA" },
            {25,"BRAHMA" },
            {26,"INDRA" },
            {27,"VAIDHRITI" },
        };

        double nithyaYoga = (sunLongitude + moonLongitude) / (13 + (20 / 60));

        if (nithyaYoga > 27)
        {
            nithyaYoga -= 27;
        }

        double yogaIndex = Math.Ceiling(nithyaYoga);

        yoga[0] = yogaDic[Convert.ToInt32(yogaIndex)];

        return yoga;

        //double nithyaYogaNext = (sunLongitudeNext + moonLongitudeNext) / (13 + (20 / 60));

        //if (nithyaYogaNext > 27)
        //{
        //    nithyaYogaNext -= 27;
        //}

        //double dayInYoga = nithyaYogaNext - nithyaYoga;
        //double hourInYoga = dayInYoga / 24;

        //double yogaEnd = Math.Ceiling(nithyaYoga);

        //double yogaEndByHours = (yogaEnd - nithyaYoga) / hourInYoga;

        //double diffInTimeByHours = (sunrise.TimeOfDay.TotalMinutes + 330) / 60; //converted 5:30 am into hours

        //double UpTo = yogaEndByHours - diffInTimeByHours;

        //DateTime yogaUpTo = sunrise.AddHours(yogaEndByHours);

        //yoga[1] = yogaUpTo.ToString();
    }

    private static string[] AddTithiAndKaran(DateTime sunrise, double sunLongitude, double moonLongitude)
    {
        string[] result = new string[3];
        string tithiresult = "", karan_first = "", karan_second = "";

        Dictionary<int, string> tithiDic = new Dictionary<int, string>()
        {
            {1,"Shukla Paksha (Bright Fortnight) Pratipada" },
            {2,"Shukla Paksha (Bright Fortnight) Dwitiya" },
            {3,"Shukla Paksha (Bright Fortnight) Tritiya" },
            {4,"Shukla Paksha (Bright Fortnight) Chaturthi" },
            {5,"Shukla Paksha (Bright Fortnight) Panchami" },
            {6,"Shukla Paksha (Bright Fortnight) Shashthi" },
            {7,"Shukla Paksha (Bright Fortnight) Saptami" },
            {8,"Shukla Paksha (Bright Fortnight) Ashtami" },
            {9,"Shukla Paksha (Bright Fortnight) Navami" },
            {10,"Shukla Paksha (Bright Fortnight) Dashami" },
            {11,"Shukla Paksha (Bright Fortnight) Ekadashi" },
            {12,"Shukla Paksha (Bright Fortnight) Dwadashi" },
            {13,"Shukla Paksha (Bright Fortnight) Trayodashi" },
            {14,"Shukla Paksha (Bright Fortnight) Chaturdashi" },
            {15,"Shukla Paksha (Bright Fortnight) Poornima" },
            {16,"Krishna Paksha (Dark Fortnight) Pratipada" },
            {17,"Krishna Paksha (Dark Fortnight) Dwitiya" },
            {18,"Krishna Paksha (Dark Fortnight) Tritiya" },
            {19,"Krishna Paksha (Dark Fortnight) Chaturthi" },
            {20,"Krishna Paksha (Dark Fortnight) Panchami" },
            {21,"Krishna Paksha (Dark Fortnight) Shashthi" },
            {22,"Krishna Paksha (Dark Fortnight) Saptami" },
            {23,"Krishna Paksha (Dark Fortnight) Ashtami" },
            {24,"Krishna Paksha (Dark Fortnight) Navami" },
            {25,"Krishna Paksha (Dark Fortnight) Dashami" },
            {26,"Krishna Paksha (Dark Fortnight) Ekadashi" },
            {27,"Krishna Paksha (Dark Fortnight) Dwadashi" },
            {28,"Krishna Paksha (Dark Fortnight) Trayodashi" },
            {29,"Krishna Paksha (Dark Fortnight) Chaturdashi" },
            {30,"Krishna Paksha (Dark Fortnight) Amavasya" },
        };

        Dictionary<int, string> karanFDic = new Dictionary<int, string>()
        {
            {1,"Kimstughna" },
            {2,"Baalav" },
            {3,"Taitil" },
            {4,"Vanij" },
            {5,"Bav" },
            {6,"Kaulav" },
            {7,"Gar" },
            {8,"Vishti" },
            {9,"Baalav" },
            {10,"Taitil" },
            {11,"Vanij" },
            {12,"Bav" },
            {13,"Kaulav" },
            {14,"Gar" },
            {15,"Vishti" },
            {16,"Baalav" },
            {17,"Taitil" },
            {18,"Vanij" },
            {19,"Bav" },
            {20,"Kaulav" },
            {21,"Gar" },
            {22,"Vishti" },
            {23,"Baalav" },
            {24,"Taitil" },
            {25,"Vanij" },
            {26,"Bav" },
            {27,"Kaulav" },
            {28,"Gar" },
            {29,"Vishti" },
            {30,"Chatushpad" },
        };

        Dictionary<int, string> karanSDic = new Dictionary<int, string>()
        {
            {1,"Bav" },
            {2,"Kaulav" },
            {3,"Gar" },
            {4,"Vishti" },
            {5,"Baalav" },
            {6,"Taitil" },
            {7,"Vanij" },
            {8,"Bav" },
            {9,"Kaulav" },
            {10,"Gar" },
            {11,"Vishti" },
            {12,"Baalav" },
            {13,"Taitil" },
            {14,"Vanij" },
            {15,"Bav" },
            {16,"Kaulav" },
            {17,"Gar" },
            {18,"Vishti" },
            {19,"Baalav" },
            {20,"Taitil" },
            {21,"Vanij" },
            {22,"Bav" },
            {23,"Kaulav" },
            {24,"Gar" },
            {25,"Vishti" },
            {26,"Baalav" },
            {27,"Taitil" },
            {28,"Vanij" },
            {29,"Shakuni" },
            {30,"Nag" },
        };

        double tithiFormula = (moonLongitude - sunLongitude);

        // If result in Negative => add 360
        if (tithiFormula < 0)
        {
            tithiFormula = (tithiFormula + 360) / 12;
        }
        else
        {
            tithiFormula = tithiFormula / 12;
        }
        int tithi_index = Convert.ToInt32(Math.Ceiling(tithiFormula) + 1);
        tithiresult = tithiDic[tithi_index + 1];

        //double time = sunrise.TimeOfDay.TotalMinutes;
        //double timeleftbeforesunrise = 1 - (tithiFormula - Math.Ceiling(tithiFormula));
        //timeleftbeforesunrise = tithiFormula * timeleftbeforesunrise * 60;
        //timeleftbeforesunrise = time - timeleftbeforesunrise;
        //if (timeleftbeforesunrise < 0)
        //{
        //    karan_first = karanFDic[Convert.ToInt32(tithi_index)];
        //}
        //else
        //{
        //    karan_first = karanFDic[Convert.ToInt32(tithi_index)];
        //}

        karan_first = karanFDic[tithi_index];
        karan_second = karanSDic[tithi_index];

        result[0] = karan_first;
        result[1] = karan_second;
        result[2] = tithiresult;
        //result[3] = tithiUpTo.ToString();

        return result;
        // Tithi For Next Day
        //double tithiFormulaNextDay = (moonLongitudeNext - sunLongitudeNext);

        // If result in Negative => add 360
        //if (tithiFormulaNextDay < 0)
        //{
        //    tithiFormulaNextDay = (tithiFormulaNextDay + 360) / 12;
        //}
        //else
        //{
        //    tithiFormulaNextDay = tithiFormulaNextDay / 12;
        //}


        //double dayInTithi = tithiFormulaNextDay - tithiFormula;
        //double hourInTithi = dayInTithi / 24;
        //double tithiEndByHours = (tithi_index - tithiFormula) / hourInTithi;

        //double diffInTimeByHours = (sunrise.TimeOfDay.TotalMinutes + 330) / 60; //converted 5:30 am into hours

        //double UpTo = (tithiEndByHours - diffInTimeByHours);

        //DateTime tithiUpTo = sunrise.AddHours(UpTo);


    }

    public static string getDateAndTimeOfGivenPlace(DateTime date, double time, double timezone)
    {
        try
        {
            double totaloffset = (timezone - 330) * 60 * (-1);
            double birthtime = time;
            birthtime = birthtime + totaloffset;

            while (birthtime < 0)
            {
                birthtime = (24 * 3600) + birthtime;
                date = date.AddDays(-1);
            }
            while (birthtime > (24 * 3600))
            {
                birthtime = birthtime - (24 * 3600);
                date = date.AddDays(1);
            }

            string time_string = "" + Math.Truncate((birthtime / 3600)) + ":" + Math.Truncate((birthtime % 3600) / 60) + ":" + Math.Truncate((birthtime % 3600) % 60);

            string timeDetails = time_string.Trim();

            return timeDetails;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.StackTrace + " " + ex.Message);
        }
    }

    #endregion
}