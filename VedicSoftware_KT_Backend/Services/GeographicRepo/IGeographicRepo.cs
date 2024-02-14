namespace VedicSoftware_KT_Backend;

public interface IGeographicRepo
{
    Task<List<ReadGeographicDTO>> GetAll();
    Task<ReadGeographicDTO> GetById(Guid id);
    Task<ReadGeographicDTO> Add(AddGeographicDTO geographic);
    Task<bool> Edit(UpdateGeographicDTO geographic);
    void DeleteById(Guid id);
}
