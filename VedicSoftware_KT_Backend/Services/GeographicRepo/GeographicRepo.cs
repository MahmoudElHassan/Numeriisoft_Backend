using Innovative.SolarCalculator;
using System.Data;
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
        dbModel.Tarabala = AddTarabala(dbModel.MoonNakshatra);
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

        #region Yama
        dbModel.PanchPakshi = GetPanchPakshi(geographic.PanchPakshi, dbModel.MoonNakshatra, dbModel.Tithi);

        dbModel.Yama = GetYamaData(dbModel.PanchPakshi, dbModel.Vara, dbModel.Tithi, dbModel.Sunrise, dbModel.Sunset, dbModel.DayLenght, dbModel.NightLenght);
        #endregion


        return await Task.FromResult(dbModel);
    }


    public virtual async Task<AdditionalPanchang> AdditionalPanchang(AdditionalPanchangDTO panchangDTO)
    {
        var dbModel = new AdditionalPanchang();

        if (!string.IsNullOrEmpty(panchangDTO.MoonSign))
        {
            dbModel.Chandrabala = AddChandrabala(panchangDTO.MoonSign);
            dbModel.GhatakData = GetGhatakData(panchangDTO.MoonSign);
        }

        if (!string.IsNullOrEmpty(panchangDTO.MoonNakshatra))
        {
            dbModel.Tarabala = AddTarabala(panchangDTO.MoonNakshatra);
            dbModel.TaraChakra = GetTaraChakraSequence(panchangDTO.MoonNakshatra);
        }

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

        if (current_Karan >= 0.5)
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

    string AddVedic_Ayana(double sunSign)
    {
        if (sunSign >= 3 && sunSign <= 8)
            return "Dakshinayan";
        else
            return "Uttarayan";
    }



    #region Additional Panchang functions
    string AddChandrabala(string moonSign)
    {
        string chandrabala;
        var sign = _context.Set<Chandrabala>().Where(x => x.MoonZodiacSign.Contains(moonSign)).Select(x => x.ChandrabalaSign).FirstOrDefault();

        return chandrabala = sign;
    }

    GhatakData GetGhatakData(string moonSign)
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

        GhatakData ghatak = data;

        return ghatak;
    }

    string AddTarabala(string moonNakratsha)
    {
        string nakshatra, tarabala;
        string pattern = "^[a-zA-Z]+$";

        if (Regex.IsMatch(moonNakratsha, pattern))
        {
            nakshatra = moonNakratsha.Trim();
        }
        else
        {
            string[] parts = moonNakratsha.Split('-');
            nakshatra = parts[0].Trim(); // Trim to remove leading/trailing spaces
        }

        var result = _context.Set<Tarabala>().Where(x => x.MoonNakshatra.Contains(nakshatra)).Select(x => x.TarabalaNakshatra).FirstOrDefault();

        return tarabala = result;
    }

    TaraChakra GetTaraChakraSequence(string moonNakratsha)
    {
        string nakshatra;
        string pattern = "^[a-zA-Z]+$";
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

        if (Regex.IsMatch(moonNakratsha, pattern))
        {
            nakshatra = moonNakratsha.Trim();
        }
        else
        {
            string[] parts = moonNakratsha.Split('-');
            nakshatra = parts[0].Trim(); // Trim to remove leading/trailing spaces
        }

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
                result.Add($"{currentKey}"); // Format as "Value. Key"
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

    IEnumerable<string> GetSubset(List<string> list, int startIndex)
    {
        for (int i = 0; i < 3; i++)
        {
            yield return list[startIndex + i * 9];
        }
    }

    #endregion



    #region Yama functions
    string GetPanchPakshi(string panchPakshi, string moonNakshatra, string tithiIndex)
    {
        string tithi = "", nakshatra = "", pakshi = "";
        string pattern = "^[a-zA-Z]+$"; // ^ matches the beginning, $ matches the end, + means one or more

        var nakshatraPakshaDict = new Dictionary<string, Dictionary<string, string>>()
        {
            { "Ashwini", new Dictionary<string, string>
                {
                    { "Shukla", "Vulture" },
                    { "Krishna", "Peacock" }
                }
            },
            { "Bharani", new Dictionary<string, string>
                {
                    { "Shukla", "Vulture" },
                    { "Krishna", "Peacock" }
                }
            },
            { "Krittika", new Dictionary<string, string>
                {
                    { "Shukla", "Vulture" },
                    { "Krishna", "Peacock" }
                }
            },
            { "Rohini", new Dictionary<string, string>
                {
                    { "Shukla", "Vulture" },
                    { "Krishna", "Peacock" }
                }
            },
            { "Mrigasira", new Dictionary<string, string>
                {
                    { "Shukla", "Vulture" },
                    { "Krishna", "Peacock" }
                }
            },
            { "Ardra", new Dictionary<string, string>
                {
                    { "Shukla", "Owl" },
                    { "Krishna", "Cock" }
                }
            },
            { "Punarvasu", new Dictionary<string, string>
                {
                    { "Shukla", "Owl" },
                    { "Krishna", "Cock" }
                }
            },
            { "Pushya", new Dictionary<string, string>
                {
                    { "Shukla", "Owl" },
                    { "Krishna", "Cock" }
                }
            },
            { "Ashlesha", new Dictionary<string, string>
                {
                    { "Shukla", "Owl" },
                    { "Krishna", "Cock" }
                }
            },
            { "Magha", new Dictionary<string, string>
                {
                    { "Shukla", "Owl" },
                    { "Krishna", "Cock" }
                }
            },
            { "P Phalguni", new Dictionary<string, string>
                {
                    { "Shukla", "Owl" },
                    { "Krishna", "Cock" }
                }
            },
            { "U Phalguni", new Dictionary<string, string>
                {
                    { "Shukla", "Crow" },
                    { "Krishna", "Crow" }
                }
            },
            { "Hasta", new Dictionary<string, string>
                {
                    { "Shukla", "Crow" },
                    { "Krishna", "Crow" }
                }
            },
            { "Chitra", new Dictionary<string, string>
                {
                    { "Shukla", "Crow" },
                    { "Krishna", "Crow" }
                }
            },
            { "Swati", new Dictionary<string, string>
                {
                    { "Shukla", "Crow" },
                    { "Krishna", "Crow" }
                }
            },
            { "Vishakha", new Dictionary<string, string>
                {
                    { "Shukla", "Crow" },
                    { "Krishna", "Crow" }
                }
            },
            { "Anuradha", new Dictionary<string, string>
                {
                    { "Shukla", "Cock" },
                    { "Krishna", "Owl" }
                }
            },
            { "Jyeshtha", new Dictionary<string, string>
                {
                    { "Shukla", "Cock" },
                    { "Krishna", "Owl" }
                }
            },
            { "Moola", new Dictionary<string, string>
                {
                    { "Shukla", "Cock" },
                    { "Krishna", "Owl" }
                }
            },
            { "P Asadha", new Dictionary<string, string>
                {
                    { "Shukla", "Cock" },
                    { "Krishna", "Owl" }
                }
            },
            { "U Asadha", new Dictionary<string, string>
                {
                    { "Shukla", "Cock" },
                    { "Krishna", "Owl" }
                }
            },
            { "Shravana", new Dictionary<string, string>
                {
                    { "Shukla", "Peacock" },
                    { "Krishna", "Vulture" }
                }
            },
            { "Dhanishtha", new Dictionary<string, string>
                {
                    { "Shukla", "Peacock" },
                    { "Krishna", "Vulture" }
                }
            },
            { "Sata Bhishaj", new Dictionary<string, string>
                {
                    { "Shukla", "Peacock" },
                    { "Krishna", "Vulture" }
                }
            },
            { "P Bhadrapada", new Dictionary<string, string>
                {
                    { "Shukla", "Peacock" },
                    { "Krishna", "Vulture" }
                }
            },
            { "U Bhadrapada", new Dictionary<string, string>
                {
                    { "Shukla", "Peacock" },
                    { "Krishna", "Vulture" }
                }
            },
            { "Revati", new Dictionary<string, string>
                {
                    { "Shukla", "Peacock" },
                    { "Krishna", "Vulture" }
                }
            },
        };

        //if (string.IsNullOrEmpty(panchPakshi)) // Check for null or empty string first
        if (Regex.IsMatch(panchPakshi, pattern))
        {
            List<string> pakshis = new List<string> { "Vulture", "Owl", "Crow", "Cock", "Peacock" };

            // Case-insensitive comparison using LINQ Any and StringComparison.OrdinalIgnoreCase
            pakshi = pakshis.FirstOrDefault(pakshi => pakshi.Equals(panchPakshi, StringComparison.OrdinalIgnoreCase));

            return pakshi;
        }
        else
        {
            string[] tithiParts = tithiIndex.Split(' ');
            tithi = tithiParts[0]; // Trim to remove leading/trailing spaces

            string[] nakshatraParts = moonNakshatra.Split('-');
            nakshatra = nakshatraParts[0].Trim(); // Trim to remove leading/trailing spaces

            if (nakshatraPakshaDict.ContainsKey(nakshatra) &&
                nakshatraPakshaDict[nakshatra].ContainsKey(tithi))
            {
                pakshi = nakshatraPakshaDict[nakshatra][tithi];
                return pakshi;
            }
            else
            {
                return ("Invalid Nakshatra or Paksha.");
            }
        }
    }

    Yama GetYamaData(string targetPakshi, string vara, string tithi, DateTime sunrise, DateTime sunset, int dayLength, int nightLength)
    {
        string[] tithiParts = tithi.Split(' ');
        string paksha = tithiParts[0]; // Trim to remove leading/trailing spaces

        var yamaRecords = _context.Set<PANCHPAKSHI>().Where(x => x.day.Contains(vara) & x.Paksha.Contains(paksha)).Select(s => s).ToList();

        if (yamaRecords == null || yamaRecords.Count == 0)
            return null; // Or handle the case where no records are found

        List<string> pakshis = new List<string> { "Vulture", "Owl", "Crow", "Cock", "Peacock", };
        int targetIndex = pakshis.IndexOf(targetPakshi);

        if (targetIndex == -1)
            throw new ArgumentException("Invalid targetPakshi: " + targetPakshi);


        // Calculate Yama durations:
        int yamaDayDuration = dayLength / 5; // Use double for precision
        int yamaNightDuration = nightLength / 5;

        DateTime realSunrise = sunrise;
        DateTime realSunset = sunset;

        // Get Strong & Weak
        var birdData = GetPakshaPatchi();

        // Get Friends & Enemies 
        List<string> relation = new List<string>();
        List<string> bird = new List<string>();
        foreach (var outerKvp in _relationData)
        {
            if (outerKvp.Key.Bird.Contains(targetPakshi) && outerKvp.Key.Paksha.Contains(paksha))
            {
                var result = outerKvp.Value.Select(x => x).ToList();
                for (int i = 0; i < result.Count(); i++)
                {
                    for (int j = 0; j < result[i].Value.Count(); j++)
                    {
                        relation.Add(result[i].Key);
                        bird.Add(result[i].Value[j]);
                    }
                }
            }
        }

        // 1. Pakshi Ordering (First Sort):
        List<string> orderedPakshis = new List<string>();
        orderedPakshis.Add(targetPakshi);
        for (int i = targetIndex + 1; i < pakshis.Count; i++) { orderedPakshis.Add(pakshis[i]); }
        for (int i = 0; i < targetIndex; i++) { orderedPakshis.Add(pakshis[i]); }


        // 2. Yama Ordering (Second Sort):
        List<PANCHPAKSHI> sortedRecords = new List<PANCHPAKSHI>();

        foreach (var yamaGroup in yamaRecords.GroupBy(r => r.YAMA))
        {
            List<PANCHPAKSHI> pakshiOrderedGroup = yamaGroup
                .OrderBy(record => orderedPakshis.IndexOf(record.BirdName))
                .ToList();

            List<int> yamaOrderIndices = GetYamaOrderIndexies(paksha, yamaGroup.Key);

            List<PANCHPAKSHI> yamaOrderedGroup = new List<PANCHPAKSHI>();
            foreach (int index in yamaOrderIndices)
            {
                if (index >= 0 && index < pakshiOrderedGroup.Count)
                {
                    yamaOrderedGroup.Add(pakshiOrderedGroup[index]);
                }
            }

            sortedRecords.AddRange(yamaOrderedGroup);
        }

        Yama yamaData = new Yama();

        DateTime currentTime;

        foreach (var yamaGroup in sortedRecords.GroupBy(r => r.YAMA))
        {
            YamaData currentYamaData = yamaData.GetYamaData(yamaGroup.Key);

            if (currentYamaData != null)
            {
                List<string> pakshiList = new List<string>();
                List<string> activitiesList = new List<string>();
                List<string> fromDates = new List<string>();
                List<string> toDates = new List<string>();
                List<string> relationship = new List<string>();
                List<string> panchPakshi = new List<string>();
                List<string> impact = new List<string>();
                List<string> description = new List<string>();

                if (yamaGroup.Key >= 1 && yamaGroup.Key <= 5)
                {
                    currentTime = sunrise; // Start time for day yamas
                    sunrise = sunrise.AddSeconds(yamaDayDuration);
                }
                else
                {
                    currentTime = sunset; // Start time for night yamas
                    sunset = sunset.AddSeconds(yamaNightDuration);
                }


                foreach (var record in yamaGroup)
                {
                    pakshiList.Add(record.BirdName);
                    activitiesList.Add(record.Activities);

                    string time;
                    if (currentTime < realSunset)
                    {
                        time = "Day";
                        fromDates.Add(currentTime.ToShortTimeString());

                        currentTime = CalculateYamaTime(realSunset, paksha, time, yamaDayDuration, yamaNightDuration, currentTime, record);

                        toDates.Add(currentTime.ToShortTimeString());

                        panchPakshi.Add(GetFinal(vara, paksha, time, record.BirdName));
                    }
                    else
                    {
                        time = "Night";

                        if (currentTime.Day == realSunset.Day)
                        {
                            fromDates.Add(currentTime.ToShortTimeString());

                            currentTime = CalculateYamaTime(realSunset, paksha, time, yamaDayDuration, yamaNightDuration, currentTime, record);

                            toDates.Add(currentTime.ToShortTimeString());
                        }
                        else
                        {
                            fromDates.Add(currentTime.ToShortTimeString() + " at day: " + currentTime.ToShortDateString());

                            currentTime = CalculateYamaTime(realSunset, paksha, time, yamaDayDuration, yamaNightDuration, currentTime, record);

                            toDates.Add(currentTime.ToShortTimeString() + " at day: " + currentTime.ToShortDateString());
                        }

                        panchPakshi.Add(GetFinal(vara, paksha, time, record.BirdName));
                    }

                    if (bird.Contains(record.BirdName))
                    {
                        int index = bird.IndexOf(record.BirdName);
                        relationship.Add(relation[index]);
                    }
                    else
                    {
                        relationship.Add("Self");
                    }

                    if (_impactData.TryGetValue((relationship[relationship.Count - 1], record.Activities), out var result))
                    {
                        impact.Add(result.Final);
                        description.Add(result.Description);
                    }
                }

                currentYamaData.Pakshi = pakshiList;
                currentYamaData.Activities = activitiesList;
                currentYamaData.FromDate = fromDates;
                currentYamaData.ToDate = toDates;
                currentYamaData.Relationship = relationship;
                currentYamaData.PanchPakshi = panchPakshi;
                currentYamaData.Impact = impact;
                currentYamaData.Description = description;
            }
        }

        return yamaData;
    }

    static int GetPercentage(string paksha, string dayNight, string activity)
    {
        if (YamaPercentages.TryGetValue((paksha, dayNight, activity), out int percentage))
            return percentage;
        else
            // Handle key not found (return default, throw exception, or log)
            return 0;

    }

    static int CalculateTimePortion(int percentage, int period)
    {
        if (percentage < 0 || percentage > 100)
        {
            throw new ArgumentOutOfRangeException("Percentage must be between 0 and 100.");
        }

        if (period <= 0)
        {
            throw new ArgumentOutOfRangeException("Period must be a positive integer.");
        }

        // Calculate the portion of the period corresponding to the percentage.
        // Using Math.Round to round to the nearest whole number.
        int timePortion = (int)Math.Round((double)(percentage * period) / 100);

        return timePortion;
    }

    static DateTime CalculateYamaTime(DateTime sunset, string paksha, string time, int yamaDayDuration, int yamaNightDuration, DateTime currentTime, PANCHPAKSHI record)
    {
        int preceentage, yamaTime;
        if (currentTime < sunset)
        {
            preceentage = GetPercentage(paksha, time, record.Activities);
            yamaTime = CalculateTimePortion(preceentage, yamaDayDuration);
            currentTime = currentTime.AddSeconds(yamaTime); //Increment for the next Yama.
        }
        else
        {
            preceentage = GetPercentage(paksha, time, record.Activities);
            yamaTime = CalculateTimePortion(preceentage, yamaNightDuration);
            currentTime = currentTime.AddSeconds(yamaTime); //Increment for the next Yama.
        }

        return currentTime;
    }

    static List<int> GetYamaOrderIndexies(string paksha, int yama)
    {
        if (paksha == "Shukla")
        {
            switch (yama)
            {
                case 1: return new List<int> { 0, 1, 2, 3, 4 };
                case 2: return new List<int> { 1, 2, 3, 4, 0 };
                case 3: return new List<int> { 2, 3, 4, 0, 1 };
                case 4: return new List<int> { 3, 4, 0, 1, 2 };
                case 5: return new List<int> { 4, 0, 1, 2, 3 };
                case 6: return new List<int> { 0, 1, 2, 3, 4 };
                case 7: return new List<int> { 4, 0, 1, 2, 3 };
                case 8: return new List<int> { 3, 4, 0, 1, 2 };
                case 9: return new List<int> { 2, 3, 4, 0, 1 };
                case 10: return new List<int> { 1, 2, 3, 4, 0 };
                default: return new List<int>(); ;
            }
        }
        else if (paksha == "Krishna")
        {
            switch (yama)
            {
                case 1: return new List<int> { 0, 1, 2, 3, 4 };
                case 2: return new List<int> { 2, 3, 4, 0, 1 };
                case 3: return new List<int> { 4, 0, 1, 2, 3 };
                case 4: return new List<int> { 1, 2, 3, 4, 0 };
                case 5: return new List<int> { 3, 4, 0, 1, 2 };
                case 6: return new List<int> { 0, 1, 2, 3, 4 };
                case 7: return new List<int> { 4, 0, 1, 2, 3 };
                case 8: return new List<int> { 3, 4, 0, 1, 2 };
                case 9: return new List<int> { 2, 3, 4, 0, 1 };
                case 10: return new List<int> { 1, 2, 3, 4, 0 };
                default: return new List<int>(); ;
            }
        }
        else
        {
            return new List<int>();
        }
    }

    static List<int> GetYamaOrderIndexies2(string paksha, int yama)
    {
        if (paksha == "Shukla")
        {
            switch (yama)
            {
                case 1: return new List<int> { 0, 1, 2, 3, 4 };
                case 2: return new List<int> { 0, 2, 3, 4, 1 };
                case 3: return new List<int> { 0, 3, 4, 2, 1 };
                case 4: return new List<int> { 0, 4, 3, 1, 2 };
                case 5: return new List<int> { 0, 4, 1, 2, 3 };
                case 6: return new List<int> { 0, 1, 2, 3, 4 };
                case 7: return new List<int> { 0, 4, 1, 2, 3 };
                case 8: return new List<int> { 0, 4, 3, 1, 2 };
                case 9: return new List<int> { 0, 3, 4, 2, 1 };
                case 10: return new List<int> { 0, 2, 3, 4, 1 };
                default: return new List<int>(); ;
            }
        }
        else if (paksha == "Krishna")
        {
            switch (yama)
            {
                case 1: return new List<int> { 0, 1, 2, 3, 4 };
                case 2: return new List<int> { 0, 3, 4, 2, 1 };
                case 3: return new List<int> { 0, 4, 1, 2, 3 };
                case 4: return new List<int> { 0, 2, 3, 4, 1 };
                case 5: return new List<int> { 0, 4, 3, 1, 2 };
                case 6: return new List<int> { 0, 1, 2, 3, 4 };
                case 7: return new List<int> { 0, 4, 1, 2, 3 };
                case 8: return new List<int> { 0, 4, 3, 1, 2 };
                case 9: return new List<int> { 0, 3, 4, 2, 1 };
                case 10: return new List<int> { 0, 2, 3, 4, 1 };
                default: return new List<int>(); ;
            }
        }
        else
        {
            return new List<int>();
        }
    }

    string GetFinal(string vara, string paksha, string time, string birdName)
    {
        string result = "";
        var birdData = GetPakshaPatchi();

        if (birdData.TryGetValue((vara, paksha, time), out var birds)) // Reusing 'birds' variable
        {
            if (birds.RulingBird == birdName)
                result ="Strong";
            else if (birds.WeakBird == birdName)
                result = "Weak";
            else
                result = "";
        }

        return result;
    }

    static Dictionary<(string Paksha, string DayNight, string Activity), int> YamaPercentages { get; } = new Dictionary<(string Paksha, string DayNight, string Activity), int>()
    {
        { ("Shukla", "Day", "Dying"), 8 },
        { ("Shukla", "Day", "Sleeping"), 13 },
        { ("Shukla", "Day", "Walking"), 25 },
        { ("Shukla", "Day", "Eating"), 21 },
        { ("Shukla", "Day", "Ruling"), 33 },
        { ("Shukla", "Night", "Dying"), 25 },
        { ("Shukla", "Night", "Sleeping"), 17 },
        { ("Shukla", "Night", "Walking"), 21 },
        { ("Shukla", "Night", "Eating"), 21 },
        { ("Shukla", "Night", "Ruling"), 17 },
        { ("Krishna", "Day", "Dying"), 21 },
        { ("Krishna", "Day", "Sleeping"), 8 },
        { ("Krishna", "Day", "Walking"), 25 },
        { ("Krishna", "Day", "Eating"), 33 },
        { ("Krishna", "Day", "Ruling"), 13 },
        { ("Krishna", "Night", "Dying"), 17 },
        { ("Krishna", "Night", "Sleeping"), 13 },
        { ("Krishna", "Night", "Walking"), 29 },
        { ("Krishna", "Night", "Eating"), 29 },
        { ("Krishna", "Night", "Ruling"), 13 }
    };

    static Dictionary<(string Day, string Paksha, string Time), (string RulingBird, string WeakBird)> GetPakshaPatchi()
    {
        return new Dictionary<(string Day, string Paksha, string Time), (string RulingBird, string WeakBird)>
        {
            { ("Sunday", "Shukla", "Day"), ("Vulture", "Owl") },
            { ("Sunday", "Shukla", "Night"), ("Crow", "Owl") },
            { ("Sunday", "Krishna", "Day"), ("Cock", "Crow") },
            { ("Sunday", "Krishna", "Night"), ("Vulture", "Crow") },
            { ("Monday", "Shukla", "Day"), ("Owl", "Crow") },
            { ("Monday", "Shukla", "Night"), ("Cock", "Crow") },
            { ("Monday", "Krishna", "Day"), ("Peacock", "Owl") },
            { ("Monday", "Krishna", "Night"), ("Cock", "Owl") },
            { ("Tuesday", "Shukla", "Day"), ("Vulture", "Cock") },
            { ("Tuesday", "Shukla", "Night"), ("Crow", "Cock") },
            { ("Tuesday", "Krishna", "Day"), ("Cock", "Vulture") },
            { ("Tuesday", "Krishna", "Night"), ("Vulture", "Vulture") },
            { ("Wednesday", "Shukla", "Day"), ("Owl", "Peacock") },
            { ("Wednesday", "Shukla", "Night"), ("Cock", "Peacock") },
            { ("Wednesday", "Krishna", "Day"), ("Crow", "Peacock") },
            { ("Wednesday", "Krishna", "Night"), ("Owl", "Peacock") },
            { ("Thursday", "Shukla", "Day"), ("Crow", "Vulture") },
            { ("Thursday", "Shukla", "Night"), ("Peacock", "Vulture") },
            { ("Thursday", "Krishna", "Day"), ("Owl", "Cock") },
            { ("Thursday", "Krishna", "Night"), ("Crow", "Cock") },
            { ("Friday", "Shukla", "Day"), ("Cock", "Owl") },
            { ("Friday", "Shukla", "Night"), ("Vulture", "Owl") },
            { ("Friday", "Krishna", "Day"), ("Vulture", "Peacock") },
            { ("Friday", "Krishna", "Night"), ("Peacock", "Peacock") },
            { ("Saturday", "Shukla", "Day"), ("Peacock", "Vulture") },
            { ("Saturday", "Shukla", "Night"), ("Owl", "Vulture") },
            { ("Saturday", "Krishna", "Day"), ("Peacock", "Cock") },
            { ("Saturday", "Krishna", "Night"), ("Cock", "Cock") }
        };
    }

    static readonly Dictionary<(string Bird, string Paksha), Dictionary<string, List<string>>> _relationData = new()
        {
            { ("Vulture", "Shukla"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Peacock", "Owl" } },
                { "Enemy", new List<string> { "Crow", "Cock" } }
            }},
            { ("Owl", "Shukla"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Vulture", "Crow" } },
                { "Enemy", new List<string> { "Cock", "Peacock" } }
            }},
            { ("Crow", "Shukla"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Owl", "Cock" } },
                { "Enemy", new List<string> { "Vulture", "Peacock" } }
            }},
            { ("Cock", "Shukla"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Owl", "Peacock" } },
                { "Enemy", new List<string> { "Vulture", "Owl" } }
            }},
            { ("Peacock", "Shukla"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Vulture", "Cock" } },
                { "Enemy", new List<string> { "Owl", "Crow" } }
            }},
            { ("Vulture", "Krishna"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Peacock", "Crow" } },
                { "Enemy", new List<string> { "Owl", "Cock" } }
            }},
            { ("Owl", "Krishna"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Cock", "Crow" } },
                { "Enemy", new List<string> { "Vulture", "Peacock" } }
            }},
            { ("Crow", "Krishna"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Owl", "Vulture" } },
                { "Enemy", new List<string> { "Peacock", "Cock" } }
            }},
            { ("Cock", "Krishna"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Peacock", "Owl" } },
                { "Enemy", new List<string> { "Crow", "Vulture" } }
            }},
            { ("Peacock", "Krishna"), new Dictionary<string, List<string>> {
                { "Friends", new List<string> { "Vulture", "Cock" } },
                { "Enemy", new List<string> { "Owl", "Crow" } }
            }}
        };

    static readonly Dictionary<(string Relation, string Activite), (string Final, string Description)> _impactData = new()
    {
        { ("Self", "Ruling"), ("Very good (Succed)", "Best for Important action") },
        { ("Self", "Eating"), ("Good (Energize)", "Great for preparation and gaining strength") },
        { ("Self", "Walking"), ("Average (Action)", "Ideal for routine work") },
        { ("Self", "Sleeping"), ("Bad (Relax)", "A time to rest and recharge") },
        { ("Self", "Dying"), ("Very bad (Caution)", "Best for introspection and regeneration") },

        { ("Friends", "Ruling"), ("Good (Energize)", "Great for preparation and gaining strength") },
        { ("Friends", "Eating"), ("Average (Action)", "Ideal for routine work") },
        { ("Friends", "Walking"), ("Average (Action)", "Ideal for routine work") },
        { ("Friends", "Sleeping"), ("Bad (Relax)", "A time to rest and recharge") },
        { ("Friends", "Dying"), ("Very bad (Caution)", "Best for introspection and regeneration") },

        { ("Enemy", "Ruling"), ("Average (Action)", "Ideal for routine work") },
        { ("Enemy", "Eating"), ("Bad (Relax)", "A time to rest and recharge") },
        { ("Enemy", "Walking"), ("Bad (Relax)", "A time to rest and recharge") },
        { ("Enemy", "Sleeping"), ("Bad (Relax)", "A time to rest and recharge") },
        { ("Enemy", "Dying"), ("Very bad (Caution)", "Best for introspection and regeneration") }
    };

    #endregion


    #endregion
}