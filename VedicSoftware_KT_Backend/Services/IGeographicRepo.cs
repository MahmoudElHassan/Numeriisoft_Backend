namespace VedicSoftware_KT_Backend;

public interface IGeographicRepo
{
    List<ReadGeographicDTO> GetAll();
    ReadGeographicDTO? GetById(Guid id);
    ReadGeographicDTO Add(AddGeographicDTO geographic);
    bool Update(UpdateGeographicDTO geographic);
    void DeleteById(Guid id);

}
