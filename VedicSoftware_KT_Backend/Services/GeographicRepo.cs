using AutoMapper;
using Innovative.SolarCalculator;

namespace VedicSoftware_KT_Backend;

public class GeographicRepo : IGeographicRepo
{
    #region Field
    private readonly ApplicationDbContext _context;
    private readonly IMapper _mapper;
    #endregion

    #region Ctor
    public GeographicRepo(ApplicationDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }
    #endregion

    #region Public Methods

    public virtual List<ReadGeographicDTO> GetAll()
    {
        var dbGeographic = _context.Set<Geographic>().ToList().Where(d => d.IsDelete == false);
        return _mapper.Map<List<ReadGeographicDTO>>(dbGeographic);
    }

    public virtual ReadGeographicDTO? GetById(Guid id)
    {
        var dbGeographic = _context.Set<Geographic>().Find(id);

        if (dbGeographic is null || dbGeographic.IsDelete is true)
            return null;

        return _mapper.Map<ReadGeographicDTO>(dbGeographic);
    }

    public virtual ReadGeographicDTO Add(AddGeographicDTO geographic)
    {
        var dbModel = _mapper.Map<Geographic>(geographic);

        dbModel.GeographicId = Guid.NewGuid();

        dbModel.Vara = dbModel.TimeZone.DayOfWeek.ToString();

        // Sunrise & Sunset equations
        TimeZoneInfo cst = TimeZoneInfo.Utc;
        SolarTimes solarTimes = new SolarTimes(dbModel.TimeZone, dbModel.Latitude, dbModel.Longitude);
        dbModel.Sunrise = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunrise, cst);
        dbModel.Sunset = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunset, cst);

        // Sunset Of NextDay equation
        var sunriseOfNextDay = dbModel.TimeZone.AddDays(1);
        SolarTimes solarTimesOfNextDay = new SolarTimes(sunriseOfNextDay, dbModel.Latitude, dbModel.Longitude);
        dbModel.SuriseOfNextDay = TimeZoneInfo.ConvertTimeFromUtc(solarTimesOfNextDay.Sunrise, cst);

        // Day Lenght equations
        var sunriseInSec = dbModel.Sunrise.TimeOfDay.TotalSeconds;
        var sunsetInSec = dbModel.Sunset.TimeOfDay.TotalSeconds;
        dbModel.DayLenght = ((int)sunsetInSec) - ((int)sunriseInSec);

        // Night Lenght equations
        var sunriseOfNextDayInSec = dbModel.SuriseOfNextDay.TimeOfDay.TotalSeconds;
        var sunsetTillMidnightInSec = 86400 - dbModel.Sunset.TimeOfDay.TotalSeconds;
        dbModel.NightLenght = ((int)sunsetTillMidnightInSec) + ((int)sunriseOfNextDayInSec);

        // Chaugadhiya , Hora & Rahu_Kaal save Datatbase
        dbModel.Chaugadhiya = AddChaugadhiya(dbModel.TimeZone).Result;
        dbModel.Hora = AddHora(dbModel.TimeZone).Result;
        dbModel.Rahu_Kaal = AddRahu_Kaal(dbModel.Sunrise,dbModel.Sunset).Result;

        _context.Add(dbModel);
        _context.SaveChanges();

        return _mapper.Map<ReadGeographicDTO>(dbModel);
    }

    public virtual bool Update(UpdateGeographicDTO geographic)
    {
        var dbModel = _context.Set<Geographic>().Find(geographic.GeographicId);

        if (dbModel is null || dbModel.IsDelete is true)
            return false;

        _mapper.Map(geographic, dbModel);

        geographic.Vara = geographic.TimeZone.DayOfWeek.ToString();

        // Sunrise & Sunset equations
        TimeZoneInfo cst = TimeZoneInfo.Utc;
        SolarTimes solarTimes = new SolarTimes(geographic.TimeZone, geographic.Latitude, geographic.Longitude);
        geographic.Sunrise = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunrise, cst);
        geographic.Sunset = TimeZoneInfo.ConvertTimeFromUtc(solarTimes.Sunset, cst);

        // Sunset Of NextDay equations
        var sunriseOfNextDay = geographic.TimeZone.AddDays(1);
        SolarTimes solarTimesOfNextDay = new SolarTimes(sunriseOfNextDay, geographic.Latitude, geographic.Longitude);
        geographic.SuriseOfNextDay = TimeZoneInfo.ConvertTimeFromUtc(solarTimesOfNextDay.Sunrise, cst);

        // Day Lenght equations
        var sunriseInSec = geographic.Sunrise.TimeOfDay.TotalSeconds;
        var sunsetInSec = geographic.Sunset.TimeOfDay.TotalSeconds;
        geographic.DayLenght = ((int)sunsetInSec) - ((int)sunriseInSec);

        // Night Lenght equations
        var sunriseOfNextDayInSec = geographic.SuriseOfNextDay.TimeOfDay.TotalSeconds;
        var sunsetTillMidnightInSec = 86400 - geographic.Sunset.TimeOfDay.TotalSeconds;
        geographic.NightLenght = ((int)sunsetTillMidnightInSec) + ((int)sunriseOfNextDayInSec);

        // Chaugadhiya , Hora & Rahu_Kaal save Datatbase
        geographic.Chaugadhiya = AddChaugadhiya(geographic.TimeZone).Result;
        geographic.Hora = AddHora(geographic.TimeZone).Result;
        geographic.Rahu_Kaal = AddRahu_Kaal(geographic.Sunrise, geographic.Sunset).Result;


        _context.Update(dbModel);
        _context.SaveChanges();

        return true;
    }

    public virtual void DeleteById(Guid id)
    {
        var dbGeographic = _context.Set<Geographic>().Find(id);

        if (dbGeographic is not null && dbGeographic.GeographicId == id)
            _context.Set<Geographic>().Remove(dbGeographic);

        _context.SaveChanges();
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
              //MONDAY     =>  Second part
              //SATURDAY   =>  Third part
              //FRIDAY     =>  Fourth part
              //WEDNESDAY  =>  Fifth part
              //THURSDAY   =>  Sixth part
              //TUESDAY    =>  Seventh part
              //SUNDAY     =>  Eighth part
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

    #endregion
}