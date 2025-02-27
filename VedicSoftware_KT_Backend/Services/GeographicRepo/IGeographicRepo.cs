namespace VedicSoftware_KT_Backend;

public interface IGeographicRepo
{
    Task<Geographic> Add(AddGeographicDTO geographic);

    Task<AdditionalPanchang> AdditionalPanchang(AdditionalPanchangDTO panchangDTO);
}
