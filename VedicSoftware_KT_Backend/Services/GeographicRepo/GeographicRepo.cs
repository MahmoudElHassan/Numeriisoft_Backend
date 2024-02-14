using AutoMapper;
using Innovative.SolarCalculator;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.IdentityModel.Tokens;
using System;

namespace VedicSoftware_KT_Backend;

public class GeographicRepo : IGeographicRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    private readonly IPanchangRepo _panchangRepo;
    #endregion

    #region Ctor
    public GeographicRepo(ApplicationDbContext context, IMapper mapper, IPanchangRepo panchangRepo)
    {
        _context = context;
        _mapper = mapper;
        _panchangRepo = panchangRepo;
    }
    #endregion

    #region Public Methods

    public virtual async Task<List<ReadGeographicDTO>> GetAll()
    {
        var dbGeographic = _context.Set<Geographic>().ToList().Where(d => d.IsDelete == false);
        return await Task.FromResult(_mapper.Map<List<ReadGeographicDTO>>(dbGeographic));
    }

    public virtual async Task<ReadGeographicDTO> GetById(Guid id)
    {
        var dbGeographic = _context.Set<Geographic>().Find(id);

        if (dbGeographic is null || dbGeographic.IsDelete is true)
            return null;

        return await Task.FromResult(_mapper.Map<ReadGeographicDTO>(dbGeographic));
    }

    public virtual async Task<ReadGeographicDTO> Add(AddGeographicDTO geographic)
    {
        var dbModel = _mapper.Map<Geographic>(geographic);

        dbModel.GeographicId = Guid.NewGuid();

        #region Sunrise & Sunset equations & save in Database
        TimeZoneInfo cst = TimeZoneInfo.Utc;
        SolarTimes solarTimes = new SolarTimes(dbModel.TimeZone.ToUniversalTime(), dbModel.Latitude, dbModel.Longitude);
        dbModel.Sunrise = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunrise, cst).ToUniversalTime();
        dbModel.Sunset = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunset, cst).ToUniversalTime();
        #endregion

        #region Sunset Of NextDay equation & save in Database
        var sunriseOfNextDay = dbModel.TimeZone.AddDays(1).ToUniversalTime();
        SolarTimes solarTimesOfNextDay = new SolarTimes(sunriseOfNextDay, dbModel.Latitude, dbModel.Longitude);
        dbModel.SuriseOfNextDay = TimeZoneInfo.ConvertTimeFromUtc(solarTimesOfNextDay.Sunrise, cst);
        #endregion

        #region Day Lenght & save in Database
        var sunriseInSec = dbModel.Sunrise.ToUniversalTime().TimeOfDay.TotalSeconds;
        var sunsetInSec = dbModel.Sunset.ToUniversalTime().TimeOfDay.TotalSeconds;
        dbModel.DayLenght = ((int)sunsetInSec) - ((int)sunriseInSec);
        #endregion

        #region Night Lenght & save in Database
        var sunriseOfNextDayInSec = dbModel.SuriseOfNextDay.ToUniversalTime().TimeOfDay.TotalSeconds;
        var sunsetTillMidnightInSec = 86400 - dbModel.Sunset.ToUniversalTime().TimeOfDay.TotalSeconds;
        dbModel.NightLenght = ((int)sunsetTillMidnightInSec) + ((int)sunriseOfNextDayInSec);
        #endregion

        #region Chaugadhiya , Hora , Rahu Kaal & Vara save in Datatbase
        dbModel.Chaugadhiya = AddChaugadhiya(dbModel.TimeZone.ToUniversalTime()).Result;
        dbModel.Hora = AddHora(dbModel.TimeZone.ToUniversalTime()).Result;
        dbModel.Rahu_Kaal = AddRahu_Kaal(dbModel.Sunrise.ToUniversalTime(), dbModel.Sunset).Result;
        dbModel.Vara = dbModel.TimeZone.DayOfWeek.ToString();
        #endregion

        #region Sun & Moon save in Database
        var date = dbModel.TimeZone.ToUniversalTime().ToString("dd/MM/yyyy");
        var dateNext = dbModel.TimeZone.ToUniversalTime().AddDays(1).ToString("dd/MM/yyyy");
        var dateNext2 = dbModel.TimeZone.ToUniversalTime().AddDays(2).ToString("dd/MM/yyyy");

        List<double> Sun = new List<double>(_panchangRepo.calSunDegree(dbModel.TimeZone.ToUniversalTime(), date, dateNext).Result);
        List<double> Moon = new List<double>(_panchangRepo.calMoonDegree(dbModel.TimeZone.ToUniversalTime(), date, dateNext).Result);

        List<double> SunNext = new List<double>(_panchangRepo.calSunDegree(dbModel.TimeZone.ToUniversalTime(), dateNext, dateNext2).Result);
        List<double> MoonNext = new List<double>(_panchangRepo.calMoonDegree(dbModel.TimeZone.ToUniversalTime(), dateNext, dateNext2).Result);

        dbModel.SunDegree = _panchangRepo.GetSec_IntoDegreeMinSec(Sun[0]).Result.ToString();
        dbModel.MoonDegree = _panchangRepo.GetSec_IntoDegreeMinSec(Moon[0]).Result.ToString();

        dbModel.SunSign = AddSign(Sun[1]).Result;
        dbModel.MoonSign = AddSign(Moon[1]).Result;

        dbModel.SunLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(dbModel.SunDegree, Sun[1]).Result;
        dbModel.MoonLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(dbModel.MoonDegree, Moon[1]).Result;
        #endregion

        #region Yoga & TithiAndKaran save in Database
        var sunDegreeNext = _panchangRepo.GetSec_IntoDegreeMinSec(SunNext[0]).Result.ToString();
        var moonDegreeNext = _panchangRepo.GetSec_IntoDegreeMinSec(MoonNext[0]).Result.ToString();

        var sunLongitudeNext = _panchangRepo.GetSignDegreeMinSecInto_Deg(sunDegreeNext, SunNext[1]).Result;
        var moonLongitudeNext = _panchangRepo.GetSignDegreeMinSecInto_Deg(moonDegreeNext, MoonNext[1]).Result;

        string[] yogaResult = AddYoga(dbModel.Sunrise.ToUniversalTime(), dbModel.SunLongitude, dbModel.MoonLongitude, sunLongitudeNext, moonLongitudeNext).Result;

        dbModel.Yoga = yogaResult[0];

        dbModel.YogaEndTime = Convert.ToDateTime(yogaResult[1]).ToUniversalTime();

        List<string> TithiAndKaranList = new List<string>(AddTithiAndKaran(dbModel.Sunrise.ToUniversalTime(), dbModel.SunLongitude, dbModel.MoonLongitude, sunLongitudeNext, moonLongitudeNext).Result);

        dbModel.Karan = TithiAndKaranList.GetRange(0,2);

        dbModel.Tithi = TithiAndKaranList[2];

        dbModel.TithiEndTime = Convert.ToDateTime(TithiAndKaranList[3]).ToUniversalTime();
        #endregion

        _context.Add(dbModel);
        _context.SaveChanges();

        return await Task.FromResult(_mapper.Map<ReadGeographicDTO>(dbModel));
    }

    public virtual async Task<bool> Edit(UpdateGeographicDTO geographic)
    {
        var dbModel = _context.Set<Geographic>().Find(geographic.GeographicId);

        if (dbModel is null || dbModel.IsDelete is true)
            return false;

        #region Sunrise & Sunset equations save in Database
        TimeZoneInfo cst = TimeZoneInfo.Utc;
        SolarTimes solarTimes = new SolarTimes(geographic.TimeZone, geographic.Latitude, geographic.Longitude);
        geographic.Sunrise = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunrise, cst);
        geographic.Sunset = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunset, cst);
        #endregion

        #region Sunset Of NextDay equations save in Database
        var sunriseOfNextDay = geographic.TimeZone.AddDays(1);
        SolarTimes solarTimesOfNextDay = new SolarTimes(sunriseOfNextDay, geographic.Latitude, geographic.Longitude);
        geographic.SuriseOfNextDay = TimeZoneInfo.ConvertTimeFromUtc(solarTimesOfNextDay.Sunrise, cst);
        #endregion

        #region Day Lenght equations save in Database
        var sunriseInSec = geographic.Sunrise.TimeOfDay.TotalSeconds;
        var sunsetInSec = geographic.Sunset.TimeOfDay.TotalSeconds;
        geographic.DayLenght = ((int)sunsetInSec) - ((int)sunriseInSec);
        #endregion

        #region Night Lenght equations save in Database
        var sunriseOfNextDayInSec = geographic.SuriseOfNextDay.TimeOfDay.TotalSeconds;
        var sunsetTillMidnightInSec = 86400 - geographic.Sunset.TimeOfDay.TotalSeconds;
        geographic.NightLenght = ((int)sunsetTillMidnightInSec) + ((int)sunriseOfNextDayInSec);
        #endregion

        #region Chaugadhiya , Hora , Rahu_Kaal & Vara save in Datatbase
        geographic.Chaugadhiya = AddChaugadhiya(geographic.TimeZone).Result;
        geographic.Hora = AddHora(geographic.TimeZone).Result;
        geographic.Rahu_Kaal = AddRahu_Kaal(geographic.Sunrise, geographic.Sunset).Result;
        geographic.Vara = geographic.TimeZone.DayOfWeek.ToString();
        #endregion

        #region Sun & Moon save in Database
        var date = geographic.TimeZone.ToString("dd/MM/yyyy");
        var dateNext = geographic.TimeZone.AddDays(1).ToString("dd/MM/yyyy");
        var dateNext2 = geographic.TimeZone.AddDays(2).ToString("dd/MM/yyyy");

        List<double> Sun = new List<double>(_panchangRepo.calSunDegree(geographic.TimeZone, date, dateNext).Result);
        List<double> Moon = new List<double>(_panchangRepo.calMoonDegree(geographic.TimeZone, date, dateNext).Result);

        List<double> SunNext = new List<double>(_panchangRepo.calSunDegree(geographic.TimeZone, dateNext, dateNext2).Result);
        List<double> MoonNext = new List<double>(_panchangRepo.calMoonDegree(geographic.TimeZone, dateNext, dateNext2).Result);

        geographic.SunDegree = _panchangRepo.GetSec_IntoDegreeMinSec(Sun[0]).Result.ToString();
        geographic.MoonDegree = _panchangRepo.GetSec_IntoDegreeMinSec(Moon[0]).Result.ToString();

        geographic.SunSign = AddSign(Sun[1]).Result;
        geographic.MoonSign = AddSign(Moon[1]).Result;

        geographic.SunLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(geographic.SunDegree, Sun[1]).Result;
        geographic.MoonLongitude = _panchangRepo.GetSignDegreeMinSecInto_Deg(geographic.MoonDegree, Moon[1]).Result;
        #endregion

        #region Yoga & TithiAndKaran save in Database
        var sunDegreeNext = _panchangRepo.GetSec_IntoDegreeMinSec(SunNext[0]).Result.ToString();
        var moonDegreeNext = _panchangRepo.GetSec_IntoDegreeMinSec(MoonNext[0]).Result.ToString();

        var sunLongitudeNext = _panchangRepo.GetSignDegreeMinSecInto_Deg(sunDegreeNext, SunNext[1]).Result;
        var moonLongitudeNext = _panchangRepo.GetSignDegreeMinSecInto_Deg(moonDegreeNext, MoonNext[1]).Result;

        string[] yogaResult = AddYoga(geographic.Sunrise.ToUniversalTime(), geographic.SunLongitude, geographic.MoonLongitude, sunLongitudeNext, moonLongitudeNext).Result;

        geographic.Yoga = yogaResult[0];

        geographic.YogaEndTime = Convert.ToDateTime(yogaResult[1]).ToUniversalTime();

        List<string> TithiAndKaranList = new List<string>(AddTithiAndKaran(geographic.Sunrise.ToUniversalTime(), geographic.SunLongitude, geographic.MoonLongitude, sunLongitudeNext, moonLongitudeNext).Result);

        geographic.Karan = TithiAndKaranList.GetRange(0,2);

        geographic.Tithi = TithiAndKaranList[2];
            
        geographic.TithiEndTime = Convert.ToDateTime(TithiAndKaranList[3]).ToUniversalTime();
        #endregion

        _mapper.Map(geographic, dbModel);

        _context.Update(dbModel);
        _context.SaveChanges();

        return await Task.FromResult(true);
    }

    public virtual async void DeleteById(Guid id)
    {
        var dbGeographic = _context.Set<Geographic>().Find(id);

        if (dbGeographic is not null && dbGeographic.GeographicId == id)
            await Task.FromResult(_context.Set<Geographic>().Remove(dbGeographic));

        await Task.FromResult(_context.SaveChanges());
    }

    #endregion

    #region Private Method

    private async Task<string[]> AddChaugadhiya(DateTime Time)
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

        string[] planet = new string[7] { "AMRIT", "KAAL", "SHUBH", "ROG", "UDVEG", "CHAL", "LABH" };

        var dayOfWeek = Time.DayOfWeek.ToString().ToLower();

        string[] chaugadhiya = new string[16];

        int startIndexDay = dicOfDays_day[dayOfWeek];

        if (dicOfDays_day.ContainsKey(dayOfWeek))
        {
            for (int i = 0; i < 8; i++)
            {
                chaugadhiya[i] = planet[startIndexDay];
                startIndexDay = (startIndexDay == 6) ? 0 : (startIndexDay + 1);
            }
        }

        int startIndexNight = dicOfDays_night[dayOfWeek];
        if (dicOfDays_night.ContainsKey(dayOfWeek))
        {
            for (int i = 8; i < 16; i++)
            {
                chaugadhiya[i] = planet[startIndexNight];
                startIndexNight = (startIndexNight == 6) ? 0 : (startIndexNight + 1);
            }
        }

        return await Task.FromResult(chaugadhiya);
    }

    private async Task<string[]> AddHora(DateTime Time)
    {
        Dictionary<string, int> dicOfDays = new Dictionary<string, int>()
            {
                {"monday",0 },
                {"tuesday",1 },
                {"wednesday",2 },
                {"thursday",3 },
                {"friday",4 },
                {"saturday",5 },
                {"sunday",6 },
            };
        string[] planet = new string[7] { "Moon", "Mars", "Mercury", "Jupiter", "Venus", "Saturn", "Sun" };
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

        return await Task.FromResult(hora);
    }

    private async Task<DateTime[]> AddRahu_Kaal(DateTime sunrise,DateTime sunset)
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

        return await Task.FromResult(rahuKaal);
    }

    private async Task<string> AddSign(double signNo)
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

        return await Task.FromResult(signName);
    }

    private async Task<string[]> AddYoga(DateTime sunrise,double sunLongitude, double moonLongitude,double sunLongitudeNext,double moonLongitudeNext)
    {
        var yoga = new string[2];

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

        double nithyaYoga = (sunLongitude + moonLongitude) / ( 13 + (20 / 60));

        if (nithyaYoga > 27)
        {
            nithyaYoga -= 27;
        }

        double nithyaYogaNext = (sunLongitudeNext + moonLongitudeNext) / ( 13 + (20 / 60));

        if (nithyaYogaNext > 27)
        {
            nithyaYogaNext -= 27;
        }

        double dayInYoga = nithyaYogaNext - nithyaYoga;
        double hourInYoga = dayInYoga / 24;

        double yogaEnd = Math.Ceiling(nithyaYoga);

        double yogaEndByHours = (yogaEnd - nithyaYoga) / hourInYoga;

        double diffInTimeByHours = (sunrise.TimeOfDay.TotalMinutes - 330) / 60; //converted 5:30 am into hours

        double UpTo = yogaEndByHours - diffInTimeByHours;

        DateTime yogaUpTo = sunrise.AddHours(UpTo);

        yoga[0] = yogaDic[Convert.ToInt32(Math.Floor(nithyaYoga))];
        yoga[1] = yogaUpTo.ToString();

        return await Task.FromResult(yoga);
    }

    private async Task<string[]> AddTithiAndKaran(DateTime sunrise,double sunLongitude, double moonLongitude,double sunLongitudeNext,double moonLongitudeNext)
    {
        string[] result = new string[4];
        string tithiresult="", karan_first = "", karan_second="";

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

        // Tithi For Today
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

        // Tithi For Next Day
        double tithiFormulaNextDay = (moonLongitudeNext - sunLongitudeNext);

        // If result in Negative => add 360
        if (tithiFormulaNextDay < 0)
        {
            tithiFormulaNextDay = (tithiFormulaNextDay + 360) / 12;
        }
        else
        {
            tithiFormulaNextDay = tithiFormulaNextDay / 12;
        }


        double tithi_index = Math.Ceiling(tithiFormula);

        tithiresult = tithiDic[Convert.ToInt32(tithi_index)];

        double dayInTithi = tithiFormulaNextDay - tithiFormula;
        double hourInTithi = dayInTithi / 24;
        double tithiEndByHours = (tithi_index - tithiFormula) / hourInTithi;

        double diffInTimeByHours = (sunrise.TimeOfDay.TotalMinutes - 330) / 60; //converted 5:30 am into hours

        double UpTo = (tithiEndByHours - diffInTimeByHours) / 1.8;

        DateTime tithiUpTo = sunrise.AddHours(UpTo);


        double time = sunrise.TimeOfDay.TotalMinutes;
        double timeleftbeforesunrise = 1 - (tithiFormula - Math.Floor(tithiFormula));
        timeleftbeforesunrise = tithiFormula * timeleftbeforesunrise * 60;
        timeleftbeforesunrise= time - timeleftbeforesunrise;
        if (timeleftbeforesunrise < 0)
        {
            karan_first = karanFDic[Convert.ToInt32(tithi_index)];
        }
        else
        {
            karan_first = karanFDic[Convert.ToInt32(tithi_index + 1)];
        }
        karan_second = karanSDic[Convert.ToInt32(tithi_index)];

        result[0] = karan_first;
        result[1] = karan_second;
        result[2] = tithiresult;
        result[3] = tithiUpTo.ToString();

        return await Task.FromResult(result);
    }

    #endregion
}