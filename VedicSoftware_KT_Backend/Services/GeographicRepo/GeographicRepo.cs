using AutoMapper;
using Innovative.SolarCalculator;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Hosting;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Data;
using System.Reflection;
using System.Text.RegularExpressions;

namespace VedicSoftware_KT_Backend;

public class GeographicRepo : IGeographicRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    private readonly IPanchangRepo _panchangRepo;
    private readonly IPlantsAspectsRepo _plants;
    private readonly IMuhuratRepo _muhuratRepo;
    #endregion

    #region Ctor
    public GeographicRepo(ApplicationDbContext context, IPanchangRepo panchangRepo,
        IPlantsAspectsRepo plants, IMuhuratRepo muhuratRepo)
    {
        _context = context;
        _panchangRepo = panchangRepo;
        _plants = plants;
        _muhuratRepo = muhuratRepo;
    }
    #endregion

    #region Public Methods

    public virtual async Task<Geographic> Add(AddGeographicDTO geographic)
    {
        var dbModel = new Geographic();

        #region Date, Time, Longitude, Latitude, TimeZone, Place & DateLightSaving
        dbModel.Date = geographic.DateTime.ToShortDateString();
        dbModel.Time = geographic.DateTime.ToLongTimeString();
        dbModel.Longitude = geographic.Longitude;
        dbModel.Latitude = geographic.Latitude;
        dbModel.Timezone = geographic.Timezone;
        dbModel.Place = geographic.Place;
        dbModel.DateLightSaving = geographic.DateLightSaving;
        #endregion

        #region Dates in String
        string date = geographic.DateTime.ToUniversalTime().ToString("dd/MM/yyyy");
        string dateNext = geographic.DateTime.ToUniversalTime().AddDays(1).ToString("dd/MM/yyyy");
        #endregion

        #region Sunrise & Sunset equations
        TimeZoneInfo cst = TimeZoneInfo.Utc;
        SolarTimes solarTimes = new SolarTimes(geographic.DateTime.ToUniversalTime(), dbModel.Latitude, dbModel.Longitude);
        dbModel.Sunrise = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunrise, cst).AddMinutes(dbModel.Timezone);
        dbModel.Sunset = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunset, cst).AddMinutes(dbModel.Timezone);
        #endregion

        #region Sunset Of NextDay equation
        DateTime sunriseOfNextDay = geographic.DateTime.AddDays(1).ToUniversalTime();
        SolarTimes solarTimesOfNextDay = new SolarTimes(sunriseOfNextDay, dbModel.Latitude, dbModel.Longitude);
        dbModel.SuriseOfNextDay = TimeZoneInfo.ConvertTimeFromUtc(solarTimesOfNextDay.Sunrise, cst).ToUniversalTime().AddMinutes(dbModel.Timezone);
        #endregion

        #region Day Lenght
        double sunriseInSec = dbModel.Sunrise.ToUniversalTime().TimeOfDay.TotalSeconds;
        double sunsetInSec = dbModel.Sunset.ToUniversalTime().TimeOfDay.TotalSeconds;
        dbModel.DayLenght = ((int)sunsetInSec) - ((int)sunriseInSec);
        #endregion

        #region Night Lenght
        double sunriseOfNextDayInSec = dbModel.SuriseOfNextDay.ToUniversalTime().TimeOfDay.TotalSeconds;
        double sunsetTillMidnightInSec = 86400 - dbModel.Sunset.ToUniversalTime().TimeOfDay.TotalSeconds;
        dbModel.NightLenght = ((int)sunsetTillMidnightInSec) + ((int)sunriseOfNextDayInSec);
        #endregion

        #region Sun & Moon (Degree, Sign, Longtitude & Nakratsha)
        // Sun Equations        
        List<string> Sun = new List<string>(SignAndDegree(geographic.SunSignAndDegree));
        dbModel.SunDegree = Sun[0];
        dbModel.SunSign = AddSign(int.Parse(Sun[1]));
        dbModel.SunLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(dbModel.SunDegree, int.Parse(Sun[1]));
        var sunNakratsha = AddNakshatra(dbModel.SunDegree, dbModel.SunSign);
        dbModel.SunNakratsha = sunNakratsha[0];

        // Moon Equations
        List<string> Moon = new List<string>(SignAndDegree(geographic.MoonSignAndDegree));
        dbModel.MoonDegree = Moon[0];
        dbModel.MoonSign = AddSign(int.Parse(Moon[1]));
        dbModel.MoonLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(dbModel.MoonDegree, int.Parse(Moon[1]));
        var moonNakshatra = AddNakshatra(dbModel.MoonDegree, dbModel.MoonSign);
        dbModel.MoonNakshatra = moonNakshatra[0];
        #endregion

        #region Panchak, Vara, Month, Ritu, Chandrabala, Tarabala & Vedic Ayana
        dbModel.Panchak = AddPanchak(moonNakshatra[1]);
        dbModel.Vara = geographic.DateTime.DayOfWeek.ToString();
        dbModel.Month = AddMonth(geographic.DateTime);
        dbModel.Ritu = AddRitu(geographic.DateTime);
        dbModel.Chandrabala = AddChandrabala(dbModel.MoonSign);
        dbModel.Tarabala = AddTarabala(moonNakshatra[1]);
        dbModel.Vedic_Ayana = AddVedic_Ayana(int.Parse(Sun[1]));
        #endregion

        #region Chaugadhiya, Hora , Rahu Kaal & Abhijeet Muhurat
        dbModel.Chaugadhiya = AddChaugadhiya(dbModel.Sunrise.ToUniversalTime());
        dbModel.ChaugadhiyaTime = AddChaugadhiyaTime(dbModel.Sunrise, dbModel.Sunset, dbModel.DayLenght, dbModel.NightLenght);
        dbModel.Hora = AddHora(geographic.DateTime.ToUniversalTime());
        dbModel.HoraTime = AddHoraTime(dbModel.Sunrise, dbModel.Sunset, dbModel.DayLenght, dbModel.NightLenght);
        dbModel.Rahu_Kaal = AddRahu_Kaal(dbModel.Sunrise.ToUniversalTime(), dbModel.Sunset.ToUniversalTime());
        dbModel.Abhijeet_Muhurat = AddAbhijeet_Muhurat(dbModel.Sunrise, sunriseInSec, sunsetInSec);
        #endregion      

        #region Yoga, Tithi & Karan
        dbModel.Yoga = AddYoga(dbModel.Sunrise.ToUniversalTime(), dbModel.SunLongitude, dbModel.MoonLongitude);

        List<string> TithiAndKaranList = new List<string>(AddTithiAndKaran(dbModel.Sunrise.ToUniversalTime(), dbModel.SunLongitude, dbModel.MoonLongitude));
        dbModel.Karan = TithiAndKaranList.GetRange(0, 2);
        dbModel.Tithi = TithiAndKaranList[2];
        dbModel.Current_Karan = TithiAndKaranList[4];
        #endregion

        #region Muhurat Properties
        dbModel.Muhurat = _muhuratRepo.GetMuhurat(moonNakshatra[1], TithiAndKaranList[3], dbModel.Vara, dbModel.Yoga, TithiAndKaranList[0], TithiAndKaranList[1]);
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

        #region TaraChakraTable & GhatakData
        dbModel.TaraChakra = GetTaraChakraSequence(dbModel.MoonNakshatra);
        dbModel.GhatakData = GetGhatakData(dbModel.MoonSign);
        #endregion

        return await Task.FromResult(dbModel);
    }

    #endregion

    #region Private Method

    static string[] AddChaugadhiya(DateTime Time)
    {
        string[] planetDay = new string[7] { "AMRIT", "KAAL", "SHUBH", "ROG", "UDVEG", "CHAL", "LABH" };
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

        string[] planetNight = new string[7] { "AMRIT", "CHAL", "ROG", "KAAL", "LABH", "UDVEG", "SHUBH" };
        Dictionary<string, int> dicOfDays_night = new Dictionary<string, int>()
            {
                {"monday",0 },
                {"tuesday",3 },
                {"wednesday",5 },
                {"thursday",0 },
                {"friday", 2 },
                {"saturday",4 },
                {"sunday",6 },
            };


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

    static string[] AddChaugadhiyaTime(DateTime sunrise, DateTime sunset, double dayLenght, double nightLength)
    {
        int today = sunrise.Day;
        double dayDiff = dayLenght / 8;
        double nightDiff = nightLength / 8;

        string[] chaugadhiya = new string[16];

        for (int i = 0; i < 8; i++)
        {
            chaugadhiya[i] = sunrise.ToLongTimeString() + " to " + sunrise.AddSeconds(dayDiff).ToLongTimeString();
            sunrise = sunrise.AddSeconds(dayDiff);
        }

        for (int i = 8; i < 16; i++)
        {
            DateTime endTime = sunset.AddSeconds(nightDiff);

            if (today == endTime.Day)
            {
                chaugadhiya[i] = sunset.ToLongTimeString() + " to " + endTime.ToLongTimeString();
            }
            else if (today != endTime.Day)
            {
                chaugadhiya[i] = sunset.ToLongTimeString() + " to " + endTime.ToLongTimeString() +
                    " at day: " + endTime.ToShortDateString();
            }

            sunset = endTime;
        }

        return chaugadhiya;
    }

    static string[] AddHora(DateTime Time)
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

    static string[] AddHoraTime(DateTime sunrise, DateTime sunset, double dayLenght, double nightLength)
    {
        int today = sunrise.Day;
        double dayDiff = dayLenght / 12;
        double nightDiff = nightLength / 12;

        string[] hora = new string[24];

        for (int i = 0; i < 12; i++)
        {
            hora[i] = sunrise.ToLongTimeString() + " to " + sunrise.AddSeconds(dayDiff).ToLongTimeString();
            sunrise = sunrise.AddSeconds(dayDiff);
        }

        for (int i = 12; i < 24; i++)
        {
            DateTime endTime = sunset.AddSeconds(nightDiff);

            if (today == endTime.Day)
            {
                hora[i] = sunset.ToLongTimeString() + " to " + endTime.ToLongTimeString();
            }
            else if (today != endTime.Day)
            {
                hora[i] = sunset.ToLongTimeString() + " to " + endTime.ToLongTimeString() +
                    " at day: " + endTime.ToShortDateString();
            }

            sunset = endTime;
        }

        return hora;
    }

    static DateTime[] AddRahu_Kaal(DateTime sunrise, DateTime sunset)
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
            rahuKaal[0] = sunrise.Add(start);

        rahuKaal[1] = sunrise.Add(end);

        return rahuKaal;
    }

    static string[] SignAndDegree(string signAndDegree)
    {
        string[] result = new string[2];

        // Use Regex for more robust parsing, handling potential variations
        Match match = Regex.Match(signAndDegree, @"(\d+)s-(.+)");

        if (match.Success)
        {
            string sign = match.Groups[1].Value;
            string degree = match.Groups[2].Value;

            result[1] = sign;
            result[0] = degree;
        }

        return result;
    }

    static string AddSign(int signNo)
    {
        Dictionary<int, string> zodiacDic = new Dictionary<int, string>()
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
        string signName = zodiacDic[(signNo)];
        return signName;
    }

    string[] AddNakshatra(string degree, string sign)
    {
        string[] nakshtra = new string[2];
        var DegreeInSec = _panchangRepo.GetDegreeMinSecInto_Sec(degree);

        List<AvakhadaChakra> dtb = _context.Set<AvakhadaChakra>().Where(x => x.ZodiacSign.Contains(sign)).Select(x => x).ToList();
        foreach (var dt in dtb)
        {
            if ((_panchangRepo.GetDegreeMinSecInto_Sec(dt.StartDegree) <= DegreeInSec) &&
                (DegreeInSec <= _panchangRepo.GetDegreeMinSecInto_Sec(dt.EndDegree)))
            {
                nakshtra[0] = dt.NakshatraNameToBeDisplayed;
                nakshtra[1] = dt.ConstellationNakshatra;
                break;
            }
        }
        return nakshtra;
    }

    static string AddYoga(DateTime sunrise, double sunLongitude, double moonLongitude)
    {
        string yoga = "";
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
            nithyaYoga -= 27;

        double yogaIndex = Math.Round(nithyaYoga);
        yoga = yogaDic[Convert.ToInt32(yogaIndex)];
        return yoga;
    }

    static string[] AddTithiAndKaran(DateTime sunrise, double sunLongitude, double moonLongitude)
    {
        string[] result = new string[5];
        string tithiresult = "", karan_first = "", karan_second = "";
        int tithiIndex = 0;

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
            {1,"Kinstughna" },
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

        int tithi_index = Convert.ToInt32(Math.Ceiling(tithiFormula));
        double current_Karan = tithi_index - tithiFormula;

        // If tithi_index equal 30 or more => - 29
        if (tithi_index >= 30)
        {
            tithiIndex = tithi_index - 29;
            tithiresult = tithiDic[tithiIndex];
            karan_first = karanFDic[tithiIndex];
        }
        else
        {
            tithiIndex = tithi_index;
            tithiresult = tithiDic[tithiIndex];
            karan_first = karanFDic[tithiIndex];
        }

        karan_second = karanSDic[tithi_index];

        if(current_Karan >= 0.5)
            result[4] = karan_first;
        else
            result[4] = karan_second;

        result[0] = karan_first;
        result[1] = karan_second;
        result[2] = tithiresult;
        result[3] = tithiIndex.ToString();

        return result;
    }

    static DateTime[] AddAbhijeet_Muhurat(DateTime sunrise, double sunriseInSec, double sunsetInSec)
    {
        DateTime[] result = new DateTime[2];

        double middle = (sunsetInSec - sunriseInSec) / 2;

        // 24 mins => 1440 secs
        result[0] = sunrise.AddSeconds(middle - 1440);
        result[1] = sunrise.AddSeconds(middle + 1440);

        return result;
    }

    string AddPanchak(string moonNakshatra)
    {
        string panchak = "";
        string[] nakshatra = { "Dhanishtha", "Sata Bhishaj", "P Bhadrapada", "U Bhadrapada", "Revati" };

        if (nakshatra.Contains(moonNakshatra))
            panchak = "YES";
        else
            panchak = "NO";

        return panchak;
    }

    string AddMonth(DateTime dateTime)
    {
        string month = "";
        int year = dateTime.Year;
        DateOnly date = DateOnly.FromDateTime(dateTime);

        List<HinduMonths> dtb = _context.Set<HinduMonths>().Where(x => x.YEAR == year).ToList();
        foreach (var dt in dtb)
        {
            if (dt.StartDate <= date && date <= dt.EndDate)
            {
                month = dt.HinduMonth;
                break;
            }
        }
        return month;
    }

    string AddRitu(DateTime dateTime)
    {
        string ritu = "";
        int year = dateTime.Year;
        DateOnly date = DateOnly.FromDateTime(dateTime);

        List<HinduSeason> dtb = _context.Set<HinduSeason>().Where(x => x.YEAR == year).ToList();
        foreach (var dt in dtb)
        {
            if (dt.StartDate <= date && date <= dt.EndDate)
            {
                ritu = dt.HinduSeasons;
                break;
            }
        }
        return ritu;
    }

    string AddChandrabala(string moonSign)
    {
        string chandrabala = "";
        var sign = _context.Set<Chandrabala>().Where(x => x.MoonZodiacSign.Contains(moonSign)).Select(x => x.ChandrabalaSign).FirstOrDefault();
        return chandrabala = sign;
    }

    string AddTarabala(string moonNakratsha)
    {
        string tarabala = "";
        var nakratsha = _context.Set<Tarabala>().Where(x => x.MoonNakshatra.Contains(moonNakratsha)).Select(x => x.TarabalaNakshatra).FirstOrDefault();
        return tarabala = nakratsha;
    }

    static string AddVedic_Ayana(double sunSign)
    {
        if (sunSign >= 3 && sunSign <= 8)
            return "Dakshinayan";
        else
            return "Uttarayan";
    }

    static TaraChakra GetTaraChakraSequence(string moonNakshatra)
    {
        List<string> result = new List<string>();

        Dictionary<string, int> taraChakra = new Dictionary<string, int>()
        {
            {"Ashwini", 1},
            {"Bharani" , 2},
            {"Krittika" , 3},
            {"Rohini" , 4},
            {"Mrigasira" , 5},
            {"Ardra" , 6},
            {"Punarvasu" , 7},
            {"Pushya" , 8},
            {"Ashlesha" , 9},
            {"Magha" , 10},
            {"P Phalguni" , 11},
            {"U Phalguni" , 12},
            {"Hasta" , 13},
            {"Chitra" , 14},
            {"Swati" , 15},
            {"Vishakha" , 16},
            {"Anuradha" , 17},
            {"Jyeshtha" , 18},
            {"Moola" , 19},
            {"P Asadha" , 20},
            {"U Asadha" , 21},
            {"Shravana" , 22},
            {"Dhanishtha" , 23},
            {"Sata Bhishaj" , 24},
            {"P Bhadrapada" , 25},
            {"U Bhadrapada" , 26},
            {"Revati" , 27}
        };

        string[] parts = moonNakshatra.Split('-');
        string nakshatra = parts[0].Trim(); // Trim to remove leading/trailing spaces

        if (taraChakra.ContainsKey(nakshatra))
        {
            int startIndex = taraChakra[nakshatra];
            int totalNakshatras = taraChakra.Count;

            // Use LINQ to get the keys in the correct order
            var orderedKeys = taraChakra.OrderBy(kvp => kvp.Value).Select(kvp => kvp.Key).ToList();

            for (int i = 0; i < totalNakshatras; i++)
            {
                int currentIndex = (startIndex + i - 1) % totalNakshatras;
                string currentKey = orderedKeys[currentIndex];
                int currentValue = taraChakra[currentKey];
                result.Add($"{currentValue}. {currentKey}"); // Format as "Value. Key"
            }
        }

        TaraChakra tara = new()
        {
            Janam = GetSubset(result, 0),
            Sampat = GetSubset(result, 1),
            Vipat = GetSubset(result, 2),
            Kshem = GetSubset(result, 3),
            Pratyari = GetSubset(result, 4),
            Sadhak = GetSubset(result, 5),
            Vadh = GetSubset(result, 6),
            Mitra = GetSubset(result, 7),
            Atimitra = GetSubset(result, 8)
        };

        return tara;
    }

    static IEnumerable<string> GetSubset(List<string> list, int startIndex)
    {
        for (int i = 0; i < 3; i++)
        {
            yield return list[startIndex + i * 9];
        }
    }

    static GhatakData GetGhatakData(string moonSign)
    {
        // Use a Dictionary to store the data, with Moon Sign at Birth as the key
        Dictionary<string, GhatakData> ghatakData = new Dictionary<string, GhatakData>()
        {
            {"Aries", new GhatakData { Moon = "Aries", Tithi = "Nanda (1,6,11)", Day = "Sun", Nakshatra = "Magha", Lagna = "Aries" }},
            {"Taurus", new GhatakData { Moon = "Virgo", Tithi = "Poorna (5,10,15)", Day = "Sat", Nakshatra = "Hasta", Lagna = "Taurus" }},
            {"Gemini", new GhatakData { Moon = "Aquarius", Tithi = "Bhadra (2,7,12)", Day = "Mon", Nakshatra = "Swati", Lagna = "Cancer" }},
            {"Cancer", new GhatakData { Moon = "Leo", Tithi = "Bhadra (2,7,12)", Day = "Wed", Nakshatra = "Anuradha", Lagna = "Libra" }},
            {"Leo", new GhatakData { Moon = "Capricorn", Tithi = "Jaya (3,8,13)", Day = "Sat", Nakshatra = "Mula", Lagna = "Capricorn" }},
            {"Virgo", new GhatakData { Moon = "Gemini", Tithi = "Poorna (5,10,15)", Day = "Sat", Nakshatra = "Shravana", Lagna = "Pisces" }},
            {"Libra", new GhatakData { Moon = "Sagittarius", Tithi = "Rikta (4,9,14)", Day = "Thu", Nakshatra = "Shatabhishak", Lagna = "Virgo" }},
            {"Scorpio", new GhatakData { Moon = "Taurus", Tithi = "Nanda (1,6,11)", Day = "Fri", Nakshatra = "Revati", Lagna = "Scorpio" }},
            {"Sagittarius", new GhatakData { Moon = "Pisces", Tithi = "Jaya (3,8,13)", Day = "Fri", Nakshatra = "Ashwini", Lagna = "Sagittarius" }},
            {"Capricorn", new GhatakData { Moon = "Leo", Tithi = "Rikta (4,9,14)", Day = "Tue", Nakshatra = "Rohini", Lagna = "Aquarius" }},
            {"Aquarius", new GhatakData { Moon = "Sagittarius", Tithi = "Jaya (3,8,13)", Day = "Thu", Nakshatra = "Ardra", Lagna = "Gemini" }},
            {"Pisces", new GhatakData { Moon = "Aquarius", Tithi = "Poorna (5,10,15)", Day = "Fri", Nakshatra = "Ashlesha", Lagna = "Leo" }}
        };

        ghatakData.TryGetValue(moonSign, out GhatakData data);

        //GhatakData result = new()
        //{
        //    Moon = data.Moon,
        //    Tithi = data.Tithi,
        //    Day = data.Day,
        //    Nakshatra = data.Nakshatra,
        //    Lagna = data.Lagna,
        //};

        GhatakData ghatak = data;

        return ghatak;
    }
    #endregion
}