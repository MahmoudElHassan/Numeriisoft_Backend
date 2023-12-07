using AutoMapper;
using VedicSoftware_KT_Backend;

namespace VedicSoftware_KT_Backend;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile() 
    {
        CreateMap<Geographic, ReadGeographicDTO>();
        CreateMap<UpdateGeographicDTO, Geographic>();
        CreateMap<AddGeographicDTO, Geographic>();
    }
}
