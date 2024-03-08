namespace VedicSoftware_KT_Backend;

public interface IPlantsAspectsRepo
{
    Task<SunAspects> AddSunAspects(DateTime timeZone, string date, string dateNext);
    Task<MoonAspects> AddMoonAspects(DateTime timeZone, string date, string dateNext);
    Task<MarsAspects> AddMarsAspects(DateTime timeZone, string date, string dateNext);
    Task<MercuryAspects> AddMercuryAspects(DateTime timeZone, string date, string dateNext);
    Task<JupiterAspects> AddJupiterAspects(DateTime timeZone, string date, string dateNext);
    Task<VenusAspects> AddVenusAspects(DateTime timeZone, string date, string dateNext);
    Task<SaturnAspects> AddSaturnAspects(DateTime timeZone, string date, string dateNext);
    Task<RahuAspects> AddRahuAspects(DateTime timeZone, string date, string dateNext);
    Task<KetuAspects> AdKKetuAspects(DateTime timeZone, string date, string dateNext);
    Task<UranusAspects> AddUranusAspects(DateTime timeZone, string date, string dateNext);
    Task<NeptuneAspects> AddNeptuneAspects(DateTime timeZone, string date, string dateNext);
    Task<PlutoAspects> AddPlutoAspects(DateTime timeZone, string date, string dateNext);
}
