using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VedicSoftware_KT_Backend;

public class Geographic
{
    public string Date { get; set; }
    public string Time { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int Timezone { get; set; }
    public string DateLightSaving { get; set; }
    public string Place { get; set; }

    public DateTime Sunrise { get; set; }
    public DateTime Sunset { get; set; }
    public DateTime SuriseOfNextDay { get; set; }
    public int DayLenght { get; set; } = 0;
    public int NightLenght { get; set; } = 0;
    public string SunDegree { get; set; }
    public string MoonDegree { get; set; }
    public string SunSign { get; set; }
    public string MoonSign { get; set; }
    public double SunLongitude { get; set; }
    public double MoonLongitude { get; set; }
    public string Vara { get; set; }
    public string Nakshatra { get; set; }
    public string Yoga { get; set; }
    //public DateTime YogaEndTime { get; set; }
    public string Tithi { get; set; }
    public IEnumerable<string> Karan { get; set; }

    //public DateTime TithiEndTime { get; set; }
    public IEnumerable<string> Chaugadhiya { get; set; }
    public IEnumerable<string> Hora { get; set; }
    public IEnumerable<DateTime> Rahu_Kaal { get; set; }

    #region Plants Aspects Tables
    public SunAspects SunAspects { get; set; }
    public MoonAspects MoonAspects { get; set; }
    public MarsAspects MarsAspects { get; set; }
    public MercuryAspects MercuryAspects { get; set; }
    public JupiterAspects JupiterAspects { get; set; }
    public VenusAspects VenusAspects { get; set; }
    public SaturnAspects SaturnAspects { get; set; }
    public RahuAspects RahuAspects { get; set; }
    public KetuAspects KetuAspects { get; set; }
    public UranusAspects UranusAspects { get; set; }
    public NeptuneAspects NeptuneAspects { get; set; }
    public PlutoAspects PlutoAspects { get; set; }
    #endregion
}